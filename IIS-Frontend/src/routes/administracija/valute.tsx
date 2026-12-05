import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../../App.tsx';

export const Route = createFileRoute('/administracija/valute')({
  component: () => <RailwayApp key="valute" initialSection="valute" />,
});