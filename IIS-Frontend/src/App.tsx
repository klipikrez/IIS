import { useEffect, useRef, useState, type FormEvent } from 'react';
import { useNavigate } from '@tanstack/react-router';
import {
  linijaService,
  polazakService,
  promocijaService,
  rezervacijaService,
  stanicaService,
  vrstaLinijeService,
  kategorijaPutnikaService,
  tipPretplateService,
  valutaService,
  cenovnikService,
} from './api';
import type {
  CreateRezervacijaDto,
  LinijaDto,
  PolazakDto,
  PromocijaDto,
  RezervacijaCenaDto,
  RezervacijaPotvrdaDto,
  RezervacijaReadDto,
  StanicaDto,
  VrstaLinijeDto,
  KategorijaPutnikaDto,
  TipPretplateDto,
  ValutaDto,
  CenovnikDto,
} from './model';
import { Sidebar, type AppSection } from './components/layout/Sidebar';
import { PageHeader } from './components/layout/PageHeader';
import { FeedbackAlert } from './components/ui/FeedbackAlert';
import { ExchangeRateWidget } from './components/ui/ExchangeRateWidget';
import { EntityModal } from './components/forms/EntityModal';
import type {
  DepartureFormData,
  EntityType,
  LineFormData,
  PromotionFormData,
  StationFormData,
  CenovnikFormData,
  KategorijaPutnikaFormData,
  TipPretplateFormData,
  ValutaFormData,
} from './components/forms/formTypes';
import { DashboardPage } from './pages/DashboardPage';
import { StationsPage } from './pages/StationsPage';
import { LinesPage } from './pages/LinesPage';
import { DeparturesPage } from './pages/DeparturesPage';
import { PromotionsPage } from './pages/PromotionsPage';
import { ReservationPage } from './pages/ReservationPage';
import { SubscriptionPurchasePage } from './pages/SubscriptionPurchasePage';
import { MyTicketsPage } from './pages/MyTicketsPage';
import { KategorijePutnikaPage } from './pages/KategorijePutnikaPage';
import { TipoviPretplatePage } from './pages/TipoviPretplatePage';
import { ValutePage } from './pages/ValutePage';
import { CenovniciPage } from './pages/CenovniciPage';
import type { MojaKartaDto, UpdateRezervacijaDto } from './model/RezervacijaDto';
import type { PretplatnaKartaDto } from './model/PretplatnaKartaDto';
import { pretplatnaKartaService } from './api/pretplatnaKartaService';

interface AppProps {
  initialSection?: AppSection;
}

const ROUTES: Record<AppSection, string> = {
  home: '/',
  rezervacija: '/rezervacija',
  pretplatneKarte: '/pretplatne-karte',
  karte: '/moje-karte',
  stanice: '/administracija/stanice',
  linije: '/administracija/linije',
  polasci: '/administracija/polasci',
  promocije: '/administracija/promocije',
  kategorijePutnika: '/administracija/kategorije-putnika',
  tipoviPretplate: '/administracija/tipovi-pretplate',
  valute: '/administracija/valute',
  cenovnici: '/administracija/cenovnici',
};

const SECTION_TITLES: Record<AppSection, string> = {
  home: 'Pregled',
  rezervacija: 'Kupi kartu',
  pretplatneKarte: 'Kupovina pretplatnih karata',
  karte: 'Moje karte',
  stanice: 'Stanice',
  linije: 'Linije',
  polasci: 'Polasci',
  promocije: 'Promocije',
  kategorijePutnika: 'Kategorije putnika',
  tipoviPretplate: 'Tipovi pretplate',
  valute: 'Valute',
  cenovnici: 'Cenovnici',
};

const EMPTY_STATION: StationFormData = { naziv: '', naselje: '', status: 'Aktivan' };
const EMPTY_LINE: LineFormData = {
  naziv: '', opis: '', rokIzmene: 0, polaznaStanicaId: 0, dolaznaStanicaId: 0,
  vrstaLinijeId: 0, status: 'Aktivan', stajalista: [],
};
const EMPTY_DEPARTURE: DepartureFormData = { status: 'Aktivan', vremePolaska: '', vremeDolaska: '', linijaId: 0 };
const EMPTY_PROMOTION: PromotionFormData = {
  naziv: '', opis: '', procenatPopusta: 0, datumOd: '', datumDo: '', status: 'Aktivan', linijaIds: [],
};
const EMPTY_KATEGORIJA_PUTNIKA: KategorijaPutnikaFormData = {
  naziv: '',
  minimalneGodine: null,
  maksimalneGodine: null,
  status: 'Aktivan',
};

const EMPTY_TIP_PRETPLATE: TipPretplateFormData = {
  naziv: '',
  trajanjeDana: 30,
  status: 'Aktivan',
};

const EMPTY_VALUTA: ValutaFormData = {
  naziv: '',
  oznaka: '',
  status: 'Aktivan',
};

const EMPTY_CENOVNIK: CenovnikFormData = {
  linijaId: 0,
  kategorijaPutnikaId: 0,
  tipPretplateId: null,
  valutaId: 0,
  cena: 0,
  datumVazenjaOd: '',
  datumVazenjaDo: null,
  status: 'Aktivan',
};

/** Pretvara datum iz API-ja u vrednost koju prihvata input[type=datetime-local]. */
function toDateTimeInput(value?: string): string {
  if (!value) return '';
  const date = new Date(value);
  return new Date(date.getTime() - date.getTimezoneOffset() * 60_000).toISOString().slice(0, 16);
}

function getErrorMessage(error: unknown, fallback: string): string {
  return error instanceof Error ? error.message : fallback;
}

/**
 * Glavna komponenta aplikacije.
 * Ovde se nalazi poslovna logika i povezivanje stranica sa API servisima;
 * izgled pojedinačnih delova nalazi se u zasebnim komponentama.
 */
export default function App({ initialSection = 'home' }: AppProps) {
  const navigate = useNavigate();
  const [section, setSection] = useState<AppSection>(initialSection);

  // Podaci koje učitavamo iz backend-a.
  const [stations, setStations] = useState<StanicaDto[]>([]);
  const [lines, setLines] = useState<LinijaDto[]>([]);
  const [lineTypes, setLineTypes] = useState<VrstaLinijeDto[]>([]);
  const [departures, setDepartures] = useState<PolazakDto[]>([]);
  const [promotions, setPromotions] = useState<PromocijaDto[]>([]);
  const [kategorijePutnika, setKategorijePutnika] = useState<KategorijaPutnikaDto[]>([]);
  const [tipoviPretplate, setTipoviPretplate] = useState<TipPretplateDto[]>([]);
  const [valute, setValute] = useState<ValutaDto[]>([]);
  const [cenovnici, setCenovnici] = useState<CenovnikDto[]>([]);

  // Zajedničko stanje za obaveštenja i modal forme.
  const [loading, setLoading] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [modalType, setModalType] = useState<EntityType | null>(null);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [stationSearch, setStationSearch] = useState('');
  const [lineSearch, setLineSearch] = useState('');
  const [departureSearch, setDepartureSearch] = useState('');
  const [promotionSearch, setPromotionSearch] = useState('');

  const [kategorijaSearch, setKategorijaSearch] = useState('');
  const [tipPretplateSearch, setTipPretplateSearch] = useState('');
  const [valutaSearch, setValutaSearch] = useState('');
  const [cenovnikSearch, setCenovnikSearch] = useState('');

  // Vrednosti formi za svaki tip šifarnika.
  const [stationForm, setStationForm] = useState<StationFormData>(EMPTY_STATION);
  const [lineForm, setLineForm] = useState<LineFormData>(EMPTY_LINE);
  const [departureForm, setDepartureForm] = useState<DepartureFormData>(EMPTY_DEPARTURE);
  const [promotionForm, setPromotionForm] = useState<PromotionFormData>(EMPTY_PROMOTION);

  const [kategorijaPutnikaForm, setKategorijaPutnikaForm] = useState<KategorijaPutnikaFormData>(EMPTY_KATEGORIJA_PUTNIKA);
  const [tipPretplateForm, setTipPretplateForm] = useState<TipPretplateFormData>(EMPTY_TIP_PRETPLATE);
  const [valutaForm, setValutaForm] = useState<ValutaFormData>(EMPTY_VALUTA);
  const [cenovnikForm, setCenovnikForm] = useState<CenovnikFormData>(EMPTY_CENOVNIK);

  // Stanje procesa rezervacije.
  const [searchResults, setSearchResults] = useState<PolazakDto[]>([]);
  const [selectedDeparture, setSelectedDeparture] = useState<PolazakDto | null>(null);
  const [reservationPricing, setReservationPricing] = useState<RezervacijaCenaDto | null>(null);
  const [pricingLoading, setPricingLoading] = useState(false);
  const pricingRequestId = useRef(0);
  const [reservation, setReservation] = useState<RezervacijaPotvrdaDto | null>(null);
  const [myTickets, setMyTickets] = useState<MojaKartaDto[]>([]);
  const [mySubscriptionTickets, setMySubscriptionTickets] = useState<PretplatnaKartaDto[]>([]);
  const ticketsRequestId = useRef(0);
  const [ticketsEmail, setTicketsEmail] = useState('');
  const [ticketsLoading, setTicketsLoading] = useState(false);
  const [ticketsError, setTicketsError] = useState('');

  /** Učitava sve šifarnike paralelno kako bi administracija bila ažurna. */
  async function loadData() {
    setLoading(true);
    setError('');
    try {
      const [
  stationData,
  lineData,
  departureData,
  promotionData,
  lineTypeData,
  kategorijeData,
  tipoviPretplateData,
  valuteData,
  cenovniciData,
] = await Promise.all([
  stanicaService.getAll(),
  linijaService.getAll(),
  polazakService.getAll(),
  promocijaService.getAll(),
  vrstaLinijeService.getAll(),
  kategorijaPutnikaService.getAll(),
  tipPretplateService.getAll(),
  valutaService.getAll(),
  cenovnikService.getAll(),
]);

      setStations(stationData);
      setLines(lineData);
      setDepartures(departureData);
      setPromotions(promotionData);
      setLineTypes(lineTypeData);
      setKategorijePutnika(kategorijeData);
      setTipoviPretplate(tipoviPretplateData);
      setValute(valuteData);
      setCenovnici(cenovniciData);
    } catch (requestError) {
      setError(getErrorMessage(requestError, 'Greška pri učitavanju podataka.'));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    void loadData();
  }, []);

  /** Menja aktivnu sekciju i sinhronizuje je sa URL adresom. */
  function navigateTo(nextSection: AppSection) {
    setSection(nextSection);
    setError('');
    setNotice('');
    void navigate({ to: ROUTES[nextSection] });
  }

  /** Priprema odgovarajuću formu za dodavanje ili izmenu zapisa. */
  function openEntityModal(
  type: EntityType,
  item?: StanicaDto | LinijaDto | PolazakDto | PromocijaDto |
    KategorijaPutnikaDto | TipPretplateDto | ValutaDto | CenovnikDto
) {
    setError('');
    setNotice('');
    setEditingId(item?.id ?? null);
    setModalType(type);

    switch (type) {
      case 'stanica': {
        const station = item as StanicaDto | undefined;
        setStationForm(station
          ? { naziv: station.naziv, naselje: station.naselje ?? '', status: station.status }
          : { ...EMPTY_STATION });
        break;
      }
      case 'linija': {
        const line = item as LinijaDto | undefined;
        setLineForm(line
          ? { ...line, opis: line.opis ?? '', stajalista: [...line.stajalista].sort((a, b) => a.redosled - b.redosled) }
          : { ...EMPTY_LINE, vrstaLinijeId: lineTypes.find((typeItem) => typeItem.status === 'Aktivan')?.id ?? 0 });
        break;
      }
      case 'polazak': {
        const departure = item as PolazakDto | undefined;
        setDepartureForm(departure
          ? {
            status: departure.status,
            vremePolaska: toDateTimeInput(departure.vremePolaska),
            vremeDolaska: toDateTimeInput(departure.vremeDolaska),
            linijaId: departure.linijaId,
          }
          : { ...EMPTY_DEPARTURE, linijaId: lines[0]?.id ?? 0 });
        break;
      }
      case 'promocija': {
        const promotion = item as PromocijaDto | undefined;
        setPromotionForm(promotion
          ? {
            ...promotion,
            opis: promotion.opis ?? '',
            datumOd: toDateTimeInput(promotion.datumOd),
            datumDo: toDateTimeInput(promotion.datumDo),
          }
          : { ...EMPTY_PROMOTION });
        break;
      }
      case 'kategorijaPutnika': {
  const kategorija = item as KategorijaPutnikaDto | undefined;
  setKategorijaPutnikaForm(
    kategorija
      ? {
          naziv: kategorija.naziv,
          minimalneGodine: kategorija.minimalneGodine,
          maksimalneGodine: kategorija.maksimalneGodine,
          status: kategorija.status,
        }
      : { ...EMPTY_KATEGORIJA_PUTNIKA }
  );
  break;
}

case 'tipPretplate': {
  const tip = item as TipPretplateDto | undefined;
  setTipPretplateForm(
    tip
      ? {
          naziv: tip.naziv,
          trajanjeDana: tip.trajanjeDana,
          status: tip.status,
        }
      : { ...EMPTY_TIP_PRETPLATE }
  );
  break;
}

case 'valuta': {
  const valuta = item as ValutaDto | undefined;
  setValutaForm(
    valuta
      ? {
          naziv: valuta.naziv,
          oznaka: valuta.oznaka,
          status: valuta.status,
        }
      : { ...EMPTY_VALUTA }
  );
  break;
}

case 'cenovnik': {
  const cenovnik = item as CenovnikDto | undefined;
  setCenovnikForm(
    cenovnik
      ? {
          linijaId: cenovnik.linijaId,
          kategorijaPutnikaId: cenovnik.kategorijaPutnikaId,
          tipPretplateId: cenovnik.tipPretplateId,
          valutaId: cenovnik.valutaId,
          cena: cenovnik.cena,
          datumVazenjaOd: cenovnik.datumVazenjaOd.slice(0, 10),
          datumVazenjaDo: cenovnik.datumVazenjaDo?.slice(0, 10) ?? null,
          status: cenovnik.status,
        }
      : {
          ...EMPTY_CENOVNIK,
          linijaId: lines.find((line) => line.status === 'Aktivan')?.id ?? 0,
          kategorijaPutnikaId: kategorijePutnika.find((item) => item.status === 'Aktivan')?.id ?? 0,
          valutaId: valute.find((item) => item.status === 'Aktivan')?.id ?? 0,
        }
  );
  break;
  }
    }
  }

  function closeEntityModal() {
    setModalType(null);
    setEditingId(null);
    setError('');
  }

  /** Čuva podatke iz aktivne forme preko odgovarajućeg API servisa. */
  async function saveEntity(event: FormEvent) {
    event.preventDefault();
    if (!modalType) return;

    setBusy(true);
    setError('');

    try {
      switch (modalType) {
        case 'stanica': {
          const payload = { ...stationForm, naselje: stationForm.naselje || null };
          if (editingId) await stanicaService.update(editingId, payload);
          else await stanicaService.create(payload);
          break;
        }
        case 'linija': {
          const payload = {
            ...lineForm,
            polaznaStanicaId: Number(lineForm.polaznaStanicaId),
            dolaznaStanicaId: Number(lineForm.dolaznaStanicaId),
            vrstaLinijeId: Number(lineForm.vrstaLinijeId),
            rokIzmene: Number(lineForm.rokIzmene),
            stajalista: lineForm.stajalista.map((stop, index) => ({ stanicaId: Number(stop.stanicaId), redosled: index + 1 })),
          };
          if (editingId) await linijaService.update(editingId, payload);
          else await linijaService.create(payload);
          break;
        }
        case 'polazak': {
          const payload = {
            ...departureForm,
            linijaId: Number(departureForm.linijaId),
            vremePolaska: new Date(departureForm.vremePolaska).toISOString(),
            vremeDolaska: new Date(departureForm.vremeDolaska).toISOString(),
          };
          if (editingId) await polazakService.update(editingId, { ...payload, id: editingId });
          else await polazakService.create(payload);
          break;
        }
        case 'promocija': {
          const payload = {
            ...promotionForm,
            procenatPopusta: Number(promotionForm.procenatPopusta),
            datumOd: new Date(promotionForm.datumOd).toISOString(),
            datumDo: new Date(promotionForm.datumDo).toISOString(),
            linijaIds: promotionForm.linijaIds.map(Number),
          };
          if (editingId) await promocijaService.update(editingId, payload);
          else await promocijaService.create(payload);
          break;
        }
        case 'kategorijaPutnika': {
          const payload = {
            ...kategorijaPutnikaForm,
            minimalneGodine: kategorijaPutnikaForm.minimalneGodine === null
              ? null
              : Number(kategorijaPutnikaForm.minimalneGodine),
            maksimalneGodine: kategorijaPutnikaForm.maksimalneGodine === null
              ? null
              : Number(kategorijaPutnikaForm.maksimalneGodine),
          };

          if (editingId) await kategorijaPutnikaService.update(editingId, payload);
          else await kategorijaPutnikaService.create(payload);
          break;
        }

        case 'tipPretplate': {
          const payload = {
            ...tipPretplateForm,
            trajanjeDana: Number(tipPretplateForm.trajanjeDana),
          };

          if (editingId) await tipPretplateService.update(editingId, payload);
          else await tipPretplateService.create(payload);
          break;
        }

        case 'valuta': {
          const payload = {
            ...valutaForm,
            oznaka: valutaForm.oznaka.toUpperCase(),
          };

          if (editingId) await valutaService.update(editingId, payload);
          else await valutaService.create(payload);
          break;
        }

        case 'cenovnik': {
          const payload = {
            ...cenovnikForm,
            linijaId: Number(cenovnikForm.linijaId),
            kategorijaPutnikaId: Number(cenovnikForm.kategorijaPutnikaId),
            tipPretplateId: cenovnikForm.tipPretplateId === null
              ? null
              : Number(cenovnikForm.tipPretplateId),
            valutaId: Number(cenovnikForm.valutaId),
            cena: Number(cenovnikForm.cena),
            datumVazenjaOd: new Date(cenovnikForm.datumVazenjaOd).toISOString(),
            datumVazenjaDo: cenovnikForm.datumVazenjaDo
              ? new Date(cenovnikForm.datumVazenjaDo).toISOString()
              : null,
          };

          if (editingId) await cenovnikService.update(editingId, payload);
          else await cenovnikService.create(payload);
          break;
        }
      }

      closeEntityModal();
      setNotice('Podaci su uspešno sačuvani.');
      await loadData();
    } catch (saveError) {
      setError(getErrorMessage(saveError, 'Čuvanje nije uspelo.'));
    } finally {
      setBusy(false);
    }
  }

  /** Briše zapis iz odgovarajućeg šifarnika nakon potvrde korisnika. */
  async function deleteEntity(type: EntityType, id: number) {
    if (!window.confirm('Da li sigurno želite da obrišete ovaj zapis?')) return;

    setError('');
    try {
      switch (type) {
        case 'stanica': await stanicaService.delete(id); break;
        case 'linija': await linijaService.delete(id); break;
        case 'polazak': await polazakService.delete(id); break;
        case 'promocija': await promocijaService.delete(id); break;

        case 'kategorijaPutnika':
          await kategorijaPutnikaService.updateStatus(id, 'Pasivan');
          break;

        case 'tipPretplate':
          await tipPretplateService.updateStatus(id, 'Pasivan');
          break;

        case 'valuta':
          await valutaService.updateStatus(id, 'Pasivan');
          break;

        case 'cenovnik':
          await cenovnikService.updateStatus(id, 'Pasivan');
          break;
      }
      setNotice('Zapis je obrisan.');
      await loadData();
    } catch (deleteError) {
      setError(getErrorMessage(deleteError, 'Brisanje nije uspelo.'));
    }
  }

  /** Pretražuje polaske na osnovu izabranih stanica i datuma putovanja. */
  async function searchDepartures(criteria: { from: string; to: string; date: string }) {
    pricingRequestId.current += 1;
    setBusy(true);
    setError('');
    setNotice('');
    setSearchResults([]);
    setSelectedDeparture(null);
    setReservationPricing(null);
    setPricingLoading(false);
    setReservation(null);

    try {
      const query = new URLSearchParams();
      if (criteria.from) query.set('polaznaStanicaId', criteria.from);
      if (criteria.to) query.set('dolaznaStanicaId', criteria.to);
      if (criteria.date) query.set('datum', criteria.date);

      const results = await polazakService.search(query);
      setSearchResults(results);
      if (results.length === 0) setNotice('Nema polazaka za zadate kriterijume.');
    } catch (searchError) {
      setError(getErrorMessage(searchError, 'Pretraga nije uspela.'));
    } finally {
      setBusy(false);
    }
  }

  /** Učitava cene i važeće promocije za polazak koji je izabran. */
  async function selectDeparture(departure: PolazakDto | null) {
    const requestId = ++pricingRequestId.current;
    setSelectedDeparture(departure);
    setReservationPricing(null);
    setReservation(null);
    setError('');
    if (!departure) {
      setPricingLoading(false);
      return;
    }

    setPricingLoading(true);
    try {
      const pricing = await rezervacijaService.getPrices(departure.id);
      if (requestId === pricingRequestId.current) setReservationPricing(pricing);
    } catch (pricingError) {
      if (requestId === pricingRequestId.current) {
        setError(getErrorMessage(pricingError, 'Cene i popusti nisu mogli biti učitani.'));
      }
    } finally {
      if (requestId === pricingRequestId.current) setPricingLoading(false);
    }
  }

  /** Kreira rezervaciju za izabrani polazak i sedišta. */
  async function createReservation(data: CreateRezervacijaDto) {
    if (data.mestoIds.length === 0) {
      setError('Unesite najmanje jedan ID sedišta.');
      return;
    }
    if (new Set(data.mestoIds).size !== data.mestoIds.length) {
      setError('Ista mesta ne mogu biti izabrana više puta.');
      return;
    }

    setBusy(true);
    setError('');
    try {
      const accepted = await rezervacijaService.create(data);
      setReservation({ ...data, ...accepted });
      setSelectedDeparture(null);
      setReservationPricing(null);
    } catch (reservationError) {
      setError(getErrorMessage(reservationError, 'Rezervacija nije uspela.'));
    } finally {
      setBusy(false);
    }
  }

  async function checkReservation(code: string) {
    setBusy(true);
    setError('');
    try {
      const result: RezervacijaReadDto = await rezervacijaService.getByCode(code);
      setReservation((current) => current?.kodRezervacije === code
        ? { ...current, ...result }
        : current);
    } catch (reservationError) {
      setError(getErrorMessage(reservationError, 'Ishod rezervacije nije moguće učitati.'));
    } finally {
      setBusy(false);
    }
  }

  /** Paralelno pretražuje obične i pretplatne karte. */
  async function searchMyTickets(email: string) {
    const requestId = ++ticketsRequestId.current;
    const normalizedEmail = email.trim().toLowerCase();
    setTicketsLoading(true);
    setTicketsError('');
    setMyTickets([]);
    setMySubscriptionTickets([]);
    setTicketsEmail(normalizedEmail);

    try {
      const [regular, subscription] = await Promise.allSettled([
        rezervacijaService.getByEmail(normalizedEmail),
        pretplatnaKartaService.getByEmail(normalizedEmail),
      ]);

      if (requestId !== ticketsRequestId.current) return;

      const errors: string[] = [];
      if (regular.status === 'fulfilled') {
        setMyTickets(regular.value);
      } else {
        errors.push('Obične karte: ' + getErrorMessage(regular.reason, 'Učitavanje nije uspelo.'));
      }
      if (subscription.status === 'fulfilled') {
        setMySubscriptionTickets(subscription.value);
      } else {
        errors.push('Pretplatne karte: ' + getErrorMessage(subscription.reason, 'Učitavanje nije uspelo.'));
      }
      setTicketsError(errors.join(' '));
    } finally {
      if (requestId === ticketsRequestId.current) setTicketsLoading(false);
    }
  }

  /** Čuva izmenjene podatke i osvežava prikaz karte. */
  async function updateMyTicket(id: number, data: UpdateRezervacijaDto) {
    const requestId = ticketsRequestId.current;
    const updated = await rezervacijaService.update(id, data);
    if (requestId !== ticketsRequestId.current) return;
    if (data.email.trim().toLowerCase() !== ticketsEmail.trim().toLowerCase()) {
      await searchMyTickets(data.email);
      return;
    }
    setMyTickets((current) => current.map((ticket) => ticket.id === id
      ? {
        ...ticket,
        ukupnaCena: updated.ukupnaCena,
        imePutnika: data.imePutnika,
        prezimePutnika: data.prezimePutnika,
        email: data.email,
        brojPutnika: data.mestoIds.length,
        mesta: data.mestoIds.join(', '),
      }
      : ticket));
    setTicketsEmail(data.email.trim().toLowerCase());
  }

  function resetReservation() {
    pricingRequestId.current += 1;
    setReservation(null);
    setSearchResults([]);
    setSelectedDeparture(null);
    setReservationPricing(null);
    setPricingLoading(false);
    setError('');
    setNotice('');
  }

  return (
    <div className="app-shell">
      <Sidebar activeSection={section} onNavigate={navigateTo} />

      <main className="main">
        <PageHeader title={SECTION_TITLES[section]} onRefresh={() => void loadData()} />

        <div className="content">
          {error && <FeedbackAlert type="error" message={error} onClose={() => setError('')} />}
          {notice && <FeedbackAlert type="success" message={notice} onClose={() => setNotice('')} />}

          {section === 'home' && (
            <DashboardPage
              stationCount={stations.length}
              lineCount={lines.length}
              departureCount={departures.length}
              promotionCount={promotions.length}
              onNavigate={navigateTo}
              onRefresh={() => void loadData()}
            />
          )}

          {section === 'stanice' && (
            <StationsPage
              stations={stations}
              search={stationSearch}
              onSearch={setStationSearch}
              onAdd={() => openEntityModal('stanica')}
              onEdit={(station) => openEntityModal('stanica', station)}
              onDelete={(id) => void deleteEntity('stanica', id)}
            />
          )}

          {section === 'linije' && (
            <LinesPage
              lines={lines}
              stations={stations}
              search={lineSearch}
              onSearch={setLineSearch}
              onAdd={() => openEntityModal('linija')}
              onEdit={(line) => openEntityModal('linija', line)}
              onDelete={(id) => void deleteEntity('linija', id)}
            />
          )}

          {section === 'polasci' && (
            <DeparturesPage
              departures={departures}
              lines={lines}
              promotions={promotions}
              search={departureSearch}
              onSearch={setDepartureSearch}
              onAdd={() => openEntityModal('polazak')}
              onEdit={(departure) => openEntityModal('polazak', departure)}
              onDelete={(id) => void deleteEntity('polazak', id)}
            />
          )}

          {section === 'promocije' && (
            <PromotionsPage
              promotions={promotions}
              search={promotionSearch}
              onSearch={setPromotionSearch}
              onAdd={() => openEntityModal('promocija')}
              onEdit={(promotion) => openEntityModal('promocija', promotion)}
              onDelete={(id) => void deleteEntity('promocija', id)}
            />
          )}

          {section === 'kategorijePutnika' && (
            <KategorijePutnikaPage
              kategorije={kategorijePutnika}
              search={kategorijaSearch}
              onSearch={setKategorijaSearch}
              onAdd={() => openEntityModal('kategorijaPutnika')}
              onEdit={(item) => openEntityModal('kategorijaPutnika', item)}
              onDelete={(id) => void deleteEntity('kategorijaPutnika', id)}
            />
          )}

          {section === 'tipoviPretplate' && (
            <TipoviPretplatePage
              tipovi={tipoviPretplate}
              search={tipPretplateSearch}
              onSearch={setTipPretplateSearch}
              onAdd={() => openEntityModal('tipPretplate')}
              onEdit={(item) => openEntityModal('tipPretplate', item)}
              onDelete={(id) => void deleteEntity('tipPretplate', id)}
            />
          )}

          {section === 'valute' && (
            <ValutePage
              valute={valute}
              search={valutaSearch}
              onSearch={setValutaSearch}
              onAdd={() => openEntityModal('valuta')}
              onEdit={(item) => openEntityModal('valuta', item)}
              onDelete={(id) => void deleteEntity('valuta', id)}
            />
          )}

          {section === 'cenovnici' && (
            <CenovniciPage
              cenovnici={cenovnici}
              linije={lines}
              kategorije={kategorijePutnika}
              tipoviPretplate={tipoviPretplate}
              valute={valute}
              search={cenovnikSearch}
              onSearch={setCenovnikSearch}
              onAdd={() => openEntityModal('cenovnik')}
              onEdit={(item) => openEntityModal('cenovnik', item)}
              onDelete={(id) => void deleteEntity('cenovnik', id)}
            />
          )}
          {section === 'pretplatneKarte' && (
            <SubscriptionPurchasePage
              lines={lines}
              lineTypes={lineTypes}
              kategorije={kategorijePutnika}
              tipoviPretplate={tipoviPretplate}
            />
          )}

          {section === 'karte' && (
            <MyTicketsPage
              tickets={myTickets}
              subscriptionTickets={mySubscriptionTickets}
              searchedEmail={ticketsEmail}
              loading={ticketsLoading}
              error={ticketsError}
              onSearch={(email) => void searchMyTickets(email)}
              onUpdate={updateMyTicket}
            />
          )}

          {section === 'rezervacija' && (
            <ReservationPage
              stations={stations}
              promotions={promotions}
              results={searchResults}
              selectedDeparture={selectedDeparture}
              pricing={reservationPricing}
              pricingLoading={pricingLoading}
              reservation={reservation}
              busy={busy}
              onSearch={(criteria) => void searchDepartures(criteria)}
              onSelectDeparture={(departure) => void selectDeparture(departure)}
              onCreateReservation={(data) => void createReservation(data)}
              onCheckReservation={(code) => void checkReservation(code)}
              onNewSearch={resetReservation}
            />
          )}

          {loading && <div className="loading-line">Učitavanje podataka…</div>}
        </div>
      </main>

      {modalType && (
  <EntityModal
    type={modalType}
    editing={editingId !== null}
    busy={busy}
    error={error}
    stations={stations}
    lines={lines}
    lineTypes={lineTypes}

    kategorije={kategorijePutnika}
    tipoviPretplate={tipoviPretplate}
    valute={valute}

    stationValue={stationForm}
    lineValue={lineForm}
    departureValue={departureForm}
    promotionValue={promotionForm}
    kategorijaPutnikaValue={kategorijaPutnikaForm}
    tipPretplateValue={tipPretplateForm}
    valutaValue={valutaForm}
    cenovnikValue={cenovnikForm}

    onStationChange={setStationForm}
    onLineChange={setLineForm}
    onDepartureChange={setDepartureForm}
    onPromotionChange={setPromotionForm}
    onKategorijaPutnikaChange={setKategorijaPutnikaForm}
    onTipPretplateChange={setTipPretplateForm}
    onValutaChange={setValutaForm}
    onCenovnikChange={setCenovnikForm}

    onSubmit={saveEntity}
    onClose={closeEntityModal}
  />
  )}
      <ExchangeRateWidget />
    </div>
  );
}
