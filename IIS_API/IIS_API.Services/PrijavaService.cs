using IIS_API.DataAccess;
using IIS_API.Domain;
using IIS_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.Services
{
    public class PrijavaService : IPrijavaService
    {
        public Context Context { get; }
        public IKursAPIClient KursApiClient { get; }

        public PrijavaService(Context context, IKursAPIClient kursApiClient)
        {
            Context = context;
            KursApiClient = kursApiClient;
        }

        public Task<Prijava?> GetByEmailAndSifra(string email, string sifra)
        {
            return Context.Prijavas
                .Include(x => x.PrijavaDans)
                    .ThenInclude(x => x.Dan)
                .Include(x => x.KreiranPromoKod)
                .Include(x => x.IskoriscenPromoKod)
                .Include(x => x.Drzava)
                .Include(x => x.Valuta)
                .FirstOrDefaultAsync(x => x.Email == email && x.Sifra == sifra && x.JeAktivna);
        }

        public async Task<Prijava> Create(Prijava prijava, List<long> danIDs, string? promoKod)
        {
            try
            {
                if (prijava.ID != 0)
                {
                    throw new Exception("Nova prijava ne sme imati postojeci ID prilikom kreiranja.");
                }

                if (prijava.PrijavaDans.Count > 0)
                {
                    throw new Exception("Nova prijava ne sme imati vezane dane prilikom kreiranja.");
                }

                var ukupnaCena = 0m;

                var drzava = await Context.Drzavas.FirstOrDefaultAsync(x => x.ID == prijava.DrzavaID);

                if (drzava == null)
                    throw new Exception("Drzava nije pronadjena.");

                prijava.Drzava = drzava;

                var valuta = await Context.Valutas.FirstOrDefaultAsync(x => x.ID == prijava.ValutaID);

                if (valuta == null)
                    throw new Exception("Valuta nije pronadjena.");

                prijava.Valuta = valuta;

                //uvezi dane
                foreach (var danID in danIDs)
                {
                    var dan = await Context.Dans
                        .Include(x => x.PrijavaDans)
                            .ThenInclude(x => x.Prijava)
                        .FirstOrDefaultAsync(x => x.ID == danID);

                    if (dan == null)
                    {
                        throw new Exception($"Dan sa ID {danID} nije pronadjen.");
                    }

                    if (dan.PrijavaDans.Count(x => x.Prijava.JeAktivna) >= dan.Kapacitet)
                    {
                        throw new Exception($"Kapacitet za {dan.Naziv} je popunjen.");
                    }

                    ukupnaCena += dan.Cena;

                    prijava.PrijavaDans.Add(new PrijavaDan()
                    {
                        DanID = danID
                    });
                }

                if (string.IsNullOrWhiteSpace(promoKod) == false)
                {
                    var promoKodFromDb = await Context.PromoKods
                        .FirstOrDefaultAsync(x => x.Kod == promoKod && x.StatusPromoKoda == StatusPromoKoda.Aktivan);

                    if (promoKodFromDb == null)
                        throw new Exception($"Promo kod {promoKod} nije validan.");

                    promoKodFromDb.StatusPromoKoda = StatusPromoKoda.Iskoriscen;
                    prijava.IskoriscenPromoKodID = promoKodFromDb.ID;
                    ukupnaCena = ukupnaCena * 0.9m; //popust
                }

                // cene dana su u dinarima - ako je izabrana druga valuta, preracunavamo preko web servisa za kurs
                if (valuta.Kod != "rsd")
                {
                    var kurs = await KursApiClient.GetKursRateAsync(valuta.Kod);

                    if (kurs == null)
                        throw new Exception($"Kurs za valutu sa kodom {valuta.Kod} nije pronadjen.");

                    ukupnaCena = ukupnaCena / kurs.CashSell; //cena u odabranoj valuti
                }

                prijava.DatumKreiranja = DateTime.Now;
                prijava.UkupnaCena = ukupnaCena;
                prijava.JeAktivna = true;
                prijava.KreiranPromoKod = new PromoKod()
                {
                    Kod = Guid.NewGuid().ToString().Substring(0, 8),
                    StatusPromoKoda = StatusPromoKoda.Aktivan
                };

                Context.Add(prijava);
                await Context.SaveChangesAsync();
                return prijava;
            }
            catch (Exception ex)
            {
                Context.ChangeTracker.Clear();
                Context.PrijavaCreationRequestErrors.Add(new PrijavaCreationRequestError()
                {
                    DatumKreiranja = DateTime.Now,
                    Email = prijava.Email,
                    Sifra = prijava.Sifra,
                    ErrorMessage = ex.Message
                });
                await Context.SaveChangesAsync();
                throw;
            }
        }

        public async Task<Prijava> Ponisti(string email, string sifra)
        {
            var prijava = await Context.Prijavas
                .Include(x => x.KreiranPromoKod)
                .Include(x => x.Drzava)
                .FirstOrDefaultAsync(x => x.Email == email && x.Sifra == sifra);

            if (prijava == null)
            {
                throw new Exception("Prijava nije pronadjena.");
            }

            if (prijava.JeAktivna == false)
            {
                throw new Exception("Prijava je vec ponistena.");
            }

            prijava.JeAktivna = false;
            prijava.KreiranPromoKod.StatusPromoKoda = StatusPromoKoda.Neaktivan; 
            //promo kod ima KreiranPromoKodID ali posto je prijava deaktivirana, a nema IskoriscenPrijavaId, bez statusa "Neaktivan", neko bi mogao da ga iskoristi, a to nije zeljena situaicja. 
            await Context.SaveChangesAsync();
            return prijava;
        }

        public Task<PrijavaCreationRequestError?> GetPrijavaError(string email, string sifra)
        {
            return Context.PrijavaCreationRequestErrors
                .FirstOrDefaultAsync(x => x.Email == email && x.Sifra == sifra);
        }
    }
}
