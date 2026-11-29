import { createFileRoute, useNavigate } from '@tanstack/react-router';
import { useState } from 'react';
import { predavacService } from '../../../api';
import type { UpdatePredavacDTO } from '../../../model/PredavacDto';

export const Route = createFileRoute('/administration/predavac/$id_/edit')({
  loader: async ({ params }) => {
    const predavac = await predavacService.getById(Number(params.id));
    if (!predavac) {
      throw new Error('Predavač nije pronađen');
    }
    return { predavac };
  },
  component: PredavacEdit,
});

const inputClass =
  'shadow appearance-none border rounded w-full py-2 px-3 text-gray-700 leading-tight focus:outline-none focus:shadow-outline';

function PredavacEdit() {
  const { id } = Route.useParams();
  const { predavac } = Route.useLoaderData();
  const navigate = useNavigate();

  const [formData, setFormData] = useState<UpdatePredavacDTO>({
    ime: predavac.ime,
    prezime: predavac.prezime,
  });
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!formData.ime.trim() || !formData.prezime.trim()) {
      setError('Ime i prezime su obavezna polja');
      return;
    }

    try {
      setSubmitting(true);
      setError(null);
      await predavacService.update(Number(id), formData);
      navigate({ to: '/administration/predavac/$id', params: { id } });
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri izmeni predavača');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="p-8 max-w-2xl mx-auto">
      <h1 className="text-3xl font-bold mb-6">Izmeni predavača</h1>

      {error && (
        <div className="mb-4 p-4 bg-red-100 border border-red-400 text-red-700 rounded">{error}</div>
      )}

      <form onSubmit={handleSubmit} className="bg-white shadow-md rounded px-8 pt-6 pb-8">
        <div className="mb-4">
          <label htmlFor="ime" className="block text-gray-700 text-sm font-bold mb-2">Ime *</label>
          <input
            type="text"
            id="ime"
            value={formData.ime}
            onChange={(e) => setFormData({ ...formData, ime: e.target.value })}
            className={inputClass}
            required
          />
        </div>

        <div className="mb-6">
          <label htmlFor="prezime" className="block text-gray-700 text-sm font-bold mb-2">Prezime *</label>
          <input
            type="text"
            id="prezime"
            value={formData.prezime}
            onChange={(e) => setFormData({ ...formData, prezime: e.target.value })}
            className={inputClass}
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
            onClick={() => navigate({ to: '/administration/predavac/$id', params: { id } })}
            className="bg-gray-500 hover:bg-gray-700 text-white font-bold py-2 px-4 rounded"
          >
            Odustani
          </button>
        </div>
      </form>
    </div>
  );
}
