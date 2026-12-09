import { useEffect, useState } from 'react';
import {
  LineChart,
  Line,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
} from 'recharts';

import {
  Ticket,
  CalendarDays,
  RefreshCw,
  ChartNoAxesCombined,
} from 'lucide-react';

import { izvestajService } from '../api/izvestajService';
import type { ProdajaPretplatnihKarataPoDanimaDto } from '../model/ProdajaPretplatnihKarataPoDanimaDto';

function formatDatum(datum: string): string {
  return new Date(datum).toLocaleDateString('sr-RS');
}

export default function IzvestajPage() {
  const [podaci, setPodaci] = useState<
    ProdajaPretplatnihKarataPoDanimaDto[]
  >([]);

  const [datumOd, setDatumOd] = useState('');
  const [datumDo, setDatumDo] = useState('');

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const [poslednjeOsvezavanje, setPoslednjeOsvezavanje] =
    useState<Date | null>(null);

  const [rucnoOsvezavanje, setRucnoOsvezavanje] = useState(0);

  useEffect(() => {
    let aktivan = true;
    let timer: ReturnType<typeof setTimeout>;

    async function ucitajPodatke() {
      try {
        const rezultat =
          await izvestajService.getPretplatneKartePoDanima(
            datumOd,
            datumDo
          );

        if (!aktivan) return;

        setPodaci(rezultat);
        setError('');
        setPoslednjeOsvezavanje(new Date());
      } catch (err) {
        if (!aktivan) return;

        setError(
          err instanceof Error
            ? err.message
            : 'Došlo je do greške pri učitavanju.'
        );
      } finally {
        if (aktivan) {
          setLoading(false);

          timer = setTimeout(ucitajPodatke, 5000);
        }
      }
    }

    if (datumOd && datumDo && datumOd > datumDo) {
      setError('Početni datum ne može biti posle krajnjeg.');
      setLoading(false);
      return;
    }

    setLoading(true);
    setError('');

    void ucitajPodatke();

    return () => {
      aktivan = false;
      clearTimeout(timer);
    };
  }, [datumOd, datumDo, rucnoOsvezavanje]);

  const ukupnoProdatih = podaci.reduce(
    (ukupno, stavka) => ukupno + stavka.brojProdatihKarata,
    0
  );

  const brojDana = podaci.length;

  const prosecnaProdaja =
    brojDana > 0 ? ukupnoProdatih / brojDana : 0;

  const podaciZaGrafikon = podaci.map((stavka) => ({
    datum: formatDatum(stavka.datum),
    brojProdatihKarata: stavka.brojProdatihKarata,
  }));

  function ponistiFiltere() {
    setDatumOd('');
    setDatumDo('');
  }

  return (
    <main className="report-page">

      <header className="report-header">
        <div>
          <h1>Broj prodatih pretplatnih karata po danima</h1>
          <p>
            Pregled i analiza prodaje pretplatnih karata
            u železničkom saobraćaju.
          </p>
        </div>

        <button
          className="refresh-button"
          disabled={loading}
          onClick={() =>
            setRucnoOsvezavanje((prethodno) => prethodno + 1)
          }
        >
          <RefreshCw size={18} />
          Osveži podatke
        </button>
      </header>

      <section className="report-filters">

        <div className="filter-field">
          <label htmlFor="datumOd">Datum od</label>

          <input
            id="datumOd"
            type="date"
            value={datumOd}
            onChange={(e) => setDatumOd(e.target.value)}
          />
        </div>

        <div className="filter-field">
          <label htmlFor="datumDo">Datum do</label>

          <input
            id="datumDo"
            type="date"
            value={datumDo}
            onChange={(e) => setDatumDo(e.target.value)}
          />
        </div>

        <button
          className="reset-button"
          onClick={ponistiFiltere}
        >
          Poništi filtere
        </button>

      </section>

      {error && (
        <div className="error-message" role="alert">
          {error}
        </div>
      )}

      {loading && (
        <div className="loading-message">
          Učitavanje podataka...
        </div>
      )}

      {!loading && !error && (
        <>
          <section className="report-statistics">

            <div className="stat-card">
              <Ticket size={28} />

              <div>
                <p>Ukupno prodatih karata</p>
                <h2>{ukupnoProdatih}</h2>
              </div>
            </div>

            <div className="stat-card">
              <CalendarDays size={28} />

              <div>
                <p>Broj dana sa prodajom</p>
                <h2>{brojDana}</h2>
              </div>
            </div>

            <div className="stat-card">
              <ChartNoAxesCombined size={28} />

              <div>
                <p>Prosek po danu sa prodajom</p>
                <h2>{prosecnaProdaja.toFixed(2)}</h2>
              </div>
            </div>

          </section>

          <section className="report-chart">
            <h2>Grafički prikaz prodaje</h2>

            {podaci.length === 0 ? (
              <p>Nema podataka za izabrani period.</p>
            ) : (
              <ResponsiveContainer width="100%" height={350}>
                <LineChart
                  data={podaciZaGrafikon}
                  margin={{
                    top: 20,
                    right: 30,
                    left: 0,
                    bottom: 10,
                  }}
                >
                  <CartesianGrid strokeDasharray="3 3" />

                  <XAxis dataKey="datum" />

                  <YAxis
                    allowDecimals={false}
                    domain={[0, 'auto']}
                  />

                  <Tooltip />

                  <Line
                    type="linear"
                    dataKey="brojProdatihKarata"
                    name="Prodate pretplatne karte"
                    stroke="#2563eb"
                    strokeWidth={3}
                    dot={{ r: 5 }}
                    activeDot={{ r: 8 }}
                    isAnimationActive={false}
                  />
                </LineChart>
              </ResponsiveContainer>
            )}
          </section>

          <section className="report-table">
            <h2>Tabelarni prikaz prodaje</h2>

            <table>
              <thead>
                <tr>
                  <th>Redni broj</th>
                  <th>Datum</th>
                  <th>Broj prodatih karata</th>
                </tr>
              </thead>

              <tbody>
                {podaci.length === 0 ? (
                  <tr>
                    <td colSpan={3}>
                      Nema podataka za izabrani period.
                    </td>
                  </tr>
                ) : (
                  podaci.map((stavka, index) => (
                    <tr key={stavka.datum}>
                      <td>{index + 1}</td>

                      <td>{formatDatum(stavka.datum)}</td>

                      <td>{stavka.brojProdatihKarata}</td>
                    </tr>
                  ))
                )}
              </tbody>

              <tfoot>
                <tr>
                  <td colSpan={2}>Ukupno</td>
                  <td>{ukupnoProdatih}</td>
                </tr>
              </tfoot>
            </table>
          </section>
        </>
      )}

      <footer className="report-footer">
        <RefreshCw size={16} />

        <span>
          Automatsko osvežavanje na svakih 5 sekundi.
        </span>

        {poslednjeOsvezavanje && (
          <span>
            Poslednje uspešno osvežavanje:{' '}
            {poslednjeOsvezavanje.toLocaleTimeString('sr-RS')}
          </span>
        )}
      </footer>

    </main>
  );
}