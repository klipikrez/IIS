
import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../../App.tsx';

export const Route = createFileRoute('/administracija/cenovnici')({
  component: () => <RailwayApp key="cenovnici" initialSection="cenovnici" />,
});