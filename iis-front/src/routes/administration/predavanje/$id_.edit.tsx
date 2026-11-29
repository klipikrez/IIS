import { createFileRoute, useNavigate, Link } from '@tanstack/react-router';
import { useState } from 'react';
import { predavanjeService, danService, predavacService } from '../../../api';
import { tipoviPredavanja } from '../../../model/PredavanjeDto';
import type { UpdatePredavanjeDTO, TipPredavanja } from '../../../model/PredavanjeDto';

export const Route = createFileRoute('/administration/predavanje/$id_/edit')({
  loader: async ({ params }) => {
    const id = Number(params.id);
    const [details, dani, predavaci] = await Promise.all([
      predavanjeService.getById(id),
      danService.getAll(),
      predavacService.getAll(),
    ]);
    if (!details) {
      throw new Error('Predavanje nije pronađeno');
    }
    return { id, details, dani, predavaci };
  },
  component: EditPredavanje,
});

const inputClass =
  'shadow appearance-none border rounded w-full py-2 px-3 text-gray-700 leading-tight focus:outline-none focus:shadow-outline';

function EditPredavanje() {
  const navigate = useNavigate();
  const { id, details, dani, predavaci } = Route.useLoaderData();

  const [formData, setFormData] = useState<UpdatePredavanjeDTO>({
    tema: details.tema,
    // backend vraća tip kao tekst ("Radionica"), a prima ga kao broj (2)
    tipPredavanja: tipoviPredavanja.find((t) => t.naziv === details.tipPredavanja)?.value ?? 0,
    vremePocetka: details.vremePocetka.slice(0, 16),
    trajanjeUMinutima: details.trajanjeUMinutima,
    danID: details.dan.id,
    predavacIDs: details.predavacs?.map((p) => p.id) ?? [],
  });
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const handlePredavacToggle = (pid: number) => {
    setFormData((prev) => ({
      ...prev,
      predavacIDs: prev.predavacIDs.includes(pid)
        ? prev.predavacIDs.filter((x) => x !== pid)
        : [...prev.predavacIDs, pid],
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (formData.predavacIDs.length === 0) {
      setError('Predavanje mora imati bar jednog predavača.');
      return;
    }

    setLoading(true);
    setError(null);
    try {
      await predavanjeService.update(id, formData);
      navigate({ to: '/administration/predavanje' });
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri izmeni predavanja');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="p-8 max-w-2xl mx-auto">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold">Izmena predavanja</h1>
        <Link to="/administration/predavanje" className="text-blue-600 hover:text-blue-800">
          ← Nazad na listu
        </Link>
      </div>

      {error && (
        <div className="mb-4 p-4 bg-red-100 border border-red-400 text-red-700 rounded">{error}</div>
      )}

      <form onSubmit={handleSubmit} className="bg-white shadow-md rounded px-8 pt-6 pb-8 space-y-4">
        <div>
          <label className="block text-gray-700 text-sm font-bold mb-2">Tema *</label>
          <input
            type="text"
            value={formData.tema}
            onChange={(e) => setFormData({ ...formData, tema: e.target.value })}
            className={inputClass}
            required
          />
        </div>

        <div>
          <label className="block text-gray-700 text-sm font-bold mb-2">Tip predavanja *</label>
          <select
            value={formData.tipPredavanja}
            onChange={(e) => setFormData({ ...formData, tipPredavanja: Number(e.target.value) as TipPredavanja })}
            className={inputClass}
          >
            {tipoviPredavanja.map((t) => (
              <option key={t.value} value={t.value}>{t.naziv}</option>
            ))}
          </select>
        </div>

        <div>
          <label className="block text-gray-700 text-sm font-bold mb-2">Početak *</label>
          <input
            type="datetime-local"
            value={formData.vremePocetka}
            onChange={(e) => setFormData({ ...formData, vremePocetka: e.target.value })}
            className={inputClass}
            required
          />
        </div>

        <div>
          <label className="block text-gray-700 text-sm font-bold mb-2">Trajanje (min) *</label>
          <input
            type="number"
            value={formData.trajanjeUMinutima}
            onChange={(e) => setFormData({ ...formData, trajanjeUMinutima: Number(e.target.value) })}
            className={inputClass}
            min="1"
            required
          />
        </div>

        <div>
          <label className="block text-gray-700 text-sm font-bold mb-2">Dan *</label>
          <select
            value={formData.danID}
            onChange={(e) => setFormData({ ...formData, danID: Number(e.target.value) })}
            className={inputClass}
            required
          >
            {dani.map((dan) => (
              <option key={dan.id} value={dan.id}>
                {new Date(dan.datum).toLocaleDateString('sr-RS')} - {dan.naziv}
              </option>
            ))}
          </select>
        </div>

        <div>
          <span className="block text-gray-700 text-sm font-bold mb-2">Predavači *</span>
          <div className="border rounded p-4 bg-gray-50 space-y-2">
            {predavaci.map((p) => (
              <label key={p.id} className="flex items-center gap-2">
                <input
                  type="checkbox"
                  checked={formData.predavacIDs.includes(p.id)}
                  onChange={() => handlePredavacToggle(p.id)}
                  className="rounded"
                />
                <span className="text-gray-700">{p.ime} {p.prezime}</span>
              </label>
            ))}
          </div>
        </div>

        <div className="flex items-center justify-between pt-2">
          <button
            type="submit"
            disabled={loading}
            className="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded disabled:opacity-50"
          >
            {loading ? 'Čuvanje...' : 'Sačuvaj izmene'}
          </button>
          <button
            type="button"
            onClick={() => navigate({ to: '/administration/predavanje' })}
            className="bg-gray-500 hover:bg-gray-700 text-white font-bold py-2 px-4 rounded"
          >
            Odustani
          </button>
        </div>
      </form>
    </div>
  );
}
