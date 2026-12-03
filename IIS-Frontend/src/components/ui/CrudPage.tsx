import type { ReactNode } from 'react';
import { Plus, Search } from 'lucide-react';

interface CrudPageProps {
  title: string;
  description: string;
  count: number;
  searchValue: string;
  onSearchChange: (value: string) => void;
  onAdd: () => void;
  children: ReactNode;
}

/** Zajednički okvir za sve stranice šifarnika. */
export function CrudPage({ title, description, count, searchValue, onSearchChange, onAdd, children }: CrudPageProps) {
  return (
    <section className="crud-page">
      <div className="crud-heading">
        <div>
          <span className="eyebrow">ADMINISTRACIJA / ŠIFARNICI</span>
          <h2>{title}</h2>
          <p>{description}</p>
        </div>
        <button className="primary-btn" onClick={onAdd}>
          <Plus size={17} /> Dodaj novi
        </button>
      </div>

      <div className="table-toolbar">
        <div className="record-count">Ukupno zapisa <b>{count}</b></div>
        <label className="table-search">
          <Search size={16} />
          <input
            value={searchValue}
            onChange={(event) => onSearchChange(event.target.value)}
            placeholder="Pretraži…"
          />
        </label>
      </div>

      {children}
    </section>
  );
}
