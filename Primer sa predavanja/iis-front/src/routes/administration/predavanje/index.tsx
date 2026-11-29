import { createFileRoute, Link, useNavigate, useRouter } from '@tanstack/react-router';
import { useState } from 'react';
import { predavanjeService } from '../../../api';

export const Route = createFileRoute('/administration/predavanje/')({
  loader: async () => {
    const predavanja = await predavanjeService.getAll();
    return { predavanja };
  },
  shouldReload: () => true,
  component: PredavanjeList,
});

function PredavanjeList() {
  const { predavanja } = Route.useLoaderData();
  const navigate = useNavigate();
  const router = useRouter();
  const [error, setError] = useState<string | null>(null);

  const handleDelete = async (id: number) => {
    if (!confirm('Da li ste sigurni da želite da obrišete ovo predavanje?')) {
      return;
    }

    try {
      await predavanjeService.delete(id);
      setError(null);
      await router.invalidate();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri brisanju predavanja');
    }
  };

  const formatDateTime = (dateString: string) => new Date(dateString).toLocaleString('sr-RS');

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold">Predavanja</h1>
        <Link
          to="/administration/predavanje/new"
          className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700"
        >
          Dodaj novo predavanje
        </Link>
      </div>

      {error && (
        <div className="mb-4 p-4 bg-red-100 border border-red-400 text-red-700 rounded">{error}</div>
      )}

      {predavanja.length === 0 ? (
        <p className="text-gray-600">Nema predavanja u bazi.</p>
      ) : (
        <div className="bg-white shadow-md rounded overflow-hidden">
          <table className="min-w-full">
            <thead className="bg-gray-100">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">ID</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Tema</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Tip</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Početak</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Trajanje (min)</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Akcije</th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {predavanja.map((p) => (
                <tr
                  key={p.id}
                  onClick={() => navigate({ to: '/administration/predavanje/$id', params: { id: p.id.toString() } })}
                  className="hover:bg-indigo-50 transition-colors cursor-pointer"
                >
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{p.id}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{p.tema}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{p.tipPredavanja}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{formatDateTime(p.vremePocetka)}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{p.trajanjeUMinutima}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm font-medium space-x-2" onClick={(e) => e.stopPropagation()}>
                    <Link
                      to="/administration/predavanje/$id/edit"
                      params={{ id: p.id.toString() }}
                      className="text-yellow-600 hover:text-yellow-900"
                    >
                      Izmeni
                    </Link>
                    <button onClick={() => handleDelete(p.id)} className="text-red-600 hover:text-red-900">
                      Obriši
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
