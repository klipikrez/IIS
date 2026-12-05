import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../../App.tsx';

export const Route = createFileRoute('/administracija/kategorije-putnika')({
  component: () => <RailwayApp key="kategorijePutnika" initialSection="kategorijePutnika" />,
});