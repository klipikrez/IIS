import {
  ChevronRight,
  LayoutDashboard,
  MapPinned,
  Route,
  ShieldCheck,
  Tags,
  Ticket,
  TrainFront,
  Users,
  CalendarDays,
  Coins,
  Receipt,
} from 'lucide-react';
import type { LucideIcon } from 'lucide-react';

export type AppSection =
  | 'home'
  | 'rezervacija'
  | 'pretplatneKarte'
  | 'karte'
  | 'stanice'
  | 'linije'
  | 'polasci'
  | 'promocije'
  | 'kategorijePutnika'
  | 'tipoviPretplate'
  | 'valute'
  | 'cenovnici';

interface SidebarProps {
  activeSection: AppSection;
  onNavigate: (section: AppSection) => void;
}

const navigation: { id: AppSection; label: string; icon: LucideIcon }[] = [
  { id: 'home', label: 'Pregled', icon: LayoutDashboard },
  { id: 'rezervacija', label: 'Kupi kartu', icon: Ticket },
  { id: 'pretplatneKarte', label: 'Kupovina pretplatnih karata', icon: Ticket },
  { id: 'karte', label: 'Moje karte', icon: Ticket },
  { id: 'stanice', label: 'Stanice', icon: MapPinned },
  { id: 'linije', label: 'Linije', icon: Route },
  { id: 'polasci', label: 'Polasci', icon: TrainFront },
  { id: 'promocije', label: 'Promocije', icon: Tags },
  { id: 'kategorijePutnika', label: 'Kategorije putnika', icon: Users },
  { id: 'tipoviPretplate', label: 'Tipovi pretplate', icon: CalendarDays },
  { id: 'valute', label: 'Valute', icon: Coins },
  { id: 'cenovnici', label: 'Cenovnici', icon: Receipt },
];

/** Glavna navigacija aplikacije. */
export function Sidebar({ activeSection, onNavigate }: SidebarProps) {
  return (
    <aside className="sidebar">
      <div className="brand">
        <div className="brand-mark"><TrainFront size={23} /></div>
        <div><strong>ŽELEZNICA</strong><small>Putovanje počinje ovde</small></div>
      </div>

      <div className="nav-caption">MENI</div>
      <nav>
        {navigation.map(({ id, label, icon: Icon }) => (
          <button
            key={id}
            type="button"
            className={`nav-item ${activeSection === id ? 'active' : ''}`}
            onClick={() => onNavigate(id)}
          >
            <Icon size={18} />
            <span>{label}</span>
            {activeSection === id && <ChevronRight size={16} className="nav-arrow" />}
          </button>
        ))}
      </nav>

      <div className="sidebar-bottom">
        <div className="support-icon"><ShieldCheck size={18} /></div>
        <div><b>Sigurno putovanje</b><small>Vaša karta, vaš izbor.</small></div>
      </div>
    </aside>
  );
}
