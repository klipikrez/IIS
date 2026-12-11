import { useEffect, useState } from 'react';
import type { ReactNode } from 'react';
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
import type { RezervacijePoDanimaDto } from '../model/RezervacijePoDanimaDto';

interface DnevniPodatak {
  datum: string;
  broj: number;
}

interface DnevniIzvestajProps {
  naslov: string;
  nazivKolicine: string;
  podaci: DnevniPodatak[];
}

function formatDatum(datum: string): string {
  return new Date(datum).toLocaleDateString('sr-RS');
}

function DnevniIzvestaj({
  naslov,
  nazivKolicine,
  podaci,
}: DnevniIzvestajProps) {
  const ukupno = podaci.reduce((zbir, stavka) => zbir + stavka.broj, 0);
  const prosek = podaci.length > 0 ? ukupno / podaci.length : 0;
  const podaciZaGrafikon = podaci.map((stavka) => ({
    datum: formatDatum(stavka.datum),
    broj: stavka.broj,
  }));

  const statistike: { ikonica: ReactNode; naziv: string; vrednost: string }[] = [
    {
      ikonica: <Ticket size={28} />,
      naziv: `Ukupno ${nazivKolicine}`,
      vrednost: String(ukupno),
    },
    {
      ikonica: <CalendarDays size={28} />,
      naziv: 'Broj dana sa podacima',
      vrednost: String(podaci.length),
    },
    {
      ikonica: <ChartNoAxesCombined size={28} />,
      naziv: 'Prosek po danu sa podacima',
      vrednost: prosek.toFixed(2),
    },
  ];

  return (
    <section className="daily-report">
      <h2 className="daily-report-title">{naslov}</h2>

      <section className="report-statistics">
        {statistike.map((statistika) => (
          <div className="stat-card" key={statistika.naziv}>
            {statistika.ikonica}
            <div>
              <p>{statistika.naziv}</p>
              <h2>{statistika.vrednost}</h2>
            </div>
          </div>
        ))}
      </section>

      <section className="report-chart">
        <h2>Grafički prikaz</h2>

        {podaci.length === 0 ? (
          <p>Nema podataka za izabrani period.</p>
        ) : (
          <ResponsiveContainer width="100%" height={350}>
            <LineChart
              data={podaciZaGrafikon}
              margin={{ top: 20, right: 30, left: 0, bottom: 10 }}
            >
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="datum" />
              <YAxis allowDecimals={false} domain={[0, 'auto']} />
              <Tooltip />
              <Line
                type="linear"
                dataKey="broj"
                name={nazivKolicine}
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
        <h2>Tabelarni prikaz</h2>

        <table>
          <thead>
            <tr>
              <th>Redni broj</th>
              <th>Datum</th>
              <th>{nazivKolicine}</th>
            </tr>
          </thead>
          <tbody>
            {podaci.length === 0 ? (
              <tr>
                <td colSpan={3}>Nema podataka za izabrani period.</td>
              </tr>
            ) : (
              podaci.map((stavka, index) => (
                <tr key={stavka.datum}>
                  <td>{index + 1}</td>
                  <td>{formatDatum(stavka.datum)}</td>
                  <td>{stavka.broj}</td>
                </tr>
              ))
            )}
          </tbody>
          <tfoot>
            <tr>
              <td colSpan={2}>Ukupno</td>
              <td>{ukupno}</td>
            </tr>
          </tfoot>
        </table>
      </section>
    </section>
  );
}

export default function IzvestajPage() {
  const [prodajaKarata, setProdajaKarata] = useState<
    ProdajaPretplatnihKarataPoDanimaDto[]
  >([]);
  const [rezervacije, setRezervacije] = useState<RezervacijePoDanimaDto[]>([]);
  const [datumOd, setDatumOd] = useState('');
  const [datumDo, setDatumDo] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [poslednjeOsvezavanje, setPoslednjeOsvezavanje] =
    useState<Date | null>(null);
  const [rucnoOsvezavanje, setRucnoOsvezavanje] = useState(0);
  const filterError =
    datumOd && datumDo && datumOd > datumDo
      ? 'Početni datum ne može biti posle krajnjeg.'
      : '';

  useEffect(() => {
    let aktivan = true;
    let timer: ReturnType<typeof setTimeout>;

    async function ucitajPodatke() {
      try {
        const [prodaja, kreiraneRezervacije] = await Promise.all([
          izvestajService.getPretplatneKartePoDanima(datumOd, datumDo),
          izvestajService.getRezervacijePoDanima(datumOd, datumDo),
        ]);

        if (!aktivan) return;

        setProdajaKarata(prodaja);
        setRezervacije(kreiraneRezervacije);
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
      return;
    }

    void ucitajPodatke();

    return () => {
      aktivan = false;
      clearTimeout(timer);
    };
  }, [datumOd, datumDo, rucnoOsvezavanje]);

  function promeniDatumOd(vrednost: string) {
    if (vrednost !== datumOd) {
      setDatumOd(vrednost);
      setLoading(true);
      setError('');
    }
  }

  function promeniDatumDo(vrednost: string) {
    if (vrednost !== datumDo) {
      setDatumDo(vrednost);
      setLoading(true);
      setError('');
    }
  }

  function ponistiFiltere() {
    if (datumOd || datumDo) {
      setLoading(true);
      setError('');
    }
    setDatumOd('');
    setDatumDo('');
  }

  return (
    <main className="report-page">
      <header className="report-header">
        <div>
          <h1>Izveštaji</h1>
          <p>
            Pregled prodaje pretplatnih karata i kreiranih rezervacija.
          </p>
        </div>

        <button
          className="refresh-button"
          disabled={loading && !filterError}
          onClick={() => {
            setLoading(true);
            setError('');
            setRucnoOsvezavanje((prethodno) => prethodno + 1);
          }}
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
            onChange={(e) => promeniDatumOd(e.target.value)}
          />
        </div>

        <div className="filter-field">
          <label htmlFor="datumDo">Datum do</label>
          <input
            id="datumDo"
            type="date"
            value={datumDo}
            onChange={(e) => promeniDatumDo(e.target.value)}
          />
        </div>

        <button className="reset-button" onClick={ponistiFiltere}>
          Poništi filtere
        </button>
      </section>

      {(filterError || error) && (
        <div className="error-message" role="alert">
          {filterError || error}
        </div>
      )}

      {loading && !filterError ? (
        <div className="loading-message">Učitavanje podataka...</div>
      ) : !filterError && !error ? (
        <>
          <DnevniIzvestaj
            naslov="Broj prodatih pretplatnih karata po danima"
            nazivKolicine="Prodate pretplatne karte"
            podaci={prodajaKarata.map((stavka) => ({
              datum: stavka.datum,
              broj: stavka.brojProdatihKarata,
            }))}
          />
          <DnevniIzvestaj
            naslov="Broj rezervacija po danima"
            nazivKolicine="Broj rezervacija"
            podaci={rezervacije.map((stavka) => ({
              datum: stavka.datum,
              broj: stavka.brojRezervacija,
            }))}
          />
        </>
      ) : null}

      <footer className="report-footer">
        <RefreshCw size={16} />
        <span>Automatsko osvežavanje na svakih 5 sekundi.</span>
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
