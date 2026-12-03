import { useState, type FormEvent } from 'react';
import { CalendarDays, Clock3, Mail, Search, Ticket, TrainFront, Users } from 'lucide-react';
import type { MojaKartaDto } from '../model/RezervacijaDto';

interface MyTicketsPageProps {
  tickets: MojaKartaDto[];
  searchedEmail: string;
  loading: boolean;
  error: string;
  onSearch: (email: string) => void;
}

const dateTime = (value: string) => new Date(value).toLocaleString('sr-RS', {
  dateStyle: 'medium',
  timeStyle: 'short',
});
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

/** Prikazuje rezervacije i karte pronađene prema email adresi putnika. */
export function MyTicketsPage({ tickets, searchedEmail, loading, error, onSearch }: MyTicketsPageProps) {
  const [email, setEmail] = useState(searchedEmail);

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (email.trim()) onSearch(email.trim());
  }

  return (
    <section className="page-stack">
      <div className="page-intro">
        <div>
          <span className="eyebrow">PUTOVANJA NA JEDNOM MESTU</span>
          <h1>Moje karte</h1>
          <p>Unesite email adresu koju ste naveli prilikom rezervacije da biste pronašli svoje karte.</p>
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
          <button className="button button-primary" type="submit" disabled={loading}>
            <Search size={17} /> {loading ? 'Pretraga…' : 'Pronađi karte'}
          </button>
        </div>
        {error && <p className="ticket-search-error" role="alert">{error}</p>}
      </form>

      {searchedEmail && !loading && !error && (
        <div className="ticket-results-heading">
          <div>
            <h2>Pronađene rezervacije</h2>
            <p>Rezultati za {searchedEmail}</p>
          </div>
          <span className="ticket-count">{tickets.length} {reservationCountLabel(tickets.length)}</span>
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
                  <strong>{ticket.ukupnaCena.toLocaleString('sr-RS')} RSD</strong>
                </div>
              )}
              {ticket.status === 'U obradi' && (
                <p className="ticket-expiry">Rezervacija važi do {dateTime(ticket.rokVazenja)}</p>
              )}
            </div>
          </article>
        ))}
      </div>
    </section>
  );
}
