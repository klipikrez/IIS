import { createFileRoute } from '@tanstack/react-router';
import App from '../App';

export const Route = createFileRoute('/pretplatne-karte')({
  component: PretplatneKarteRoute,
});

function PretplatneKarteRoute() {
  return <App initialSection="pretplatneKarte" />;
}