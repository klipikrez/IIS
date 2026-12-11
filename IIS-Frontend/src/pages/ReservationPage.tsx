import { useState, type FormEvent } from 'react';
import { ArrowRight, BadgePercent, CheckCircle2, Clock3, TrainFront, Users, X } from 'lucide-react';
import type {
  CreateRezervacijaDto,
  OpcijaCenovnikaDto,
  PolazakDto,
  PopustRezervacijeDto,
  PromocijaDto,
  RezervacijaCenaDto,
  RezervacijaPotvrdaDto,
  StanicaDto,
} from '../model';
import { getAvailablePromotionsForDeparture } from '../utils/promocije';

interface ReservationPageProps {
  stations: StanicaDto[];
  promotions: PromocijaDto[];
  results: PolazakDto[];
  selectedDeparture: PolazakDto | null;
  pricing: RezervacijaCenaDto | null;
  pricingLoading: boolean;
  reservation: RezervacijaPotvrdaDto | null;
  busy: boolean;
  onSearch: (criteria: { from: string; to: string; date: string }) => void;
  onSelectDeparture: (departure: PolazakDto | null) => void;
  onCreateReservation: (data: CreateRezervacijaDto) => void;
  onCheckReservation: (code: string) => void;
  onNewSearch: () => void;
}

const formatDateTime = (value: string) => new Date(value).toLocaleString('sr-RS', { dateStyle: 'medium', timeStyle: 'short' });
const formatTime = (value: string) => new Date(value).toLocaleTimeString('sr-RS', { hour: '2-digit', minute: '2-digit' });
const formatMoney = (value: number, currency: string) =>
  `${value.toLocaleString('sr-RS', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} ${currency}`;

/** Kompletan korisnički tok pretrage polazaka i rezervacije. */
export function ReservationPage({ stations, promotions, results, selectedDeparture, pricing, pricingLoading, reservation, busy, onSearch, onSelectDeparture, onCreateReservation, onCheckReservation, onNewSearch }: ReservationPageProps) {
  const [from, setFrom] = useState('');
  const [to, setTo] = useState('');
  const [travelDate, setTravelDate] = useState(new Date().toISOString().slice(0, 10));
  const [passenger, setPassenger] = useState({ firstName: '', lastName: '', email: '', seatIds: '' });
  const [priceChoice, setPriceChoice] = useState<{ departureId: number; priceId: string } | null>(null);
  const [promotionChoice, setPromotionChoice] = useState<{ departureId: number; promotionId: string } | null>(null);

  const seatIds = passenger.seatIds
    .split(/[ ,;]+/)
    .map(Number)
    .filter((id) => Number.isInteger(id) && id > 0);
  const passengerCount = seatIds.length;
  const selectedPriceId = priceChoice && priceChoice.departureId === selectedDeparture?.id ? priceChoice.priceId : '';
  const selectedPromotionId = promotionChoice && promotionChoice.departureId === selectedDeparture?.id ? promotionChoice.promotionId : '';
  const selectedPrice = pricing?.cenovnici.find((price) => price.cenovnikId === Number(selectedPriceId))
    ?? pricing?.cenovnici[0];
  const selectedPromotion = pricing?.popusti.find((promotion) => promotion.id === Number(selectedPromotionId));
  const totalPrice = selectedPrice
    ? selectedPrice.cena * passengerCount * (100 - (selectedPromotion?.procenatPopusta ?? 0)) / 100
    : null;

  const handleSearch = (event: FormEvent) => {
    event.preventDefault();
    onSearch({ from, to, date: travelDate });
  };

  const handleReservation = (event: FormEvent) => {
    event.preventDefault();
    if (!selectedDeparture) return;

    if (!selectedPrice) return;

    onCreateReservation({
      polazakId: selectedDeparture.id,
      imePutnika: passenger.firstName,
      prezimePutnika: passenger.lastName,
      email: passenger.email,
      mestoIds: seatIds,
      cenovnikId: selectedPrice.cenovnikId,
      promocijaId: selectedPromotion?.id ?? null,
    });
  };

  const clearAndRestart = () => {
    setPassenger({ firstName: '', lastName: '', email: '', seatIds: '' });
    setPriceChoice(null);
    setPromotionChoice(null);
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
              const bestPromotion = getAvailablePromotionsForDeparture(departure, promotions)[0];
              const discountedDeparturePrice = departure.cena != null && bestPromotion
                ? Number((departure.cena * (100 - bestPromotion.procenatPopusta) / 100).toFixed(2))
                : departure.cena;
              const duration = Math.max(1, Math.round((new Date(departure.vremeDolaska).getTime() - new Date(departure.vremePolaska).getTime()) / 60000));
              const origin = stations.find((station) => station.id === departure.polaznaStanicaId)?.naziv ?? `Stanica #${departure.polaznaStanicaId ?? '?'}`;
              const destination = stations.find((station) => station.id === departure.dolaznaStanicaId)?.naziv ?? `Stanica #${departure.dolaznaStanicaId ?? '?'}`;

              return (
                <article className={`departure-card ${isSelected ? 'chosen' : ''} ${bestPromotion ? 'departure-card--discount' : ''}`} key={departure.id}>
                  <div className="departure-time"><b>{formatTime(departure.vremePolaska)}</b><small>{new Date(departure.vremePolaska).toLocaleDateString('sr-RS')}</small></div>
                  <div className="journey-line"><span /><div className="journey-rail" /><span /></div>
                  <div className="departure-dest"><b>{origin} <ArrowRight size={14} /> {destination}</b><small>{departure.nazivLinije ?? `Linija #${departure.linijaId}`} · Dolazak {formatTime(departure.vremeDolaska)}</small></div>
                  <div className="departure-duration"><Clock3 size={15} />{duration} min</div>
                  <div className="departure-price">
                    {departure.cena == null
                      ? <small>{bestPromotion ? 'Dostupan popust' : 'Cena nije dostupna'}</small>
                      : <>
                        <small>CENA PO OSOBI</small>
                        {bestPromotion
                          ? <><s>{formatMoney(departure.cena, 'RSD')}</s><b>{formatMoney(discountedDeparturePrice ?? departure.cena, 'RSD')}</b></>
                          : <b>{formatMoney(departure.cena, 'RSD')}</b>}
                      </>}
                    {bestPromotion && <span className="discount-indicator"><BadgePercent size={14} /> Popust {bestPromotion.procenatPopusta}%</span>}
                  </div>
                  <button type="button" className={isSelected ? 'selected-btn' : 'outline-btn'} onClick={() => onSelectDeparture(departure)}>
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
          {pricingLoading && <div className="pricing-message">Učitavanje cena i dostupnih popusta…</div>}
          {!pricingLoading && pricing && pricing.cenovnici.length === 0 && (
            <div className="pricing-message pricing-message--empty">Za ovaj polazak trenutno nema važećeg cenovnika. Rezervacija nije dostupna.</div>
          )}
          <form onSubmit={handleReservation} className="booking-form">
            <div className="field"><label>Ime putnika</label><input required value={passenger.firstName} onChange={(event) => setPassenger({ ...passenger, firstName: event.target.value })} placeholder="Unesite ime" /></div>
            <div className="field"><label>Prezime putnika</label><input required value={passenger.lastName} onChange={(event) => setPassenger({ ...passenger, lastName: event.target.value })} placeholder="Unesite prezime" /></div>
            <div className="field"><label>Email adresa</label><input required type="email" value={passenger.email} onChange={(event) => setPassenger({ ...passenger, email: event.target.value })} placeholder="ime@email.com" /></div>
            <div className="field"><label>ID sedišta iz evidencije</label><input required value={passenger.seatIds} onChange={(event) => setPassenger({ ...passenger, seatIds: event.target.value })} placeholder="npr. 12, 13" /><small>Unesite ID-jeve sedišta razdvojene zarezom. Backend proverava raspoloživost.</small></div>
            <div className="field">
              <label htmlFor="reservation-price">Kategorija putnika i cena po osobi</label>
              <select id="reservation-price" required value={selectedPrice?.cenovnikId ?? ''} onChange={(event) => selectedDeparture && setPriceChoice({ departureId: selectedDeparture.id, priceId: event.target.value })} disabled={pricingLoading || !pricing?.cenovnici.length}>
                {!pricing?.cenovnici.length && <option value="">Nema važećih cena</option>}
                {pricing?.cenovnici.map((price: OpcijaCenovnikaDto) => (
                  <option key={price.cenovnikId} value={price.cenovnikId}>
                    {price.kategorijaPutnika} — {formatMoney(price.cena, price.valutaOznaka)}
                  </option>
                ))}
              </select>
              <small>Izabrana kategorija i cena važe za sve unete putnike.</small>
            </div>
            <div className="field">
              <label htmlFor="reservation-promotion">Dostupan popust</label>
              <select id="reservation-promotion" value={selectedPromotion?.id ?? ''} onChange={(event) => selectedDeparture && setPromotionChoice({ departureId: selectedDeparture.id, promotionId: event.target.value })} disabled={pricingLoading || !pricing?.popusti.length}>
                <option value="">Bez popusta</option>
                {pricing?.popusti.map((promotion: PopustRezervacijeDto) => (
                  <option key={promotion.id} value={promotion.id}>
                    {promotion.naziv} — {promotion.procenatPopusta}% popusta
                  </option>
                ))}
              </select>
              {selectedPromotion?.opis && <small>{selectedPromotion.opis}</small>}
            </div>
            <div className="booking-footer">
              <span><Users size={16} /> Broj putnika: <b>{passengerCount}</b></span>
              {selectedPromotion && selectedPrice && totalPrice !== null && (
                <span className="booking-savings">Ušteda: {formatMoney(selectedPrice.cena * passengerCount - totalPrice, selectedPrice.valutaOznaka)}</span>
              )}
              <span className="booking-total">{totalPrice === null ? 'Ukupno: —' : `Ukupno: ${formatMoney(totalPrice, selectedPrice?.valutaOznaka ?? '')}`}</span>
              <button className="primary-btn" disabled={busy || pricingLoading || !selectedPrice}>{busy ? 'Rezervacija…' : 'Potvrdi rezervaciju'} <ArrowRight size={16} /></button>
            </div>
          </form>
        </section>
      )}

      {reservation && (
        <section className="confirmation">
          <div className="confirm-icon"><CheckCircle2 size={30} /></div>
          <span className="eyebrow">KOD REZERVACIJE: {reservation.kodRezervacije}</span>
          <h2>{reservation.status === 'U obradi' ? 'Zahtev je u obradi' : reservation.status === 'Aktivna' ? 'Rezervacija potvrđena' : 'Rezervacija odbijena'}</h2>
          <p>{reservation.status === 'U obradi'
            ? 'Proverite ishod obrade pomoću koda rezervacije.'
            : reservation.status === 'Aktivna'
              ? 'Vaša rezervacija je uspešno potvrđena.'
              : 'Rezervacija nije mogla biti potvrđena.'}</p>
          <div className="confirm-details">
            <div><small>Putnik</small><b>{reservation.imePutnika} {reservation.prezimePutnika}</b></div>
            <div><small>Broj putnika</small><b>{reservation.brojPutnika ?? reservation.mestoIds.length}</b></div>
            <div><small>ID-jevi mesta</small><b>{reservation.mesta ?? reservation.mestoIds.join(', ')}</b></div>
            {reservation.ukupnaCena != null && reservation.valutaOznaka && (
              <div><small>Ukupna cena</small><b>{formatMoney(reservation.ukupnaCena, reservation.valutaOznaka)}</b></div>
            )}
            {reservation.nazivPromocije && <div><small>Iskorišćen popust ({reservation.procenatPopusta ?? 0}%)</small><b>{reservation.nazivPromocije}</b></div>}
          </div>
          <button className="outline-btn" disabled={busy} onClick={() => onCheckReservation(reservation.kodRezervacije)}>
            {busy ? 'Provera…' : 'Proveri ishod'}
          </button>
          <button className="outline-btn" onClick={clearAndRestart}>Nova pretraga</button>
        </section>
      )}
    </>
  );
}
