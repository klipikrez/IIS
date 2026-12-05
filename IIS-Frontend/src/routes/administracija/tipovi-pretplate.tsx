import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../../App.tsx';

export const Route = createFileRoute('/administracija/tipovi-pretplate')({
  component: () => <RailwayApp key="tipoviPretplate" initialSection="tipoviPretplate" />,
});