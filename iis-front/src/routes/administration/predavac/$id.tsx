import { createFileRoute, Link } from '@tanstack/react-router';
import { predavacService } from '../../../api';

export const Route = createFileRoute('/administration/predavac/$id')({
  loader: async ({ params }) => {
    const predavac = await predavacService.getById(Number(params.id));
    return { predavac };
  },
  component: PredavacDetail,
});

function PredavacDetail() {
  const { id } = Route.useParams();
  const { predavac } = Route.useLoaderData();

  if (!predavac) {
    return (
      <div className="p-8">
        <div className="text-red-600 mb-4">Greška: Predavač nije pronađen</div>
        <Link
          to="/administration/predavac"
          className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 inline-block"
        >
          Nazad na listu
        </Link>
      </div>
    );
  }

  return (
    <div className="p-8 max-w-2xl mx-auto">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold">Detalji predavača</h1>
        <div className="space-x-2">
          <Link
            to="/administration/predavac/$id/edit"
            params={{ id }}
            className="bg-yellow-600 hover:bg-yellow-700 text-white font-bold py-2 px-4 rounded inline-block"
          >
            Izmeni
          </Link>
          <Link
            to="/administration/predavac"
            className="bg-gray-500 hover:bg-gray-700 text-white font-bold py-2 px-4 rounded inline-block"
          >
            Nazad
          </Link>
        </div>
      </div>

      <div className="bg-white shadow-md rounded px-8 pt-6 pb-8">
        <h2 className="text-xl font-semibold text-gray-800 mb-4">Osnovne informacije</h2>
        <div className="grid grid-cols-1 gap-4">
          <div>
            <label className="block text-gray-700 text-sm font-bold mb-2">ID</label>
            <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavac.id}</p>
          </div>
          <div>
            <label className="block text-gray-700 text-sm font-bold mb-2">Ime</label>
            <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavac.ime}</p>
          </div>
          <div>
            <label className="block text-gray-700 text-sm font-bold mb-2">Prezime</label>
            <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavac.prezime}</p>
          </div>
        </div>
      </div>
    </div>
  );
}
