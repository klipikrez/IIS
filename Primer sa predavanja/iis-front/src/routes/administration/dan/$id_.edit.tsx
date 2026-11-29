import { createFileRoute, useNavigate } from '@tanstack/react-router';
import { useState } from 'react';
import { danService } from '../../../api';
import type { UpdateDanDto } from '../../../model/DanDto';

// Fajl $id_.edit.tsx -> URL /administration/dan/$id/edit
//  - tačka u imenu fajla je isto što i "/" u putanji (ravna struktura umesto podfoldera)
//  - "_" posle $id znači da ova ruta NIJE dete rute $id.tsx (ne renderuje se u njenom <Outlet />),
//    već je samostalna stranica koja samo deli početak URL-a
export const Route = createFileRoute('/administration/dan/$id_/edit')({
  loader: async ({ params }) => {
    const dan = await danService.getById(Number(params.id));
    if (!dan) {
      // greška iz loader-a se prikazuje u defaultErrorComponent (router.tsx)
      throw new Error('Dan nije pronađen');
    }
    return { dan };
  },
  component: DanEdit,
});

const inputClass =
  'shadow appearance-none border rounded w-full py-2 px-3 text-gray-700 leading-tight focus:outline-none focus:shadow-outline';

function DanEdit() {
  const { id } = Route.useParams();
  const { dan } = Route.useLoaderData();
  const navigate = useNavigate();

  const [formData, setFormData] = useState<UpdateDanDto>({
    // backend vraća "2026-12-01T09:00:00", a <input type="datetime-local"> očekuje "2026-12-01T09:00"
    datum: dan.datum.slice(0, 16),
    naziv: dan.naziv,
    opis: dan.opis,
    cena: dan.cena,
    kapacitet: dan.kapacitet,
  });
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!formData.naziv.trim() || !formData.datum) {
      setError('Naziv i datum su obavezna polja');
      return;
    }

    try {
      setSubmitting(true);
      setError(null);
      await danService.update(Number(id), formData);
      navigate({ to: '/administration/dan/$id', params: { id } });
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri izmeni dana');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="p-8 max-w-2xl mx-auto">
      <h1 className="text-3xl font-bold mb-6">Izmeni dan</h1>

      {error && (
        <div className="mb-4 p-4 bg-red-100 border border-red-400 text-red-700 rounded">{error}</div>
      )}

      <form onSubmit={handleSubmit} className="bg-white shadow-md rounded px-8 pt-6 pb-8">
        <div className="mb-4">
          <label htmlFor="datum" className="block text-gray-700 text-sm font-bold mb-2">Datum *</label>
          <input
            type="datetime-local"
            id="datum"
            value={formData.datum}
            onChange={(e) => setFormData({ ...formData, datum: e.target.value })}
            className={inputClass}
            required
          />
        </div>

        <div className="mb-4">
          <label htmlFor="naziv" className="block text-gray-700 text-sm font-bold mb-2">Naziv *</label>
          <input
            type="text"
            id="naziv"
            value={formData.naziv}
            onChange={(e) => setFormData({ ...formData, naziv: e.target.value })}
            className={inputClass}
            required
          />
        </div>

        <div className="mb-4">
          <label htmlFor="opis" className="block text-gray-700 text-sm font-bold mb-2">Opis *</label>
          <textarea
            id="opis"
            value={formData.opis}
            onChange={(e) => setFormData({ ...formData, opis: e.target.value })}
            className={inputClass}
            rows={4}
          />
        </div>

        <div className="mb-4">
          <label htmlFor="cena" className="block text-gray-700 text-sm font-bold mb-2">Cena (RSD) *</label>
          <input
            type="number"
            id="cena"
            value={formData.cena}
            onChange={(e) => setFormData({ ...formData, cena: Number(e.target.value) })}
            className={inputClass}
            min="0"
            step="0.01"
            required
          />
        </div>

        <div className="mb-6">
          <label htmlFor="kapacitet" className="block text-gray-700 text-sm font-bold mb-2">Kapacitet *</label>
          <input
            type="number"
            id="kapacitet"
            value={formData.kapacitet}
            onChange={(e) => setFormData({ ...formData, kapacitet: Number(e.target.value) })}
            className={inputClass}
            min="0"
            required
          />
        </div>

        <div className="flex items-center justify-between">
          <button
            type="submit"
            disabled={submitting}
            className="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded disabled:opacity-50"
          >
            {submitting ? 'Čuvanje...' : 'Sačuvaj izmene'}
          </button>
          <button
            type="button"
            onClick={() => navigate({ to: '/administration/dan/$id', params: { id } })}
            className="bg-gray-500 hover:bg-gray-700 text-white font-bold py-2 px-4 rounded"
          >
            Odustani
          </button>
        </div>
      </form>
    </div>
  );
}
