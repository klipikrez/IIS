import { useState, type FormEvent } from 'react';
import { CalendarDays, Clock3, Mail, Pencil, Search, Ticket, TrainFront, Users, X } from 'lucide-react';
import type { MojaKartaDto, UpdateRezervacijaDto } from '../model/RezervacijaDto';
import type { PretplatnaKartaDto } from '../model/PretplatnaKartaDto';

interface MyTicketsPageProps {
  tickets: MojaKartaDto[];
  subscriptionTickets: PretplatnaKartaDto[];
  searchedEmail: string;
  loading: boolean;
  error: string;
  onSearch: (email: string) => void;
  onUpdate: (id: number, data: UpdateRezervacijaDto) => Promise<void>;
}

const dateTime = (value: string) => new Date(value).toLocaleString('sr-RS', {
  dateStyle: 'medium',
  timeStyle: 'short',
});
const date = (value: string) =>
  new Date(value).toLocaleDateString('sr-RS');

const formatMoney = (value: number, currency: string) =>
  `${value.toLocaleString('sr-RS', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })} ${currency}`;

const reservationCountLabel = (count: number) => {
  if (count % 10 === 1 && count % 100 !== 11) return 'rezervacija';
  if ([2, 3, 4].includes(count % 10) && ![12, 13, 14].includes(count % 100)) return 'rezervacije';
  return 'rezervacija';
};

const time = (value: string) => new Date(value).toLocaleTimeString('sr-RS', {
  hour: '2-digit',
  minute: '2-digit',
});

function statusClass(status: string) {
  if (status === 'Aktivna') return 'ticket-status ticket-status--active';
  if (status === 'U obradi') return 'ticket-status ticket-status--pending';
  if (status === 'Istekla') return 'ticket-status ticket-status--expired';
  return 'ticket-status ticket-status--cancelled';
}

function seatsLabel(seats: string) {
  if (/^\s*\d+(?:\s*[,;]\s*\d+)*\s*$/.test(seats)) {
    return seats.split(/[,;]\s*/).join(', ');
  }
  return 'Podaci o mestima nisu dostupni';
}

function canEdit(ticket: MojaKartaDto) {
  return Date.parse(ticket.vremePolaska) > Date.now();
}

/** Prikazuje rezervacije i karte pronađene prema email adresi putnika. */
export function MyTicketsPage({
  tickets,
  subscriptionTickets,
  searchedEmail,
  loading,
  error,
  onSearch,
  onUpdate,
}: MyTicketsPageProps) {
  const [email, setEmail] = useState(searchedEmail);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [editForm, setEditForm] = useState({ imePutnika: '', prezimePutnika: '', email: '', mesta: '' });
  const [editError, setEditError] = useState('');
  const [saving, setSaving] = useState(false);

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
  event.preventDefault();

  if (email.trim() && !loading && !saving) {
    setEditingId(null);
    setEditError('');
    onSearch(email.trim());
  }
}

  function startEditing(ticket: MojaKartaDto) {
    setEditingId(ticket.id);
    setEditError('');
    setEditForm({
      imePutnika: ticket.imePutnika,
      prezimePutnika: ticket.prezimePutnika,
      email: ticket.email,
      mesta: /^\s*\d+(?:\s*[,;]\s*\d+)*\s*$/.test(ticket.mesta) ? ticket.mesta : '',
    });
  }

  async function handleEditSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (editingId === null) return;

    const rawSeats = editForm.mesta.trim();
    if (!/^\d+(?:\s*[,;]\s*\d+)*$/.test(rawSeats)) {
      setEditError('Unesite ID-jeve mesta razdvojene zarezom.');
      return;
    }

    const mestoIds = rawSeats.split(/[,;]\s*/).map(Number);
    if (mestoIds.some((id) => !Number.isSafeInteger(id) || id <= 0) || new Set(mestoIds).size !== mestoIds.length) {
      setEditError('ID-jevi mesta moraju biti pozitivni i jedinstveni.');
      return;
    }

    setSaving(true);
    setEditError('');
    try {
      await onUpdate(editingId, {
        imePutnika: editForm.imePutnika.trim(),
        prezimePutnika: editForm.prezimePutnika.trim(),
        email: editForm.email.trim(),
        mestoIds,
      });
      setEmail(editForm.email.trim());
      setEditingId(null);
    } catch (updateError) {
      setEditError(updateError instanceof Error ? updateError.message : 'Izmena rezervacije nije uspela.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <section className="page-stack">
      <div className="page-intro">
        <div>
          <span className="eyebrow">PUTOVANJA NA JEDNOM MESTU</span>
          <h1>Moje karte</h1>
          <p>
  Unesite email adresu koju ste koristili prilikom
  rezervacije ili kupovine pretplatne karte.
          </p>
        </div>
        <div className="page-intro-icon"><Ticket size={28} /></div>
      </div>

      <form className="ticket-search panel" onSubmit={handleSubmit}>
        <label htmlFor="tickets-email">Email adresa</label>
        <div className="ticket-search-row">
          <div className="ticket-email-input">
            <Mail size={18} />
            <input
              id="tickets-email"
              type="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              placeholder="ime.prezime@example.com"
              required
            />
          </div>
          <button className="button button-primary" type="submit" disabled={loading || saving}>
            <Search size={17} /> {loading ? 'Pretraga…' : 'Pronađi karte'}
          </button>
        </div>
        {error && <p className="ticket-search-error" role="alert">{error}</p>}
      </form>

                {searchedEmail && !loading && (
            <div className="ticket-results-heading">
              <div>
                <h2>Pronađene karte</h2>
                <p>Rezultati za {searchedEmail}</p>
              </div>

              <span className="ticket-count">
                Ukupno: {tickets.length + subscriptionTickets.length}
              </span>
            </div>
          )}

        {searchedEmail &&
          !loading &&
          !error &&
          tickets.length === 0 &&
          subscriptionTickets.length === 0 && (
            <div className="empty-state panel">
              <Ticket size={30} />
              <h3>Nema pronađenih karata</h3>
              <p>
                Za unetu email adresu nismo pronašli
                obične ni pretplatne karte.
              </p>
            </div>
        )}

        {searchedEmail && !loading && (
          <div className="ticket-results-heading">
            <div>
              <h2>Obične karte</h2>
            </div>

            <span className="ticket-count">
              {tickets.length} {reservationCountLabel(tickets.length)}
            </span>
          </div>
        )}

      {searchedEmail && !loading && !error && tickets.length === 0 && (
        <div className="empty-state panel">
          <Ticket size={30} />
          <h3>Nema pronađenih karata</h3>
          <p>Za unetu email adresu nismo pronašli nijednu rezervaciju.</p>
        </div>
      )}

      <div className="ticket-list">
        {tickets.map((ticket) => (
          <article className="travel-ticket panel" key={ticket.id}>
            <div className="travel-ticket-main">
              <div className="travel-ticket-topline">
                <span className="ticket-code"><Ticket size={15} /> {ticket.kodRezervacije}</span>
                <span className={statusClass(ticket.status)}>{ticket.status}</span>
              </div>

              <div className="ticket-route">
                <div className="ticket-station-time">
                  <strong>{time(ticket.vremePolaska)}</strong>
                  <span>{ticket.nazivLinije || `Polazak #${ticket.polazakId}`}</span>
                </div>
                <div className="ticket-route-line"><span /><TrainFront size={20} /><span /></div>
                <div className="ticket-station-time ticket-station-time--end">
                  <strong>{time(ticket.vremeDolaska)}</strong>
                  <span>Dolazak</span>
                </div>
              </div>

              <div className="ticket-details">
                <span><CalendarDays size={15} /> {dateTime(ticket.vremePolaska)}</span>
                <span><Users size={15} /> {ticket.brojPutnika} {ticket.brojPutnika === 1 ? 'putnik' : 'putnika'}</span>
                <span><Clock3 size={15} /> Kreirana: {dateTime(ticket.datumKreiranja)}</span>
              </div>
            </div>

            <div className="travel-ticket-aside">
              <div className="ticket-passenger">
                <small>PUTNIK</small>
                <strong>{ticket.imePutnika} {ticket.prezimePutnika}</strong>
              </div>
              <div className="ticket-seats">
                <small>MESTA</small>
                <strong>{seatsLabel(ticket.mesta)}</strong>
              </div>
              {ticket.ukupnaCena != null && (
                <div className="ticket-price">
                  <small>UKUPNA CENA</small>
                  <strong>{ticket.ukupnaCena.toLocaleString('sr-RS')} {ticket.valutaOznaka ?? ''}</strong>
                  {ticket.nazivPromocije && <span className="ticket-discount">Popust: {ticket.nazivPromocije}</span>}
                </div>
              )}
              {canEdit(ticket) && (
                <button className="outline-btn ticket-edit-button" type="button" onClick={() => startEditing(ticket)}>
                  <Pencil size={15} /> Izmeni rezervaciju
                </button>
              )}
            </div>

            {editingId === ticket.id && (
              <form className="ticket-edit-form" onSubmit={(event) => void handleEditSubmit(event)}>
                <div className="ticket-edit-heading">
                  <div><span className="eyebrow">IZMENA REZERVACIJE</span><h3>Podaci putnika i mesta</h3></div>
                  <button className="icon-btn" type="button" aria-label="Zatvori izmenu" onClick={() => { setEditingId(null); setEditError(''); }}>
                    <X size={17} />
                  </button>
                </div>
                <div className="ticket-edit-fields">
                  <div className="field"><label htmlFor={`ticket-first-${ticket.id}`}>Ime putnika</label><input id={`ticket-first-${ticket.id}`} required minLength={2} maxLength={100} value={editForm.imePutnika} onChange={(event) => setEditForm({ ...editForm, imePutnika: event.target.value })} /></div>
                  <div className="field"><label htmlFor={`ticket-last-${ticket.id}`}>Prezime putnika</label><input id={`ticket-last-${ticket.id}`} required minLength={2} maxLength={100} value={editForm.prezimePutnika} onChange={(event) => setEditForm({ ...editForm, prezimePutnika: event.target.value })} /></div>
                  <div className="field"><label htmlFor={`ticket-email-${ticket.id}`}>Email adresa</label><input id={`ticket-email-${ticket.id}`} type="email" required maxLength={254} value={editForm.email} onChange={(event) => setEditForm({ ...editForm, email: event.target.value })} /></div>
                  <div className="field"><label htmlFor={`ticket-seats-${ticket.id}`}>ID-jevi mesta</label><input id={`ticket-seats-${ticket.id}`} required value={editForm.mesta} onChange={(event) => setEditForm({ ...editForm, mesta: event.target.value })} placeholder="npr. 12, 13" /><small>Unesite ID-jeve mesta razdvojene zarezom.</small></div>
                </div>
                {editError && <p className="ticket-edit-error" role="alert">{editError}</p>}
                <div className="ticket-edit-actions">
                  <button className="outline-btn" type="button" onClick={() => { setEditingId(null); setEditError(''); }}>Odustani</button>
                  <button className="button button-primary" type="submit" disabled={saving}>
                    {saving ? 'Čuvanje…' : 'Sačuvaj izmene'}
                  </button>
                </div>
              </form>
            )}
          </article>
        ))}
      </div>
       {searchedEmail && !loading && !error && tickets.length === 0 &&
        subscriptionTickets.length > 0 && (
          <div className="empty-state panel">
            <Ticket size={24} />
            <p>Nema pronađenih običnih karata.</p>
          </div>
      )}

      {/* PRETPLATNE KARTE */}

      {searchedEmail && !loading && (
        <div className="ticket-results-heading">
          <div>
            <h2>Pretplatne karte</h2>
          </div>

          <span className="ticket-count">
            Ukupno: {subscriptionTickets.length}
          </span>
        </div>
      )}

      {searchedEmail && !loading && !error &&
        subscriptionTickets.length === 0 && tickets.length > 0 && (
          <div className="empty-state panel">
            <Ticket size={24} />
            <p>Nema pronađenih pretplatnih karata.</p>
          </div>
      )}

      <div className="ticket-list">
        {subscriptionTickets.map((ticket) => (
          <article
            className="travel-ticket panel"
            key={ticket.id}
          >
            <div className="travel-ticket-main">

              <div className="travel-ticket-topline">
                <span className="ticket-code">
                  <Ticket size={15} />
                  Pretplatna karta #{ticket.id}
                </span>

                <span className={statusClass(ticket.status)}>
                  {ticket.status}
                </span>
              </div>

              <div className="ticket-route">

                <div className="ticket-station-time">
                  <strong>{ticket.linijaNaziv}</strong>
                  <span>{ticket.vrstaLinijeNaziv}</span>
                </div>

                <div className="ticket-route-line">
                  <span />
                  <TrainFront size={20} />
                  <span />
                </div>

                <div className="ticket-station-time ticket-station-time--end">
                  <strong>{ticket.trajanjeDana} dana</strong>
                  <span>{ticket.tipPretplateNaziv}</span>
                </div>

              </div>

              <div className="ticket-details">

                <span>
                  <CalendarDays size={15} />
                  Važi od: {date(ticket.datumPocetka)}
                </span>

                <span>
                  <CalendarDays size={15} />
                  Datum isteka: {date(ticket.datumIsteka)}
                </span>

                <span>
                  <Clock3 size={15} />
                  Kupljena: {dateTime(ticket.datumKupovine)}
                </span>

              </div>
            </div>

            <div className="travel-ticket-aside">

              <div className="ticket-passenger">
                <small>PUTNIK</small>

                <strong>
                  {ticket.imePutnika} {ticket.prezimePutnika}
                </strong>
              </div>

              <div className="ticket-seats">
                <small>KATEGORIJA PUTNIKA</small>

                <strong>
                  {ticket.kategorijaPutnikaNaziv}
                </strong>
              </div>

              <div className="ticket-seats">
                <small>TIP PRETPLATE</small>

                <strong>
                  {ticket.tipPretplateNaziv}
                </strong>
              </div>

              <div className="ticket-price">
                <small>UKUPNA CENA</small>

                <strong>
                  {formatMoney(
                    ticket.ukupnaCena,
                    ticket.valutaOznaka
                  )}
                </strong>
              </div>

            </div>
          </article>
        ))}
      </div>
    </section>
  );
}
