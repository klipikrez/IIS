import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../../App.tsx';

export const Route = createFileRoute('/administracija/stanice')({
  component: () => <RailwayApp key="stanice" initialSection="stanice" />,
});
