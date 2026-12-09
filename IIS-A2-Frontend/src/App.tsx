import { TrainFront, ChartNoAxesCombined } from 'lucide-react';
import IzvestajPage from './pages/IzvestajPage';
import './App.css';

function App() {
  return (
    <div className="app">

      <header className="app-header">

        <div className="app-brand">
          <div className="app-logo">
            <TrainFront size={30} />
          </div>

          <div>
            <h1>Železnica</h1>
            <p>Informacioni sistem železničkog saobraćaja</p>
          </div>
        </div>

        <div className="app-module">
          <ChartNoAxesCombined size={22} />
          <span>A2 – Izveštaji</span>
        </div>

      </header>

      <div className="app-content">
        <IzvestajPage />
      </div>

    </div>
  );
}

export default App;