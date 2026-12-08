import { useEffect, useState, type FormEvent } from 'react';
import { ArrowRight, CheckCircle2, CalendarDays, TrainFront, } from 'lucide-react';
import type { LinijaDto, VrstaLinijeDto, KategorijaPutnikaDto, TipPretplateDto, PretplatnaKartaCenaDto, PretplatnaKartaDto, } from '../model';
import { pretplatnaKartaService } from '../api/pretplatnaKartaService';
interface SubscriptionPurchasePageProps {
    lines: LinijaDto[];
    lineTypes: VrstaLinijeDto[];
    kategorije: KategorijaPutnikaDto[];
    tipoviPretplate: TipPretplateDto[];
}
const formatDate = (value: string) => new Date(value).toLocaleDateString('sr-RS');
const formatMoney = (value: number, currency: string) => `${value.toLocaleString('sr-RS', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
})} ${currency}`;
const getTodayDate = () => {
    const today = new Date();
    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
};
const calculateAge = (birthDate: string): number | null => {
    if (!birthDate || birthDate > getTodayDate()) {
        return null;
    }
    const birth = new Date(`${birthDate}T00:00:00`);
    const today = new Date();
    if (Number.isNaN(birth.getTime())) {
        return null;
    }
    let age = today.getFullYear() - birth.getFullYear();
    const monthDifference = today.getMonth() - birth.getMonth();
    if (monthDifference < 0 ||
        (monthDifference === 0 &&
            today.getDate() < birth.getDate())) {
        age--;
    }
    return age >= 0 ? age : null;
};
export function SubscriptionPurchasePage({ lines, lineTypes, kategorije, tipoviPretplate, }: SubscriptionPurchasePageProps) {
    const [passenger, setPassenger] = useState({
        firstName: '',
        lastName: '',
        email: '',
    });
    const [datumRodjenja, setDatumRodjenja] = useState('');
    const [vrstaLinijeId, setVrstaLinijeId] = useState('');
    const [linijaId, setLinijaId] = useState('');
    const [tipPretplateId, setTipPretplateId] = useState('');
    const [pricing, setPricing] = useState<PretplatnaKartaCenaDto | null>(null);
    const [confirmation, setConfirmation] = useState<PretplatnaKartaDto | null>(null);
    const [pricingLoading, setPricingLoading] = useState(false);
    const [busy, setBusy] = useState(false);
    const [pricingError, setPricingError] = useState('');
    const [purchaseError, setPurchaseError] = useState('');
    const activeLineTypes = lineTypes.filter((type) => type.status === 'Aktivan');
    const availableLines = lines.filter((line) => line.status === 'Aktivan' &&
        line.vrstaLinijeId === Number(vrstaLinijeId));
    const starostPutnika = calculateAge(datumRodjenja);
    const activeCategories = kategorije.filter((category) => category.status === 'Aktivan' &&
        starostPutnika !== null &&
        (category.minimalneGodine == null ||
            starostPutnika >= category.minimalneGodine) &&
        (category.maksimalneGodine == null ||
            starostPutnika <= category.maksimalneGodine));
    const selectedCategory = activeCategories.length === 1
        ? activeCategories[0]
        : null;
    const kategorijaPutnikaId = selectedCategory ? String(selectedCategory.id) : '';
    const activeSubscriptionTypes = tipoviPretplate.filter((type) => type.status === 'Aktivan');
    const selectedLine = availableLines.find((line) => line.id === Number(linijaId));
    // Automatsko učitavanje cene nakon izbora svih opcija
    useEffect(() => {
        let cancelled = false;
        if (!linijaId ||
            !tipPretplateId ||
            !kategorijaPutnikaId ||
            !datumRodjenja ||
            starostPutnika === null) {
            setPricing(null);
            setPricingError('');
            setPricingLoading(false);
            return;
        }
        const loadPrice = async () => {
            setPricing(null);
            setPricingError('');
            setPricingLoading(true);
            try {
                const result = await pretplatnaKartaService.getPrice(Number(linijaId), Number(tipPretplateId), Number(kategorijaPutnikaId), datumRodjenja);
                if (!cancelled) {
                    setPricing(result);
                }
            }
            catch (error) {
                if (!cancelled) {
                    setPricingError(error instanceof Error
                        ? error.message
                        : 'Nije moguće učitati cenu pretplatne karte.');
                }
            }
            finally {
                if (!cancelled) {
                    setPricingLoading(false);
                }
            }
        };
        void loadPrice();
        return () => {
            cancelled = true;
        };
    }, [
        linijaId,
        tipPretplateId,
        kategorijaPutnikaId,
        datumRodjenja,
        starostPutnika,
    ]);
    // Poništavanje prethodne cene pri promeni izbora
    const clearPricing = () => {
        setPricing(null);
        setPricingError('');
        setPurchaseError('');
    };
    // Kupovina pretplatne karte
    const handlePurchase = async (event: FormEvent) => {
        event.preventDefault();
        if (!pricing ||
            pricingLoading ||
            busy ||
            !datumRodjenja ||
            starostPutnika === null) {
            return;
        }
        if (!selectedCategory) {
            setPurchaseError('Nije moguće odrediti kategoriju putnika.');
            return;
        }
        setBusy(true);
        setPurchaseError('');
        try {
            const result = await pretplatnaKartaService.create({
                imePutnika: passenger.firstName.trim(),
                prezimePutnika: passenger.lastName.trim(),
                userEmail: passenger.email.trim(),
                linijaId: Number(linijaId),
                tipPretplateId: Number(tipPretplateId),
                kategorijaPutnikaId: Number(kategorijaPutnikaId),
                datumRodjenja: datumRodjenja,
            });
            setConfirmation(result);
        }
        catch (error) {
            setPurchaseError(error instanceof Error
                ? error.message
                : 'Kupovina pretplatne karte nije uspela.');
        }
        finally {
            setBusy(false);
        }
    };
    // Priprema forme za novu kupovinu
    const clearAndRestart = () => {
        setPassenger({
            firstName: '',
            lastName: '',
            email: '',
        });
        setDatumRodjenja('');
        setVrstaLinijeId('');
        setLinijaId('');
        setTipPretplateId('');
        setPricing(null);
        setConfirmation(null);
        setPricingError('');
        setPurchaseError('');
    };
    return (<>
      <div className="page-intro">
        <span className="eyebrow">
          KUPOVINA / PRETPLATNE KARTE
        </span>

        <h2>Kupite pretplatnu kartu</h2>

        <p>
          Unesite podatke o putniku, izaberite željenu liniju
          i trajanje pretplate. Kategorija se određuje automatski.
        </p>
      </div>

      {!confirmation && (<section className="panel booking-panel">

          <div className="panel-title">
            <div>
              <span className="eyebrow">
                PODACI O PRETPLATI
              </span>

              <h3>Izaberite svoju pretplatnu kartu</h3>
            </div>
          </div>

          <form className="booking-form" onSubmit={handlePurchase}>
            <div className="field">
              <label htmlFor="subscription-first-name">
                Ime putnika
              </label>

              <input id="subscription-first-name" required maxLength={100} disabled={busy} value={passenger.firstName} onChange={(event) => setPassenger({
                ...passenger,
                firstName: event.target.value,
            })} placeholder="Unesite ime"/>
            </div>

            <div className="field">
              <label htmlFor="subscription-last-name">
                Prezime putnika
              </label>

              <input id="subscription-last-name" required maxLength={100} disabled={busy} value={passenger.lastName} onChange={(event) => setPassenger({
                ...passenger,
                lastName: event.target.value,
            })} placeholder="Unesite prezime"/>
            </div>

            <div className="field">
              <label htmlFor="subscription-email">
                Email adresa
              </label>

              <input id="subscription-email" required type="email" maxLength={254} disabled={busy} value={passenger.email} onChange={(event) => setPassenger({
                ...passenger,
                email: event.target.value,
            })} placeholder="ime@email.com"/>
            </div>
                      <div className="field">
              <label htmlFor="subscription-birth-date">
                Datum rođenja
              </label>

              <input id="subscription-birth-date" type="date" required max={getTodayDate()} disabled={busy} value={datumRodjenja} onChange={(event) => {
                clearPricing();
                setDatumRodjenja(event.target.value);
            }}/>
            </div>

            <div className="field">
              <label htmlFor="subscription-age">
                Starost putnika
              </label>

              <input id="subscription-age" readOnly value={starostPutnika !== null
                ? `${starostPutnika} god.`
                : '—'}/>
            </div>

            <div className="field">
              <label htmlFor="subscription-line-type">
                Vrsta linije
              </label>

              <select id="subscription-line-type" required disabled={busy} value={vrstaLinijeId} onChange={(event) => {
                clearPricing();
                setVrstaLinijeId(event.target.value);
                setLinijaId('');
            }}>
                <option value="">
                  Izaberite vrstu linije
                </option>

                {activeLineTypes.map((type) => (<option key={type.id} value={type.id}>
                    {type.naziv}
                  </option>))}
              </select>
            </div>

            <div className="field">
              <label htmlFor="subscription-line">
                Linija
              </label>

              <select id="subscription-line" required value={linijaId} disabled={!vrstaLinijeId || busy} onChange={(event) => {
                clearPricing();
                setLinijaId(event.target.value);
            }}>
                <option value="">
                  Izaberite liniju
                </option>

                {availableLines.map((line) => (<option key={line.id} value={line.id}>
                    {line.naziv}
                  </option>))}
              </select>
            </div>

            <div className="field">
                    <label htmlFor="subscription-category">
                      Kategorija putnika
                    </label>

                    <input id="subscription-category" readOnly value={selectedCategory?.naziv ?? '—'}/>

                    {starostPutnika === null && (<small>
                        Kategorija se određuje na osnovu datuma rođenja.
                      </small>)}

                    {starostPutnika !== null &&
                activeCategories.length === 0 && (<small role="alert">
                          Ne postoji aktivna kategorija za ovu starost.
                        </small>)}

                    {starostPutnika !== null &&
                activeCategories.length > 1 && (<small role="alert">
                          Postoji više kategorija za ovu starost.
                          Obratite se administratoru.
                        </small>)}
                  </div>

            <div className="field">
              <label htmlFor="subscription-type">
                Tip pretplate
              </label>

              <select id="subscription-type" required disabled={busy} value={tipPretplateId} onChange={(event) => {
                clearPricing();
                setTipPretplateId(event.target.value);
            }}>
                <option value="">
                  Izaberite tip pretplate
                </option>

                {activeSubscriptionTypes.map((type) => (<option key={type.id} value={type.id}>
                    {type.naziv} — {type.trajanjeDana} dana
                  </option>))}
              </select>
            </div>

            <div className="field">
              <label>Datum početka važenja</label>

              <input readOnly value={pricing
                ? formatDate(pricing.datumPocetka)
                : '—'}/>
            </div>

            <div className="field">
              <label>Datum isteka pretplate</label>

              <input readOnly value={pricing
                ? formatDate(pricing.datumIsteka)
                : '—'}/>
            </div>

            {pricingLoading && (<div className="pricing-message">
                Učitavanje cene pretplatne karte…
              </div>)}

            {pricingError && (<div className="pricing-message pricing-message--empty" role="alert">
                {pricingError}
              </div>)}

            {purchaseError && (<div className="pricing-message pricing-message--empty" role="alert">
                {purchaseError}
              </div>)}

            {pricing && (<>
    <div className="field">
      <label>Osnovna cena</label>

      <input readOnly value={formatMoney(pricing.osnovnaCena, pricing.valutaOznaka)}/>
    </div>

          <div className="field">
            <label>Procenat popusta</label>

            <input readOnly value={`${pricing.procenatPopusta.toLocaleString('sr-RS', {
                    maximumFractionDigits: 2,
                })}%`}/>
          </div>

          <div className="field">
            <label>Iznos popusta</label>

            <input readOnly value={formatMoney(pricing.iznosPopusta, pricing.valutaOznaka)}/>
          </div>
        </>)}

            <div className="booking-footer">

              {selectedLine && (<span>
                  <TrainFront size={16}/>
                  {selectedLine.naziv}
                </span>)}

              {pricing && (<span>
                  <CalendarDays size={16}/>
                  Trajanje: <b>{pricing.trajanjeDana} dana</b>
                </span>)}

              <span className="booking-total">
                {pricing
                ? `Ukupno: ${formatMoney(pricing.cena, pricing.valutaOznaka)}`
                : 'Ukupno: —'}
              </span>

              <button type="submit" className="primary-btn" disabled={busy || pricingLoading || !pricing || !selectedCategory}>
                {busy
                ? 'Kupovina…'
                : 'Kupi pretplatnu kartu'}

                <ArrowRight size={16}/>
              </button>

            </div>
          </form>
        </section>)}

      {confirmation && (<section className="confirmation">

          <div className="confirm-icon">
            <CheckCircle2 size={30}/>
          </div>

          <span className="eyebrow">
            KUPOVINA JE USPEŠNA
          </span>

          <h2>Vaša pretplatna karta je spremna!</h2>

          <p>
            Uspešno ste kupili pretplatnu kartu.
            Možete je pronaći na stranici Moje karte.
          </p>

          <div className="confirm-details">

            <div>
              <small>Putnik</small>
              <b>
                {confirmation.imePutnika}{' '}
                {confirmation.prezimePutnika}
              </b>
            </div>

            <div>
              <small>Email</small>
              <b>{confirmation.userEmail}</b>
            </div>

            <div>
              <small>Linija</small>
              <b>{confirmation.linijaNaziv}</b>
            </div>

            <div>
              <small>Kategorija putnika</small>
              <b>{confirmation.kategorijaPutnikaNaziv}</b>
            </div>

            <div>
              <small>Tip pretplate</small>
              <b>{confirmation.tipPretplateNaziv}</b>
            </div>

            <div>
              <small>Trajanje pretplate</small>
              <b>{confirmation.trajanjeDana} dana</b>
            </div>

            <div>
              <small>Važi od</small>
              <b>{formatDate(confirmation.datumPocetka)}</b>
            </div>

            <div>
              <small>Datum isteka</small>
              <b>{formatDate(confirmation.datumIsteka)}</b>
            </div>

            <div>
              <small>Ukupna cena</small>
              <b>
                {formatMoney(confirmation.ukupnaCena, confirmation.valutaOznaka)}
              </b>
            </div>

            <div>
              <small>Status</small>
              <b>{confirmation.status}</b>
            </div>

          </div>

          <button type="button" className="outline-btn" onClick={clearAndRestart}>
            Nova kupovina
          </button>

        </section>)}
    </>);
}
