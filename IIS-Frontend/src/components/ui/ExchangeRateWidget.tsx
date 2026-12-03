import { useEffect, useState } from 'react';
import { ArrowDownUp, CircleDollarSign, LoaderCircle, X } from 'lucide-react';
import { exchangeRateService } from '../../api';
import type { ExchangeRateDto } from '../../api/exchangeRateService';

export function ExchangeRateWidget() {
  const [isOpen, setIsOpen] = useState(false);
  const [from, setFrom] = useState<'EUR' | 'RSD'>('EUR');
  const [amount, setAmount] = useState('1');
  const [exchangeRate, setExchangeRate] = useState<ExchangeRateDto | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const to = from === 'EUR' ? 'RSD' : 'EUR';

  useEffect(() => {
    if (!isOpen) return;

    let active = true;
    exchangeRateService.getRate(from, to)
      .then((result) => {
        if (active) setExchangeRate(result);
      })
      .catch((requestError: unknown) => {
        if (active) {
          setExchangeRate(null);
          setError(requestError instanceof Error
            ? requestError.message
            : 'Kurs trenutno nije dostupan.');
        }
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [from, isOpen, to]);

  function switchCurrencies() {
    setLoading(true);
    setError('');
    setFrom((current) => current === 'EUR' ? 'RSD' : 'EUR');
  }

  function toggleWidget() {
    if (!isOpen) {
      setLoading(true);
      setError('');
    }
    setIsOpen(!isOpen);
  }

  const numericAmount = Number(amount);
  const convertedAmount = exchangeRate && Number.isFinite(numericAmount)
    ? numericAmount * exchangeRate.rate
    : null;
  const formattedAmount = convertedAmount === null
    ? '—'
    : new Intl.NumberFormat('sr-RS', {
      style: 'currency',
      currency: to,
      maximumFractionDigits: 2,
    }).format(convertedAmount);

  return (
    <div className="exchange-widget">
      {isOpen && (
        <section className="exchange-panel" aria-label="Menjačnica">
          <div className="exchange-panel-header">
            <div className="exchange-heading">
              <span className="exchange-icon"><CircleDollarSign size={19} /></span>
              <div>
                <strong>Menjačnica</strong>
                <small>Aktuelni kurs</small>
              </div>
            </div>
            <button
              type="button"
              className="icon-btn"
              aria-label="Zatvori menjačnicu"
              onClick={() => setIsOpen(false)}
            >
              <X size={17} />
            </button>
          </div>

          <div className="exchange-currencies">
            <span>{from}</span>
            <button
              type="button"
              className="exchange-switch"
              aria-label={`Zameni smer konverzije na ${to} u ${from}`}
              onClick={switchCurrencies}
            >
              <ArrowDownUp size={16} />
            </button>
            <span>{to}</span>
          </div>

          <label className="exchange-amount">
            <span>Iznos ({from})</span>
            <input
              type="number"
              min="0"
              step="any"
              inputMode="decimal"
              value={amount}
              onChange={(event) => setAmount(event.target.value)}
              aria-label={`Iznos u ${from}`}
            />
          </label>

          <div className="exchange-result" aria-live="polite">
            <span>Dobijate</span>
            <strong>{formattedAmount}</strong>
          </div>

          {loading && (
            <div className="exchange-status">
              <LoaderCircle size={14} className="exchange-spinner" />
              Učitavanje kursa…
            </div>
          )}
          {error && <p className="exchange-error" role="alert">{error}</p>}
          {exchangeRate && !loading && !error && (
            <div className="exchange-rate">
              1 {exchangeRate.base} = {new Intl.NumberFormat('sr-RS', {
                maximumFractionDigits: 4,
              }).format(exchangeRate.rate)} {exchangeRate.quote}
            </div>
          )}
        </section>
      )}

      <button
        type="button"
        className="exchange-launcher"
        aria-expanded={isOpen}
        aria-label={isOpen ? 'Zatvori menjačnicu' : 'Otvori menjačnicu EUR i RSD'}
        onClick={toggleWidget}
      >
        {isOpen ? <X size={19} /> : <ArrowDownUp size={19} />}
        <span>Menjačnica</span>
      </button>
    </div>
  );
}
