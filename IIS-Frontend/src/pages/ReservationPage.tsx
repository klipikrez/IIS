import { useState, type FormEvent } from 'react';
import { ArrowRight, CheckCircle2, Clock3, TrainFront, Users, X } from 'lucide-react';
import type { PolazakDto, RezervacijaPotvrdaDto, StanicaDto, CreateRezervacijaDto } from '../model';

interface ReservationPageProps {
  stations: StanicaDto[];
  results: PolazakDto[];
  selectedDeparture: PolazakDto | null;
  reservation: RezervacijaPotvrdaDto | null;
  busy: boolean;
  onSearch: (criteria: { from: string; to: string; date: string }) => void;
  onSelectDeparture: (departure: PolazakDto | null) => void;
  onCreateReservation: (data: CreateRezervacijaDto) => void;
  onNewSearch: () => void;
}

const formatDateTime = (value: string) => new Date(value).toLocaleString('sr-RS', { dateStyle: 'medium', timeStyle: 'short' });
const formatTime = (value: string) => new Date(value).toLocaleTimeString('sr-RS', { hour: '2-digit', minute: '2-digit' });

/** Kompletan korisnički tok pretrage polazaka i privremene rezervacije. */
export function ReservationPage({ stations, results, selectedDeparture, reservation, busy, onSearch, onSelectDeparture, onCreateReservation, onNewSearch }: ReservationPageProps) {
  const [from, setFrom] = useState('');
  const [to, setTo] = useState('');
  const [travelDate, setTravelDate] = useState(new Date().toISOString().slice(0, 10));
  const [passenger, setPassenger] = useState({ firstName: '', lastName: '', email: '', seatIds: '' });

  const handleSearch = (event: FormEvent) => {
    event.preventDefault();
    onSearch({ from, to, date: travelDate });
  };

  const handleReservation = (event: FormEvent) => {
    event.preventDefault();
    if (!selectedDeparture) return;

    const seatIds = passenger.seatIds
      .split(/[ ,;]+/)
      .map(Number)
      .filter((id) => Number.isInteger(id) && id > 0);

    onCreateReservation({
      polazakId: selectedDeparture.id,
      imePutnika: passenger.firstName,
      prezimePutnika: passenger.lastName,
      email: passenger.email,
      mestoIds: seatIds,
    });
  };

  const clearAndRestart = () => {
    setPassenger({ firstName: '', lastName: '', email: '', seatIds: '' });
    onNewSearch();
  };

  return (
    <>
      <div className="page-intro">
        <span className="eyebrow">REZERVACIJA / REGIONALNI SAOBRAĆAJ</span>
        <h2>Gde želite da putujete?</h2>
        <p>Izaberite polaznu i dolaznu stanicu i datum putovanja.</p>
      </div>

      <form className="search-panel" onSubmit={handleSearch}>
        <div className="field">
          <label>Polazna stanica</label>
          <select value={from} onChange={(event) => setFrom(event.target.value)}>
            <option value="">Sve polazne stanice</option>
            {stations.filter((station) => station.status === 'Aktivan').map((station) => (
              <option key={station.id} value={station.id}>{station.naziv} — {station.naselje}</option>
            ))}
          </select>
        </div>
        <div className="swap-mark"><ArrowRight size={17} /></div>
        <div className="field">
          <label>Dolazna stanica</label>
          <select value={to} onChange={(event) => setTo(event.target.value)}>
            <option value="">Sve dolazne stanice</option>
            {stations.filter((station) => station.status === 'Aktivan').map((station) => (
              <option key={station.id} value={station.id}>{station.naziv} — {station.naselje}</option>
            ))}
          </select>
        </div>
        <div className="field">
          <label>Datum putovanja</label>
          <input type="date" value={travelDate} onChange={(event) => setTravelDate(event.target.value)} required />
        </div>
        <button className="primary-btn search-submit" disabled={busy}>{busy ? 'Pretraga…' : 'Pretraži polaske'}</button>
      </form>

      {results.length > 0 && (
        <>
          <div className="section-heading results-heading">
            <div><span className="eyebrow">DOSTUPNE OPCIJE</span><h2>Izaberite polazak <small>{results.length} rezultata</small></h2></div>
          </div>
          <div className="departure-list">
            {results.map((departure) => {
              const isSelected = selectedDeparture?.id === departure.id;
              const duration = Math.max(1, Math.round((new Date(departure.vremeDolaska).getTime() - new Date(departure.vremePolaska).getTime()) / 60000));
              const origin = stations.find((station) => station.id === departure.polaznaStanicaId)?.naziv ?? `Stanica #${departure.polaznaStanicaId ?? '?'}`;
              const destination = stations.find((station) => station.id === departure.dolaznaStanicaId)?.naziv ?? `Stanica #${departure.dolaznaStanicaId ?? '?'}`;

              return (
                <article className={`departure-card ${isSelected ? 'chosen' : ''}`} key={departure.id}>
                  <div className="departure-time"><b>{formatTime(departure.vremePolaska)}</b><small>{new Date(departure.vremePolaska).toLocaleDateString('sr-RS')}</small></div>
                  <div className="journey-line"><span /><div className="journey-rail" /><span /></div>
                  <div className="departure-dest"><b>{origin} <ArrowRight size={14} /> {destination}</b><small>{departure.nazivLinije ?? `Linija #${departure.linijaId}`} · Dolazak {formatTime(departure.vremeDolaska)}</small></div>
                  <div className="departure-duration"><Clock3 size={15} />{duration} min</div>
                  <button className={isSelected ? 'selected-btn' : 'outline-btn'} onClick={() => onSelectDeparture(departure)}>
                    {isSelected ? 'Izabrano' : 'Izaberi polazak'}
                  </button>
                </article>
              );
            })}
          </div>
        </>
      )}

      {selectedDeparture && (
        <section className="panel booking-panel">
          <div className="panel-title">
            <div><span className="eyebrow">KORAK 2 / PODACI PUTNIKA</span><h3>Rezervišite svoja mesta</h3></div>
            <button className="icon-btn" type="button" onClick={() => onSelectDeparture(null)}><X size={17} /></button>
          </div>
          <div className="selected-trip"><TrainFront size={21} /><div><b>{selectedDeparture.nazivLinije ?? `Linija #${selectedDeparture.linijaId}`}</b><small>{formatDateTime(selectedDeparture.vremePolaska)} → {formatDateTime(selectedDeparture.vremeDolaska)}</small></div></div>
          <form onSubmit={handleReservation} className="booking-form">
            <div className="field"><label>Ime putnika</label><input required value={passenger.firstName} onChange={(event) => setPassenger({ ...passenger, firstName: event.target.value })} placeholder="Unesite ime" /></div>
            <div className="field"><label>Prezime putnika</label><input required value={passenger.lastName} onChange={(event) => setPassenger({ ...passenger, lastName: event.target.value })} placeholder="Unesite prezime" /></div>
            <div className="field"><label>Email adresa</label><input required type="email" value={passenger.email} onChange={(event) => setPassenger({ ...passenger, email: event.target.value })} placeholder="ime@email.com" /></div>
            <div className="field"><label>ID sedišta iz evidencije</label><input required value={passenger.seatIds} onChange={(event) => setPassenger({ ...passenger, seatIds: event.target.value })} placeholder="npr. 12, 13" /><small>Unesite ID-jeve sedišta razdvojene zarezom. Backend proverava raspoloživost.</small></div>
            <div className="booking-footer">
              <span><Users size={16} /> Broj putnika: <b>{passenger.seatIds.split(/[ ,;]+/).filter((id) => /^\d+$/.test(id) && Number(id) > 0).length}</b></span>
              <button className="primary-btn" disabled={busy}>{busy ? 'Rezervacija…' : 'Potvrdi rezervaciju'} <ArrowRight size={16} /></button>
            </div>
          </form>
        </section>
      )}

      {reservation && (
        <section className="confirmation">
          <div className="confirm-icon"><CheckCircle2 size={30} /></div>
          <span className="eyebrow">REZERVACIJA JE KREIRANA</span>
          <h2>Vaše mesto vas čeka!</h2>
          <p>Privremena rezervacija je uspešno kreirana. Važi 15 minuta.</p>
          <div className="confirm-details">
            <div><small>Putnik</small><b>{reservation.imePutnika} {reservation.prezimePutnika}</b></div>
            <div><small>Broj putnika</small><b>{reservation.mestoIds.length}</b></div>
            <div><small>ID-jevi mesta</small><b>{reservation.mestoIds.join(', ')}</b></div>
          </div>
          <button className="outline-btn" onClick={clearAndRestart}>Nova pretraga</button>
        </section>
      )}
    </>
  );
}
