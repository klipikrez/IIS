import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../App';

export const Route = createFileRoute('/rezervacija')({
  component: () => <RailwayApp key="rezervacija" initialSection="rezervacija" />,
});
