import { useEffect, useRef, useState, type FormEvent } from 'react';
import { useNavigate } from '@tanstack/react-router';
import {
  linijaService,
  polazakService,
  promocijaService,
  rezervacijaService,
  stanicaService,
  vrstaLinijeService,
} from './api';
import type {
  CreateRezervacijaDto,
  LinijaDto,
  PolazakDto,
  PromocijaDto,
  RezervacijaCenaDto,
  RezervacijaPotvrdaDto,
  StanicaDto,
  VrstaLinijeDto,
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
} from './components/forms/formTypes';
import { DashboardPage } from './pages/DashboardPage';
import { StationsPage } from './pages/StationsPage';
import { LinesPage } from './pages/LinesPage';
import { DeparturesPage } from './pages/DeparturesPage';
import { PromotionsPage } from './pages/PromotionsPage';
import { ReservationPage } from './pages/ReservationPage';
import { MyTicketsPage } from './pages/MyTicketsPage';
import type { MojaKartaDto, UpdateRezervacijaDto } from './model/RezervacijaDto';

interface AppProps {
  initialSection?: AppSection;
}

const ROUTES: Record<AppSection, '/' | '/rezervacija' | '/moje-karte' | '/administracija/stanice' | '/administracija/linije' | '/administracija/polasci' | '/administracija/promocije'> = {
  home: '/',
  rezervacija: '/rezervacija',
  karte: '/moje-karte',
  stanice: '/administracija/stanice',
  linije: '/administracija/linije',
  polasci: '/administracija/polasci',
  promocije: '/administracija/promocije',
};

const SECTION_TITLES: Record<AppSection, string> = {
  home: 'Pregled',
  rezervacija: 'Kupi kartu',
  karte: 'Moje karte',
  stanice: 'Stanice',
  linije: 'Linije',
  polasci: 'Polasci',
  promocije: 'Promocije',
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

  // Vrednosti formi za svaki tip šifarnika.
  const [stationForm, setStationForm] = useState<StationFormData>(EMPTY_STATION);
  const [lineForm, setLineForm] = useState<LineFormData>(EMPTY_LINE);
  const [departureForm, setDepartureForm] = useState<DepartureFormData>(EMPTY_DEPARTURE);
  const [promotionForm, setPromotionForm] = useState<PromotionFormData>(EMPTY_PROMOTION);

  // Stanje procesa rezervacije.
  const [searchResults, setSearchResults] = useState<PolazakDto[]>([]);
  const [selectedDeparture, setSelectedDeparture] = useState<PolazakDto | null>(null);
  const [reservationPricing, setReservationPricing] = useState<RezervacijaCenaDto | null>(null);
  const [pricingLoading, setPricingLoading] = useState(false);
  const pricingRequestId = useRef(0);
  const [reservation, setReservation] = useState<RezervacijaPotvrdaDto | null>(null);
  const [myTickets, setMyTickets] = useState<MojaKartaDto[]>([]);
  const [ticketsEmail, setTicketsEmail] = useState('');
  const [ticketsLoading, setTicketsLoading] = useState(false);
  const [ticketsError, setTicketsError] = useState('');

  /** Učitava sve šifarnike paralelno kako bi administracija bila ažurna. */
  async function loadData() {
    setLoading(true);
    setError('');
    try {
      const [stationData, lineData, departureData, promotionData, lineTypeData] = await Promise.all([
        stanicaService.getAll(),
        linijaService.getAll(),
        polazakService.getAll(),
        promocijaService.getAll(),
        vrstaLinijeService.getAll(),
      ]);

      setStations(stationData);
      setLines(lineData);
      setDepartures(departureData);
      setPromotions(promotionData);
      setLineTypes(lineTypeData);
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
  function openEntityModal(type: EntityType, item?: StanicaDto | LinijaDto | PolazakDto | PromocijaDto) {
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
          if (editingId) await polazakService.update(editingId, payload);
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
      const quote = await rezervacijaService.create(data);
      setReservation({ ...data, ...quote });
      setSelectedDeparture(null);
      setReservationPricing(null);
    } catch (reservationError) {
      setError(getErrorMessage(reservationError, 'Rezervacija nije uspela.'));
    } finally {
      setBusy(false);
    }
  }

  /** Učitava rezervaciju pronađenu prema unetoj email adresi. */
  async function searchMyTickets(email: string) {
    setTicketsLoading(true);
    setTicketsError('');
    setMyTickets([]);
    setTicketsEmail(email);
    try {
      const results = await rezervacijaService.getByEmail(email);
      setMyTickets(results);
    } catch (requestError) {
      setTicketsError(getErrorMessage(requestError, 'Pretraga karata nije uspela.'));
    } finally {
      setTicketsLoading(false);
    }
  }

  /** Čuva izmenjene podatke i osvežava prikaz karte. */
  async function updateMyTicket(id: number, data: UpdateRezervacijaDto) {
    const updated = await rezervacijaService.update(id, data);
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
    setTicketsEmail(data.email);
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

          {section === 'karte' && (
            <MyTicketsPage
              tickets={myTickets}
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
          stationValue={stationForm}
          lineValue={lineForm}
          departureValue={departureForm}
          promotionValue={promotionForm}
          onStationChange={setStationForm}
          onLineChange={setLineForm}
          onDepartureChange={setDepartureForm}
          onPromotionChange={setPromotionForm}
          onSubmit={saveEntity}
          onClose={closeEntityModal}
        />
      )}
      <ExchangeRateWidget />
    </div>
  );
}
