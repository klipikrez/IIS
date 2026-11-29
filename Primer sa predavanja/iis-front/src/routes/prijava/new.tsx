import { useState } from 'react';
import { createFileRoute, Link } from '@tanstack/react-router';
import { danService, drzavaService, prijavaService, valutaService } from '../../api';
import type { CreatePrijavaDTO } from '../../model/PrijavaDto';

export const Route = createFileRoute('/prijava/new')({
  loader: async () => {
    const [dani, drzave, valute] = await Promise.all([
      danService.getAll(),
      drzavaService.getAll(),
      valutaService.getAll(),
    ]);

    // Obrada rezultata u loader-u: sortiramo po ID-ju da redosled u padajućim listama bude uvek isti
    const drzaveSorted = [...drzave].sort((a, b) => a.id - b.id);
    const valuteSorted = [...valute].sort((a, b) => a.id - b.id);

    return { dani, drzave: drzaveSorted, valute: valuteSorted };
  },
  component: PrijavaNew,
});

const inputClass =
  'w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-indigo-500';

function PrijavaNew() {
  const { dani, drzave, valute } = Route.useLoaderData();

  const emptyForm: CreatePrijavaDTO = {
    ime: '',
    prezime: '',
    email: '',
    adresa: '',
    brojTelefona: '',
    valutaID: valute[0]?.id ?? 0,
    drzavaID: drzave[0]?.id ?? 0,
    promoKod: '',
    danIDs: [],
  };

  const [formData, setFormData] = useState<CreatePrijavaDTO>(emptyForm);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [modalData, setModalData] = useState<{ email: string; sifra: string } | null>(null);

  const toggleDan = (id: number) => {
    setFormData((prev) => ({
      ...prev,
      danIDs: prev.danIDs.includes(id) ? prev.danIDs.filter((x) => x !== id) : [...prev.danIDs, id],
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    // Validacija na klijentu (backend svakako radi i svoju validaciju)
    if (!formData.ime.trim() || !formData.prezime.trim() || !formData.email.trim()) {
      setError('Ime, prezime i email su obavezna polja.');
      return;
    }
    if (formData.danIDs.length === 0) {
      setError('Izaberite bar jedan dan.');
      return;
    }

    try {
      setSubmitting(true);
      const result = await prijavaService.create({
        ...formData,
        adresa: formData.adresa?.trim() || undefined,
        brojTelefona: formData.brojTelefona?.trim() || undefined,
        promoKod: formData.promoKod?.trim() || undefined,
      });
      // 202 Accepted -> zahtev je stavljen u red (Redis), prijava još NIJE upisana u bazu
      setModalData({ email: result.email, sifra: result.sifra });
      setFormData(emptyForm);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri slanju zahteva za prijavu');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-3xl mx-auto">
        <div className="flex items-center justify-between mb-6">
          <h1 className="text-3xl font-bold text-gray-900">Kreiraj prijavu</h1>
          <Link to="/" className="text-indigo-600 hover:text-indigo-800 font-medium">← Nazad na početnu</Link>
        </div>

        {error && (
          <div className="mb-4 p-4 bg-red-100 border border-red-300 text-red-700 rounded">{error}</div>
        )}

        {modalData && (
          <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 px-4">
            <div className="bg-white rounded-lg shadow-xl max-w-md w-full p-6">
              <h2 className="text-xl font-bold text-gray-900 mb-3">Zahtev primljen</h2>
              <p className="text-gray-700 mb-2">Email: <span className="font-semibold">{modalData.email}</span></p>
              <p className="text-gray-700 mb-4">Šifra: <span className="font-semibold">{modalData.sifra}</span></p>
              <p className="text-gray-800 font-medium mb-6">
                Zahtev je primljen i biće obrađen. Sačuvajte šifru — biće vam potrebna za pregled statusa prijave.
              </p>
              <div className="flex justify-end gap-3">
                {/* Linkovanje sa query (search) parametrima: /prijava/view?email=..&sifra=.. */}
                <Link
                  to="/prijava/view"
                  search={{ email: modalData.email, sifra: modalData.sifra }}
                  className="px-4 py-2 bg-indigo-50 text-indigo-800 rounded-md hover:bg-indigo-100 transition-colors"
                >
                  Proveri status
                </Link>
                <button
                  type="button"
                  onClick={() => setModalData(null)}
                  className="px-4 py-2 bg-indigo-600 text-white rounded-md hover:bg-indigo-700 transition-colors"
                >
                  Zatvori
                </button>
              </div>
            </div>
          </div>
        )}

        <form onSubmit={handleSubmit} className="bg-white shadow-md rounded-lg p-6 space-y-5">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label htmlFor="ime" className="block text-sm font-medium text-gray-700 mb-1">Ime *</label>
              <input
                id="ime"
                type="text"
                value={formData.ime}
                onChange={(e) => setFormData({ ...formData, ime: e.target.value })}
                className={inputClass}
                required
              />
            </div>
            <div>
              <label htmlFor="prezime" className="block text-sm font-medium text-gray-700 mb-1">Prezime *</label>
              <input
                id="prezime"
                type="text"
                value={formData.prezime}
                onChange={(e) => setFormData({ ...formData, prezime: e.target.value })}
                className={inputClass}
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label htmlFor="email" className="block text-sm font-medium text-gray-700 mb-1">Email *</label>
              <input
                id="email"
                type="email"
                value={formData.email}
                onChange={(e) => setFormData({ ...formData, email: e.target.value })}
                className={inputClass}
                required
              />
            </div>
            <div>
              <label htmlFor="brojTelefona" className="block text-sm font-medium text-gray-700 mb-1">Broj telefona (opciono)</label>
              <input
                id="brojTelefona"
                type="tel"
                value={formData.brojTelefona}
                onChange={(e) => setFormData({ ...formData, brojTelefona: e.target.value })}
                className={inputClass}
              />
            </div>
          </div>

          <div>
            <label htmlFor="adresa" className="block text-sm font-medium text-gray-700 mb-1">Adresa (opciono)</label>
            <input
              id="adresa"
              type="text"
              value={formData.adresa}
              onChange={(e) => setFormData({ ...formData, adresa: e.target.value })}
              className={inputClass}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label htmlFor="drzava" className="block text-sm font-medium text-gray-700 mb-1">Država *</label>
              <select
                id="drzava"
                value={formData.drzavaID}
                onChange={(e) => setFormData({ ...formData, drzavaID: Number(e.target.value) })}
                className={inputClass}
                required
              >
                {drzave.map((d) => (
                  <option key={d.id} value={d.id}>{d.naziv ?? 'N/A'}</option>
                ))}
              </select>
            </div>
            <div>
              <label htmlFor="valuta" className="block text-sm font-medium text-gray-700 mb-1">Valuta *</label>
              <select
                id="valuta"
                value={formData.valutaID}
                onChange={(e) => setFormData({ ...formData, valutaID: Number(e.target.value) })}
                className={inputClass}
                required
              >
                {valute.map((v) => (
                  <option key={v.id} value={v.id}>{v.naziv ?? v.kod ?? 'N/A'}</option>
                ))}
              </select>
            </div>
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">Dani *</label>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              {dani.map((dan) => (
                <label key={dan.id} className="flex items-center gap-2 border border-gray-200 rounded-lg p-3 bg-gray-50">
                  <input
                    type="checkbox"
                    checked={formData.danIDs.includes(dan.id)}
                    onChange={() => toggleDan(dan.id)}
                    className="h-4 w-4"
                  />
                  <div>
                    <div className="font-medium text-gray-900">{dan.naziv}</div>
                    <div className="text-sm text-gray-600">{new Date(dan.datum).toLocaleDateString('sr-RS')}</div>
                    <div className="text-sm text-gray-700">Cena: {dan.cena.toLocaleString('sr-RS')} RSD</div>
                  </div>
                </label>
              ))}
              {dani.length === 0 && <p className="text-sm text-gray-500">Nema dostupnih dana.</p>}
            </div>
          </div>

          <div>
            <label htmlFor="promoKod" className="block text-sm font-medium text-gray-700 mb-1">Promo kod (opciono)</label>
            <input
              id="promoKod"
              type="text"
              value={formData.promoKod}
              onChange={(e) => setFormData({ ...formData, promoKod: e.target.value })}
              className={inputClass}
              placeholder="Unesite promo kod ako imate"
            />
          </div>

          <div className="flex items-center justify-between pt-4">
            <Link to="/" className="text-gray-600 hover:text-gray-800">Otkaži</Link>
            <button
              type="submit"
              disabled={submitting}
              className="px-6 py-3 rounded-md shadow-sm text-white bg-indigo-600 hover:bg-indigo-700 disabled:opacity-50"
            >
              {submitting ? 'Slanje...' : 'Pošalji prijavu'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
