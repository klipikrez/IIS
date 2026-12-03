import { createFileRoute } from '@tanstack/react-router';
import RailwayApp from '../App';

export const Route = createFileRoute('/')({
  component: () => <RailwayApp key="home" initialSection="home" />,
});
