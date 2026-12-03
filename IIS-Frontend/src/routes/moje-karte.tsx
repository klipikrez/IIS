import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../App';

export const Route = createFileRoute('/moje-karte')({
  component: () => <RailwayApp key="moje-karte" initialSection="karte" />,
});
