import { RefreshCw } from 'lucide-react';

interface PageHeaderProps {
  title: string;
  onRefresh: () => void;
}

/** Zaglavlje sadržaja sa nazivom sekcije i akcijom osvežavanja. */
export function PageHeader({ title, onRefresh }: PageHeaderProps) {
  return (
    <header className="topbar">
      <div><div className="eyebrow">ŽELEZNIČKI SAOBRAĆAJ / SRBIJA</div><h1>{title}</h1></div>
      <div className="top-actions">
        <span className="live-dot">Sistem dostupan</span>
        <button className="icon-btn" type="button" title="Osveži podatke" onClick={onRefresh}>
          <RefreshCw size={17} />
        </button>
      </div>
    </header>
  );
}
