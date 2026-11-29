import { createFileRoute, Link } from '@tanstack/react-router';
import { danService } from '../../../api';

// $id u imenu fajla = dinamički parametar putanje -> /administration/dan/5 daje params.id === '5'
export const Route = createFileRoute('/administration/dan/$id')({
  loader: async ({ params }) => {
    const dan = await danService.getById(Number(params.id));
    return { dan };
  },
  component: DanDetail,
});

function DanDetail() {
  const { id } = Route.useParams();
  const { dan } = Route.useLoaderData();

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('sr-RS', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  // Backend vraća 204 (null) ako dan sa tim ID-jem ne postoji
  if (!dan) {
    return (
      <div className="p-8">
        <div className="text-red-600 mb-4">Greška: Dan nije pronađen</div>
        <Link
          to="/administration/dan"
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
        <h1 className="text-3xl font-bold">Detalji dana</h1>
        <div className="space-x-2">
          {/* Linkovanje sa parametrom: to + params */}
          <Link
            to="/administration/dan/$id/edit"
            params={{ id }}
            className="bg-yellow-600 hover:bg-yellow-700 text-white font-bold py-2 px-4 rounded inline-block"
          >
            Izmeni
          </Link>
          <Link
            to="/administration/dan"
            className="bg-gray-500 hover:bg-gray-700 text-white font-bold py-2 px-4 rounded inline-block"
          >
            Nazad
          </Link>
        </div>
      </div>

      <div className="bg-white shadow-md rounded px-8 pt-6 pb-8">
        <div className="mb-6 pb-6 border-b border-gray-200">
          <h2 className="text-xl font-semibold text-gray-800 mb-4">Osnovne informacije</h2>
          <div className="grid grid-cols-1 gap-4">
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">ID</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{dan.id}</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Datum</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{formatDate(dan.datum)}</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Naziv</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{dan.naziv}</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Opis</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2 whitespace-pre-wrap">{dan.opis}</p>
            </div>
          </div>
        </div>

        <div>
          <h2 className="text-xl font-semibold text-gray-800 mb-4">Dodatne informacije</h2>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Cena</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{dan.cena.toLocaleString('sr-RS')} RSD</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Kapacitet</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{dan.kapacitet} mesta</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
