import { createFileRoute, Link, useNavigate, useRouter } from '@tanstack/react-router';
import { useState } from 'react';
import { predavacService } from '../../../api';

export const Route = createFileRoute('/administration/predavac/')({
  loader: async () => {
    const predavaci = await predavacService.getAll();
    return { predavaci };
  },
  shouldReload: () => true,
  component: PredavacList,
});

function PredavacList() {
  const { predavaci } = Route.useLoaderData();
  const navigate = useNavigate();
  const router = useRouter();
  const [error, setError] = useState<string | null>(null);

  const handleDelete = async (id: number) => {
    if (!confirm('Da li ste sigurni da želite da obrišete ovog predavača?')) {
      return;
    }

    try {
      await predavacService.delete(id);
      setError(null);
      await router.invalidate();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri brisanju predavača');
    }
  };

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold">Predavači</h1>
        <Link
          to="/administration/predavac/new"
          className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700"
        >
          Dodaj novog predavača
        </Link>
      </div>

      {error && (
        <div className="mb-4 p-4 bg-red-100 border border-red-400 text-red-700 rounded">{error}</div>
      )}

      {predavaci.length === 0 ? (
        <p className="text-gray-600">Nema predavača u bazi.</p>
      ) : (
        <div className="bg-white shadow-md rounded overflow-hidden">
          <table className="min-w-full">
            <thead className="bg-gray-100">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">ID</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Ime</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Prezime</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Akcije</th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {predavaci.map((predavac) => (
                <tr
                  key={predavac.id}
                  onClick={() => navigate({ to: '/administration/predavac/$id', params: { id: predavac.id.toString() } })}
                  className="hover:bg-indigo-50 transition-colors cursor-pointer"
                >
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{predavac.id}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{predavac.ime}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{predavac.prezime}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm font-medium space-x-2" onClick={(e) => e.stopPropagation()}>
                    <Link
                      to="/administration/predavac/$id/edit"
                      params={{ id: predavac.id.toString() }}
                      className="text-yellow-600 hover:text-yellow-900"
                    >
                      Izmeni
                    </Link>
                    <button onClick={() => handleDelete(predavac.id)} className="text-red-600 hover:text-red-900">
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
