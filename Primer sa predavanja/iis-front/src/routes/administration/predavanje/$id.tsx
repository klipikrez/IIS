import { createFileRoute, Link } from '@tanstack/react-router';
import { predavanjeService } from '../../../api';

export const Route = createFileRoute('/administration/predavanje/$id')({
  loader: async ({ params }) => {
    const predavanje = await predavanjeService.getById(Number(params.id));
    return { predavanje };
  },
  component: PredavanjeDetails,
});

function PredavanjeDetails() {
  const { predavanje } = Route.useLoaderData();
  const { id } = Route.useParams();

  const formatDateTime = (dateString: string) => new Date(dateString).toLocaleString('sr-RS');

  if (!predavanje) {
    return (
      <div className="p-8">
        <div className="text-red-600 mb-4">Greška: Predavanje nije pronađeno</div>
        <Link
          to="/administration/predavanje"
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
        <h1 className="text-3xl font-bold">Detalji predavanja</h1>
        <div className="space-x-2">
          <Link
            to="/administration/predavanje/$id/edit"
            params={{ id }}
            className="bg-yellow-600 hover:bg-yellow-700 text-white font-bold py-2 px-4 rounded inline-block"
          >
            Izmeni
          </Link>
          <Link
            to="/administration/predavanje"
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
              <label className="block text-gray-700 text-sm font-bold mb-2">Tema</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavanje.tema}</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Tip predavanja</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">
                <span className="inline-block bg-indigo-100 text-indigo-700 px-2 py-1 rounded text-sm">
                  {predavanje.tipPredavanja}
                </span>
              </p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Početak</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{formatDateTime(predavanje.vremePocetka)}</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Trajanje</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavanje.trajanjeUMinutima} minuta</p>
            </div>
          </div>
        </div>

        <div className="mb-6 pb-6 border-b border-gray-200">
          <h2 className="text-xl font-semibold text-gray-800 mb-4">Dan konferencije</h2>
          <div className="grid grid-cols-1 gap-4">
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Naziv dana</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavanje.dan.naziv}</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Datum</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{new Date(predavanje.dan.datum).toLocaleDateString('sr-RS')}</p>
            </div>
            <div>
              <label className="block text-gray-700 text-sm font-bold mb-2">Opis dana</label>
              <p className="text-gray-900 bg-gray-50 rounded px-3 py-2 whitespace-pre-wrap">{predavanje.dan.opis}</p>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-gray-700 text-sm font-bold mb-2">Cena</label>
                <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavanje.dan.cena.toLocaleString('sr-RS')} RSD</p>
              </div>
              <div>
                <label className="block text-gray-700 text-sm font-bold mb-2">Kapacitet</label>
                <p className="text-gray-900 bg-gray-50 rounded px-3 py-2">{predavanje.dan.kapacitet} mesta</p>
              </div>
            </div>
          </div>
        </div>

        <div>
          <h2 className="text-xl font-semibold text-gray-800 mb-4">Predavači</h2>
          <div className="border rounded p-4 bg-gray-50">
            {predavanje.predavacs && predavanje.predavacs.length > 0 ? (
              <ul className="space-y-2">
                {predavanje.predavacs.map((p) => (
                  <li key={p.id} className="flex items-center gap-2">
                    <span className="w-2 h-2 bg-indigo-600 rounded-full"></span>
                    <span className="text-gray-900">{p.ime} {p.prezime}</span>
                  </li>
                ))}
              </ul>
            ) : (
              <p className="text-gray-600 italic">Nema dodatih predavača.</p>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
