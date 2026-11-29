import { createRouter as createTanStackRouter, Link, useRouter } from '@tanstack/react-router'
import type { ErrorComponentProps } from '@tanstack/react-router'
// routeTree.gen.ts NE pišemo ručno - generiše ga Vite plugin (tanstackRouter) iz foldera src/routes
import { routeTree } from './routeTree.gen'

export function getRouter() {
  const router = createTanStackRouter({
    routeTree,
    scrollRestoration: true,

    // PRELOAD - kada se pokreće loader rute PRE nego što korisnik klikne na <Link>:
    //   'intent'   -> kada korisnik pređe mišem preko linka (ili ga fokusira)
    //   'viewport' -> čim se link pojavi na ekranu
    //   'render'   -> čim se link iscrta
    //   false      -> nema preload-a, loader se pokreće tek na klik
    // Može da se promeni i za pojedinačni link: <Link to="..." preload={false} />
    defaultPreload: 'intent', 
    // Koliko dugo (ms) se preload-ovani podaci smatraju svežim. 0 = pri kliku se uvek ponovo učitaju
    defaultPreloadStaleTime: 0,

    // Šta se prikazuje dok loader radi (prikazuje se tek ako učitavanje traje duže od 1s)
    defaultPendingComponent: () => <div className="p-8 text-gray-600">Učitavanje...</div>,
    // Šta se prikazuje kada loader (ili komponenta) baci grešku
    defaultErrorComponent: RouteError,
    // Šta se prikazuje kada URL ne odgovara ni jednoj ruti
    defaultNotFoundComponent: () => (
      <div className="p-8">
        <h1 className="text-2xl font-bold mb-4">Stranica nije pronađena</h1>
        <Link to="/" className="text-indigo-600 hover:text-indigo-800">← Nazad na početnu</Link>
      </div>
    ),
  })

  return router
}

function RouteError({ error }: ErrorComponentProps) {
  const router = useRouter()

  return (
    <div className="p-8">
      <div className="mb-4 p-4 bg-red-100 border border-red-400 text-red-700 rounded">
        Greška: {error instanceof Error ? error.message : String(error)}
      </div>
      <button
        onClick={() => router.invalidate()}
        className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700"
      >
        Pokušaj ponovo
      </button>
    </div>
  )
}

// Registracija router-a -> TypeScript zna sve rute, pa su <Link to="..."> i navigate({ to }) type-safe
declare module '@tanstack/react-router' {
  interface Register {
    router: ReturnType<typeof getRouter>
  }
}
