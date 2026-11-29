import { createFileRoute, Link, useNavigate, useRouter } from '@tanstack/react-router';
import { useState } from 'react';
import { danService } from '../../../api';

// Fajl administration/dan/index.tsx -> ruta "/administration/dan/" (index = "prazan" kraj putanje)
export const Route = createFileRoute('/administration/dan/')({
  loader: async () => {
    const dani = await danService.getAll();
    return { dani };
  },
  // Lista se uvek ponovo učitava kada se vratimo na nju (npr. posle dodavanja ili izmene)
  shouldReload: () => true,
  component: DanList,
});

function DanList() {
  const { dani } = Route.useLoaderData();
  const navigate = useNavigate();
  const router = useRouter();
  const [error, setError] = useState<string | null>(null);

  const handleDelete = async (id: number) => {
    if (!confirm('Da li ste sigurni da želite da obrišete ovaj dan?')) {
      return;
    }

    try {
      await danService.delete(id);
      setError(null);
      // ponovo pokreće loader aktivne rute -> lista se osvežava
      await router.invalidate();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Greška pri brisanju dana');
    }
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('sr-RS', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold">Dani konferencije</h1>
        <Link
          to="/administration/dan/new"
          className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700"
        >
          Dodaj novi dan
        </Link>
      </div>

      {error && (
        <div className="mb-4 p-4 bg-red-100 border border-red-400 text-red-700 rounded">{error}</div>
      )}

      {dani.length === 0 ? (
        <p className="text-gray-600">Nema dana u bazi.</p>
      ) : (
        <div className="bg-white shadow-md rounded overflow-hidden">
          <table className="min-w-full">
            <thead className="bg-gray-100">
              <tr>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">ID</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Datum</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Naziv</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Cena</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Kapacitet</th>
                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Akcije</th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {dani.map((dan) => (
                // Programska navigacija: klik na red vodi na detalje
                <tr
                  key={dan.id}
                  onClick={() => navigate({ to: '/administration/dan/$id', params: { id: dan.id.toString() } })}
                  className="hover:bg-indigo-50 transition-colors cursor-pointer"
                >
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{dan.id}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{formatDate(dan.datum)}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{dan.naziv}</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{dan.cena.toLocaleString('sr-RS')} RSD</td>
                  <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{dan.kapacitet}</td>
                  {/* stopPropagation - klik na akcije ne sme da "okine" i klik na red */}
                  <td className="px-6 py-4 whitespace-nowrap text-sm font-medium space-x-2" onClick={(e) => e.stopPropagation()}>
                    <Link
                      to="/administration/dan/$id/edit"
                      params={{ id: dan.id.toString() }}
                      className="text-yellow-600 hover:text-yellow-900"
                    >
                      Izmeni
                    </Link>
                    <button onClick={() => handleDelete(dan.id)} className="text-red-600 hover:text-red-900">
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
