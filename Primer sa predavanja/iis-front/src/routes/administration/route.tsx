import { createFileRoute, Link, Outlet } from '@tanstack/react-router';

// route.tsx u folderu = LAYOUT ruta za sve rute u tom folderu (/administration/...)
// Layout se iscrtava jednom, a na mestu <Outlet /> se renderuje trenutno aktivna child ruta.
export const Route = createFileRoute('/administration')({
  component: AdministrationLayout,
});

function AdministrationLayout() {
  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header Navigation */}
      <header className="bg-white shadow-md">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-4">
            <Link to="/" className="flex items-center gap-2 text-xl font-bold text-indigo-600 hover:text-indigo-700">
              <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M10 19l-7-7m0 0l7-7m-7 7h18" />
              </svg>
              Nazad na početnu
            </Link>
            <h1 className="text-2xl font-bold text-gray-800">Administracija</h1>
          </div>
          
          {/* Navigation Links */}
          <nav className="flex gap-1 border-t border-gray-200">
            <Link
              to="/administration/predavac"
              className="px-4 py-3 text-gray-700 hover:text-indigo-600 hover:bg-indigo-50 transition-colors border-b-2 border-transparent hover:border-indigo-600"
              activeProps={{
                className: "px-4 py-3 text-indigo-600 bg-indigo-50 border-b-2 border-indigo-600 font-semibold"
              }}
            >
              Predavači
            </Link>
            <Link
              to="/administration/dan"
              className="px-4 py-3 text-gray-700 hover:text-indigo-600 hover:bg-indigo-50 transition-colors border-b-2 border-transparent hover:border-indigo-600"
              activeProps={{
                className: "px-4 py-3 text-indigo-600 bg-indigo-50 border-b-2 border-indigo-600 font-semibold"
              }}
            >
              Dani
            </Link>
            {/* preload za pojedinačni link - nadjačava defaultPreload iz router.tsx */}
            <Link
              to="/administration/predavanje"
              preload="viewport"
              className="px-4 py-3 text-gray-700 hover:text-indigo-600 hover:bg-indigo-50 transition-colors border-b-2 border-transparent hover:border-indigo-600"
              activeProps={{
                className: "px-4 py-3 text-indigo-600 bg-indigo-50 border-b-2 border-indigo-600 font-semibold"
              }}
            >
              Predavanja
            </Link>
          </nav>
        </div>
      </header>

      {/* Content */}
      <main>
        {/* Ovde se renderuje child ruta (npr. administration/dan/index.tsx) */}
        <Outlet />
      </main>
    </div>
  );
}
