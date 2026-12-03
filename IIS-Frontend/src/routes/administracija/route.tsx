import { createFileRoute, Outlet } from '@tanstack/react-router';

/** Zajednička layout ruta za sve administrativne šifarnike. */
export const Route = createFileRoute('/administracija')({
  component: () => <Outlet />,
});
