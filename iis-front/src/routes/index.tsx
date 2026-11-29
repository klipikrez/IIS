import { createFileRoute, Link } from '@tanstack/react-router';
import { useState } from 'react';
import { konferencijaService } from '../api';

// Ruta "/" -> fajl src/routes/index.tsx
export const Route = createFileRoute('/')({
  // loader se izvršava PRE prikaza komponente; komponenta podatke čita sa Route.useLoaderData()
  loader: async () => {
    const konferencija = await konferencijaService.get();
    return { konferencija };
  },
  component: LandingPage,
});

function LandingPage() {
  const { konferencija } = Route.useLoaderData()
  const [activeTabId, setActiveTabId] = useState(konferencija.dani?.[0]?.id || 0)

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('sr-RS', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  const formatTime = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleTimeString('sr-RS', {
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 to-indigo-100">
      {/* Hero Section */}
      <div className="bg-gradient-to-r from-blue-600 to-indigo-700 text-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16 text-center">
          <h1 className="text-5xl font-bold mb-4">{konferencija.naziv}</h1>
          <div className="flex items-center justify-center gap-4 text-xl mb-6">
            <span className="flex items-center gap-2">
              <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
              </svg>
              {konferencija.lokacija}
            </span>
            <span className="flex items-center gap-2">
              <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
              {konferencija.dani && konferencija.dani.length > 0 && formatDate(konferencija.dani[0].datum)}
            </span>
          </div>
          <p className="text-lg max-w-3xl leading-relaxed mb-6 mx-auto">{konferencija.opis}</p>

          <div className="flex flex-wrap justify-center gap-3">
            <Link
              to="/prijava/new"
              className="inline-flex items-center gap-2 px-6 py-3 bg-white text-indigo-700 font-semibold rounded-lg shadow hover:shadow-md transition-shadow"
            >
              <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
              </svg>
              Pošalji zahtev za prijavu
            </Link>

            <Link
              to="/prijava/view"
              className="inline-flex items-center gap-2 px-6 py-3 bg-indigo-50 text-indigo-800 font-semibold rounded-lg shadow hover:shadow-md transition-shadow"
            >
              <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19.4 15a7.5 7.5 0 10-2.4 2.4L21 21" />
              </svg>
              Pogledaj status prijave
            </Link>
          </div>
        </div>
      </div>

      {/* Days Section */}
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        <h2 className="text-4xl font-bold text-gray-800 mb-8 text-center">Dani konferencije</h2>
        
        {konferencija.dani && konferencija.dani.length > 0 && (
          <div>
            {/* Tabs */}
            <div className="flex flex-wrap gap-2 mb-8 justify-center border-b border-gray-200">
              {konferencija.dani.map((dan) => (
                <button
                  key={dan.id}
                  onClick={() => setActiveTabId(dan.id)}
                  className={`px-6 py-3 font-semibold transition-all border-b-2 ${
                    activeTabId === dan.id
                      ? 'border-indigo-600 text-indigo-600'
                      : 'border-transparent text-gray-600 hover:text-indigo-600'
                  }`}
                >
                  {dan.naziv}
                </button>
              ))}
            </div>

            {/* Predavanja Cards for Active Tab */}
            {konferencija.dani.map((dan) => (
              activeTabId === dan.id && (
                <div key={dan.id} className="space-y-4">
                  <div className="bg-gradient-to-r from-indigo-50 to-purple-50 rounded-lg p-4 mb-6">
                    <h3 className="text-2xl font-bold text-gray-800 mb-2">{dan.naziv}</h3>
                    <div className="flex flex-wrap gap-4 text-gray-700">
                      <div className="flex items-center gap-2">
                        <svg className="w-5 h-5 text-indigo-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                        </svg>
                        <span>{formatDate(dan.datum)}</span>
                      </div>
                      <div className="flex items-center gap-2">
                        <svg className="w-5 h-5 text-indigo-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                        </svg>
                        <span className="font-semibold">{dan.cena.toLocaleString('sr-RS')} RSD</span>
                      </div>
                      <div className="flex items-center gap-2">
                        <svg className="w-5 h-5 text-indigo-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
                        </svg>
                        <span>Kapacitet: {dan.kapacitet} mesta</span>
                      </div>
                    </div>
                    {dan.opis && <p className="text-gray-600 mt-3">{dan.opis}</p>}
                  </div>

                  {/* Predavanja Cards */}
                  {dan.predavanja && dan.predavanja.length > 0 ? (
                    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                      {dan.predavanja.map((predavanje) => (
                        <div key={predavanje.id} className="bg-white rounded-lg shadow-md hover:shadow-lg transition-shadow overflow-hidden border border-gray-200">
                          <div className="bg-gradient-to-r from-indigo-500 to-purple-600 text-white p-4">
                            <h4 className="font-bold text-lg mb-2">{predavanje.tema}</h4>
                            <div className="flex items-center justify-between">
                              <span className="text-sm">{formatTime(predavanje.vremePocetka)}</span>
                              <span className="text-xs bg-indigo-900 bg-opacity-30 px-2 py-1 rounded">{predavanje.tipPredavanja}</span>
                            </div>
                          </div>
                          <div className="p-4">
                            <p className="text-sm text-gray-600 mb-3">{predavanje.trajanjeUMinutima} minuta</p>
                            {predavanje.predavaci && predavanje.predavaci.length > 0 && (
                              <div>
                                <p className="text-xs font-semibold text-gray-700 mb-2">Predavači:</p>
                                <div className="flex flex-wrap gap-2">
                                  {predavanje.predavaci.map((predavac) => (
                                    <span
                                      key={predavac.id}
                                      className="text-xs bg-indigo-100 text-indigo-700 px-2 py-1 rounded"
                                    >
                                      {predavac.ime} {predavac.prezime}
                                    </span>
                                  ))}
                                </div>
                              </div>
                            )}
                          </div>
                        </div>
                      ))}
                    </div>
                  ) : (
                    <div className="text-center py-8 text-gray-500">
                      <p>Nema predavanja za ovaj dan</p>
                    </div>
                  )}
                </div>
              )
            ))}
          </div>
        )}

        {/* Admin Link */}
        <div className="mt-12 text-center">
          <Link
            to="/administration/predavac"
            className="inline-flex items-center gap-2 px-6 py-3 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 transition-colors"
          >
            <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z" />
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
            </svg>
            Administracija
          </Link>
        </div>
      </div>

      {/* Footer */}
      <footer className="bg-gray-900 text-gray-300 py-12 mt-16">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-8 mb-8">
            {/* About */}
            <div>
              <h3 className="text-white font-semibold mb-4">O konferenciji</h3>
              <ul className="space-y-2">
                <li><a href="#" className="hover:text-white transition-colors">O nama</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Istorija</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Misija</a></li>
              </ul>
            </div>

            {/* Program */}
            <div>
              <h3 className="text-white font-semibold mb-4">Program</h3>
              <ul className="space-y-2">
                <li><a href="#" className="hover:text-white transition-colors">Dnevni raspored</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Predavači</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Predavanja</a></li>
              </ul>
            </div>

            {/* Informacije */}
            <div>
              <h3 className="text-white font-semibold mb-4">Informacije</h3>
              <ul className="space-y-2">
                <li><a href="#" className="hover:text-white transition-colors">Kontakt</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Lokacija</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Registracija</a></li>
              </ul>
            </div>

            {/* Pravni uslovi */}
            <div>
              <h3 className="text-white font-semibold mb-4">Pravni uslovi</h3>
              <ul className="space-y-2">
                <li><a href="#" className="hover:text-white transition-colors">Privatnost</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Uslovi korišćenja</a></li>
                <li><a href="#" className="hover:text-white transition-colors">Kolačići</a></li>
              </ul>
            </div>
          </div>

          <div className="border-t border-gray-700 pt-8">
            <div className="flex flex-col md:flex-row justify-between items-center">
              <p className="text-sm">&copy; 2026 Međunarodna konferencija. Sva prava zadržana.</p>
              <div className="flex gap-6 mt-4 md:mt-0">
                <a href="#" className="hover:text-white transition-colors">Facebook</a>
                <a href="#" className="hover:text-white transition-colors">Twitter</a>
                <a href="#" className="hover:text-white transition-colors">LinkedIn</a>
              </div>
            </div>
          </div>
        </div>
      </footer>
    </div>
  );
}