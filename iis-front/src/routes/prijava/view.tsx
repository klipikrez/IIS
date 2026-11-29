import { useState } from 'react';
import { createFileRoute, Link } from '@tanstack/react-router';
import { prijavaService } from '../../api';
import type { GetPrijavaDTO } from '../../model/PrijavaDto';

export const Route = createFileRoute('/prijava/view')({
  // Query (search) parametri iz URL-a: /prijava/view?email=..&sifra=.. (oba su opciona)
  validateSearch: (search: Record<string, unknown>): { email?: string; sifra?: string } => ({
    email: typeof search.email === 'string' ? search.email : undefined,
    sifra: typeof search.sifra === 'string' ? search.sifra : undefined,
  }),
  component: PrijavaView,
});

const inputClass =
  'w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500';

function PrijavaView() {
  const search = Route.useSearch();
  const [email, setEmail] = useState(search.email ?? '');
  const [sifra, setSifra] = useState(search.sifra ?? '');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [info, setInfo] = useState<string | null>(null);
  const [data, setData] = useState<GetPrijavaDTO | null>(null);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setInfo(null);
    setData(null);

    if (!email.trim() || !sifra.trim()) {
      setError('Email i šifra su obavezni.');
      return;
    }

    try {
      setLoading(true);

      // 1) Da li je prijava upisana u bazu?
      const prijava = await prijavaService.get(email.trim(), sifra.trim());
      if (prijava) {
        setData(prijava);
        return;
      }

      // 2) Ako nije - da li je obrada zahteva iz reda (PrijavaQueueConsumer) završila greškom?
      const creationError = await prijavaService.getError(email.trim(), sifra.trim());
      if (creationError?.errorMessage) {
        setError(`Greška pri kreiranju prijave: ${creationError.errorMessage}`);
        return;
      }

      // 3) Ni jedno ni drugo - zahtev je još u obradi ili ne postoji
      setInfo('Prijava nije pronađena. Ako ste upravo poslali zahtev, sačekajte par sekundi i pokušajte ponovo.');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri preuzimanju prijave');
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = async () => {
    if (!data || !confirm('Da li ste sigurni da želite da poništite prijavu?')) {
      return;
    }

    try {
      await prijavaService.cancel({ email: data.email, sifra: data.sifra });
      setData(null);
      setError(null);
      setInfo('Prijava je poništena.');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri poništavanju prijave');
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-4xl mx-auto">
        <div className="flex items-center justify-between mb-6">
          <h1 className="text-3xl font-bold text-gray-900">Pronađi svoju prijavu</h1>
          <div className="flex gap-3 text-sm">
            <Link to="/" className="text-indigo-600 hover:text-indigo-800">← Početna</Link>
            <Link to="/prijava/new" className="text-indigo-600 hover:text-indigo-800">Nova prijava</Link>
          </div>
        </div>

        {error && (
          <div className="mb-4 p-4 bg-red-100 border border-red-300 text-red-700 rounded">{error}</div>
        )}
        {info && (
          <div className="mb-4 p-4 bg-amber-50 border border-amber-300 text-amber-800 rounded">{info}</div>
        )}

        <form onSubmit={handleSubmit} className="bg-white shadow-md rounded-lg p-6 space-y-4 mb-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label htmlFor="email" className="block text-sm font-medium text-gray-700 mb-1">Email *</label>
              <input id="email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} className={inputClass} required />
            </div>
            <div>
              <label htmlFor="sifra" className="block text-sm font-medium text-gray-700 mb-1">Šifra *</label>
              <input id="sifra" type="text" value={sifra} onChange={(e) => setSifra(e.target.value)} className={inputClass} required />
            </div>
          </div>
          <div className="flex justify-end">
            <button
              type="submit"
              disabled={loading}
              className="px-6 py-3 rounded-md shadow-sm text-white bg-indigo-600 hover:bg-indigo-700 disabled:opacity-50"
            >
              {loading ? 'Preuzimanje...' : 'Prikaži prijavu'}
            </button>
          </div>
        </form>

        {data && (
          <div className="bg-white shadow-md rounded-lg p-6 space-y-4">
            <div className="flex items-center justify-between mb-4">
              <h2 className="text-2xl font-bold text-gray-900">Detalji prijave</h2>
              <button
                type="button"
                onClick={handleCancel}
                className="px-4 py-2 bg-red-600 text-white rounded-md hover:bg-red-700"
              >
                Poništi prijavu
              </button>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <p className="text-gray-800"><span className="font-semibold">Ime:</span> {data.ime} {data.prezime}</p>
              <p className="text-gray-800"><span className="font-semibold">Email:</span> {data.email}</p>
              {data.adresa && <p className="text-gray-800"><span className="font-semibold">Adresa:</span> {data.adresa}</p>}
              {data.brojTelefona && <p className="text-gray-800"><span className="font-semibold">Broj telefona:</span> {data.brojTelefona}</p>}
              <p className="text-gray-800"><span className="font-semibold">Valuta:</span> {data.valuta}</p>
              <p className="text-gray-800"><span className="font-semibold">Država:</span> {data.drzava}</p>
              {data.iskoriscenPromoKod && <p className="text-gray-800"><span className="font-semibold">Iskorišćen promo kod:</span> {data.iskoriscenPromoKod}</p>}
            </div>

            {data.kreiranPromoKod && (
              <div className="border-2 border-amber-300 bg-amber-50 rounded-lg p-4">
                <p className="text-gray-800">
                  <span className="font-semibold text-amber-800">Kreiran promo kod:</span>{' '}
                  <span className="font-mono font-bold text-lg text-amber-700">{data.kreiranPromoKod}</span>
                </p>
              </div>
            )}

            <div className="bg-indigo-600 text-white rounded-lg p-6 mt-6">
              <p className="text-sm font-medium text-indigo-100 mb-1">Ukupna cena</p>
              <p className="text-4xl font-bold">{data.ukupnaCena.toLocaleString('sr-RS')} <span className="text-2xl">{data.valuta}</span></p>
            </div>

            {data.dans && data.dans.length > 0 && (
              <div className="mt-6">
                <h3 className="text-lg font-semibold text-gray-900 mb-3">Dani</h3>
                <div className="space-y-2">
                  {data.dans.map((dan) => (
                    <div key={dan.id} className="border border-gray-200 rounded-md p-3 bg-gray-50">
                      <div className="font-medium text-gray-900">{dan.naziv}</div>
                      <div className="text-sm text-gray-700">{new Date(dan.datum).toLocaleDateString('sr-RS')}</div>
                      {dan.opis && <div className="text-sm text-gray-600">{dan.opis}</div>}
                    </div>
                  ))}
                </div>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
