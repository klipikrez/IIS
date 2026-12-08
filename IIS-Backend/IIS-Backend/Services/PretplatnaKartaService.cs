using IIS_Backend.DTOs;
using IIS_Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace IIS_Backend.Services
{
    public class PretplatnaKartaService
    {
        private readonly Context _context;

        public PretplatnaKartaService(Context context)
        {
            _context = context;
        }

        // Kupovina pretplatne karte
        public async Task<PretplatnaKartaCreateResult> CreateAsync(
            PretplatnaKartaCreateMessage zahtev)
        {
            var dto = zahtev.Podaci;

            if (dto == null)
            {
                return Greska(zahtev.RequestId,
                    "Podaci za kupovinu nisu prosleđeni.");
            }

            if (string.IsNullOrWhiteSpace(dto.ImePutnika) ||
                string.IsNullOrWhiteSpace(dto.PrezimePutnika) ||
                string.IsNullOrWhiteSpace(dto.UserEmail))
            {
                return Greska(zahtev.RequestId,
                    "Ime, prezime i email su obavezni.");
            }

            var ime = dto.ImePutnika.Trim();
            var prezime = dto.PrezimePutnika.Trim();
            var email = dto.UserEmail.Trim().ToLowerInvariant();

            if (ime.Length > 100 ||
                prezime.Length > 100 ||
                email.Length > 254)
            {
                return Greska(zahtev.RequestId,
                    "Prekoračena je dozvoljena dužina podataka.");
            }

            if (!MailAddress.TryCreate(email, out var adresa) ||
                adresa.Address != email)
            {
                return Greska(zahtev.RequestId,
                    "Email adresa nije ispravna.");
            }

            if (dto.LinijaId <= 0 ||
                dto.TipPretplateId <= 0 ||
                dto.KategorijaPutnikaId <= 0)
            {
                return Greska(zahtev.RequestId,
                    "Potrebno je izabrati liniju, tip pretplate i kategoriju putnika.");
            }

            var datumKupovine = DateTime.Now;
            var datumPocetka = datumKupovine.Date;

            // Validacija datuma rođenja i kategorije
            var greska = await ValidirajKategorijuPutnika(
                dto.DatumRodjenja,
                dto.KategorijaPutnikaId,
                datumPocetka);

            if (greska != null)
            {
                return Greska(zahtev.RequestId, greska);
            }

            var cenovnik = await PronadjiCenovnik(
                dto.LinijaId,
                dto.TipPretplateId,
                dto.KategorijaPutnikaId,
                datumPocetka);

            if (cenovnik == null)
            {
                return Greska(zahtev.RequestId,
                    "Ne postoji aktivan cenovnik za izabranu kombinaciju.");
            }

            // Obračun cene na backendu
            var obracun = await ObracunajCenu(
                cenovnik,
                dto.DatumRodjenja!.Value,
                datumPocetka);

            if (obracun == null)
            {
                return Greska(zahtev.RequestId,
                    "Ne postoji aktivan osnovni cenovnik.");
            }

            var karta = new PretplatnaKarta
            {
                ImePutnika = ime,
                PrezimePutnika = prezime,
                UserEmail = email,

                DatumRodjenja = dto.DatumRodjenja.Value.Date,

                DatumKupovine = datumKupovine,
                DatumPocetka = obracun.DatumPocetka,
                DatumIsteka = obracun.DatumIsteka,

                UkupnaCena = obracun.Cena,
                Status = "Aktivna",

                LinijaId = dto.LinijaId,
                TipPretplateId = dto.TipPretplateId,
                KategorijaPutnikaId = dto.KategorijaPutnikaId,
                CenovnikId = cenovnik.Id
            };

            _context.PretplatneKarte.Add(karta);

            await _context.SaveChangesAsync();

            return new PretplatnaKartaCreateResult
            {
                RequestId = zahtev.RequestId,
                Success = true,
                StatusCode = 201,
                Message = null,
                Karta = MapirajKartu(karta, cenovnik)
            };
        }

        // Kreiranje rezultata neuspešne kupovine
        private static PretplatnaKartaCreateResult Greska(
            Guid requestId,
            string message,
            int statusCode = 400)
        {
            return new PretplatnaKartaCreateResult
            {
                RequestId = requestId,
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Karta = null
            };
        }

        // Pronalaženje osnovnog cenovnika
        private async Task<Cenovnik?> PronadjiOsnovniCenovnik(
            Cenovnik cenovnik,
            DateTime datumPocetka)
        {
            return await _context.Cenovnici
                .AsNoTracking()
                .Where(x =>
                    x.LinijaId == cenovnik.LinijaId &&
                    x.TipPretplateId == cenovnik.TipPretplateId &&
                    x.ValutaId == cenovnik.ValutaId &&

                    x.KategorijaPutnikaId == 4 &&
                    x.KategorijaPutnika.Status == "Aktivan" &&
                    x.Valuta.Status == "Aktivan" &&
                    x.Status == "Aktivan" &&

                    x.DatumVazenjaOd.Date <= datumPocetka &&
                    (x.DatumVazenjaDo == null ||
                     x.DatumVazenjaDo.Value.Date >= datumPocetka))
                .OrderByDescending(x => x.DatumVazenjaOd)
                .ThenByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        // Obračun osnovne cene i popusta
        public async Task<PretplatnaKartaCenaDTO?> ObracunajCenu(
            Cenovnik cenovnik,
            DateTime datumRodjenja,
            DateTime datumPocetka)
        {
            var osnovniCenovnik = await PronadjiOsnovniCenovnik(
                cenovnik,
                datumPocetka);

            if (osnovniCenovnik == null)
            {
                return null;
            }

            int starost = IzracunajStarost(
                datumRodjenja,
                datumPocetka);

            decimal osnovnaCena = osnovniCenovnik.Cena;
            decimal konacnaCena = osnovnaCena;

            // Popust imaju mlađi od 19 godina
            // i osobe koje imaju 65 ili više godina.
            if (starost < 19 || starost >= 65)
            {
                konacnaCena = Math.Min(
                    cenovnik.Cena,
                    osnovnaCena);
            }

            decimal iznosPopusta = osnovnaCena - konacnaCena;

            decimal procenatPopusta = osnovnaCena > 0
                ? Math.Round(iznosPopusta / osnovnaCena * 100, 2)
                : 0;

            int trajanjeDana = cenovnik.TipPretplate!.TrajanjeDana;

            return new PretplatnaKartaCenaDTO
            {
                CenovnikId = cenovnik.Id,

                OsnovnaCena = osnovnaCena,
                ProcenatPopusta = procenatPopusta,
                IznosPopusta = iznosPopusta,
                Cena = konacnaCena,

                ValutaOznaka = cenovnik.Valuta.Oznaka,

                TrajanjeDana = trajanjeDana,
                DatumPocetka = datumPocetka,
                DatumIsteka = datumPocetka.AddDays(trajanjeDana)
            };
        }

        // Validacija kategorije putnika
        public async Task<string?> ValidirajKategorijuPutnika(
            DateTime? datumRodjenja,
            int kategorijaPutnikaId,
            DateTime datumPocetka)
        {
            if (!datumRodjenja.HasValue)
            {
                return "Datum rođenja je obavezan.";
            }

            if (datumRodjenja.Value.Date > datumPocetka.Date)
            {
                return "Datum rođenja ne može biti u budućnosti.";
            }

            int starost = IzracunajStarost(
                datumRodjenja.Value,
                datumPocetka);

            var kategorija = await _context.KategorijePutnika
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == kategorijaPutnikaId &&
                    x.Status == "Aktivan");

            if (kategorija == null)
            {
                return "Izabrana kategorija putnika nije dostupna.";
            }

            if (starost < kategorija.MinimalneGodine ||
                (kategorija.MaksimalneGodine.HasValue &&
                 starost > kategorija.MaksimalneGodine.Value))
            {
                return $"Putnik ima {starost} godina i ne pripada " +
                       $"kategoriji {kategorija.Naziv}.";
            }

            return null;
        }

        // Izračunavanje starosti putnika
        private static int IzracunajStarost(
            DateTime datumRodjenja,
            DateTime datumPocetka)
        {
            int starost = datumPocetka.Year - datumRodjenja.Year;

            if (datumRodjenja.Date.AddYears(starost) >
                datumPocetka.Date)
            {
                starost--;
            }

            return starost;
        }

        // Pronalaženje aktivnog cenovnika
        public async Task<Cenovnik?> PronadjiCenovnik(
            int linijaId,
            int tipPretplateId,
            int kategorijaPutnikaId,
            DateTime datumPocetka)
        {
            return await _context.Cenovnici
                .AsNoTracking()
                .Include(x => x.Linija)
                    .ThenInclude(x => x.VrstaLinije)
                .Include(x => x.TipPretplate)
                .Include(x => x.KategorijaPutnika)
                .Include(x => x.Valuta)
                .Where(x =>
                    x.LinijaId == linijaId &&
                    x.TipPretplateId == tipPretplateId &&
                    x.KategorijaPutnikaId == kategorijaPutnikaId &&

                    x.Status == "Aktivan" &&
                    x.Linija.Status == "Aktivan" &&
                    x.Linija.VrstaLinije.Status == "Aktivan" &&
                    x.TipPretplate != null &&
                    x.TipPretplate.Status == "Aktivan" &&
                    x.KategorijaPutnika.Status == "Aktivan" &&
                    x.Valuta.Status == "Aktivan" &&

                    x.DatumVazenjaOd.Date <= datumPocetka &&
                    (x.DatumVazenjaDo == null ||
                     x.DatumVazenjaDo.Value.Date >= datumPocetka))
                .OrderByDescending(x => x.DatumVazenjaOd)
                .ThenByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        // Mapiranje modela u DTO
        public static PretplatnaKartaDTO MapirajKartu(
            PretplatnaKarta karta,
            Cenovnik cenovnik)
        {
            return new PretplatnaKartaDTO
            {
                Id = karta.Id,

                ImePutnika = karta.ImePutnika,
                PrezimePutnika = karta.PrezimePutnika,
                UserEmail = karta.UserEmail,

                DatumKupovine = karta.DatumKupovine,
                DatumPocetka = karta.DatumPocetka,
                DatumIsteka = karta.DatumIsteka,

                UkupnaCena = karta.UkupnaCena,
                ValutaOznaka = cenovnik.Valuta.Oznaka,

                Status = karta.Status == "Aktivna" &&
                         karta.DatumIsteka <= DateTime.Now
                    ? "Istekla"
                    : karta.Status,

                LinijaId = karta.LinijaId,
                LinijaNaziv = cenovnik.Linija.Naziv,
                VrstaLinijeNaziv = cenovnik.Linija.VrstaLinije.Naziv,

                TipPretplateId = karta.TipPretplateId,
                TipPretplateNaziv = cenovnik.TipPretplate!.Naziv,
                TrajanjeDana = cenovnik.TipPretplate.TrajanjeDana,

                KategorijaPutnikaId = karta.KategorijaPutnikaId,
                KategorijaPutnikaNaziv = cenovnik.KategorijaPutnika.Naziv,

                CenovnikId = karta.CenovnikId
            };
        }
    }
}
