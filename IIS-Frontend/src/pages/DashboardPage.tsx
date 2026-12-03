import { ArrowRight, MapPinned, RefreshCw, Route, Tags, Ticket, TrainFront } from 'lucide-react';
import type { AppSection } from '../components/layout/Sidebar';
import { StatCard } from '../components/ui/StatCard';

interface DashboardPageProps {
  stationCount: number;
  lineCount: number;
  departureCount: number;
  promotionCount: number;
  onNavigate: (section: AppSection) => void;
  onRefresh: () => void;
}

/** Početna kontrolna tabla sa kratkim pregledom sistema. */
export function DashboardPage({ stationCount, lineCount, departureCount, promotionCount, onNavigate, onRefresh }: DashboardPageProps) {
  return (
    <>
      <section className="hero">
        <div className="hero-copy">
          <span className="hero-tag">PUTUJ PAMETNIJE</span>
          <h2>Sledeća stanica:<br /><em>nešto lepo.</em></h2>
          <p>Pronađite polazak, rezervišite svoje mesto i uživajte u putovanju.</p>
          <button className="primary-btn" onClick={() => onNavigate('rezervacija')}>
            Pronađi polazak <ArrowRight size={17} />
          </button>
        </div>
        <div className="hero-art">
          <div className="sun" />
          <div className="track track-one" />
          <div className="track track-two" />
          <div className="train-illustration"><TrainFront size={116} strokeWidth={1.1} /></div>
          <div className="cityline">BEOGRAD <span>•</span> NOVI SAD <span>•</span> NIŠ</div>
        </div>
      </section>

      <div className="section-heading">
        <div><span className="eyebrow">KONTROLNA TABLA</span><h2>Pregled sistema</h2></div>
        <button className="text-btn" onClick={onRefresh}>Osveži <RefreshCw size={14} /></button>
      </div>

      <div className="stats-grid">
        <StatCard icon={MapPinned} label="Registrovane stanice" value={stationCount} />
        <StatCard icon={Route} label="Železničke linije" value={lineCount} />
        <StatCard icon={TrainFront} label="Evidentirani polasci" value={departureCount} />
        <StatCard icon={Tags} label="Promocije" value={promotionCount} />
      </div>

      <section className="panel welcome-panel">
        <div className="welcome-icon"><Ticket size={22} /></div>
        <div><h3>Spremni za novo putovanje?</h3><p>Pretražite regionalne polaske i rezervišite sedišta u nekoliko koraka.</p></div>
        <button className="outline-btn" onClick={() => onNavigate('rezervacija')}>Rezerviši kartu <ArrowRight size={16} /></button>
      </section>
    </>
  );
}
