import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../../App.tsx';

export const Route = createFileRoute('/administracija/promocije')({
  component: () => <RailwayApp key="promocije" initialSection="promocije" />,
});
