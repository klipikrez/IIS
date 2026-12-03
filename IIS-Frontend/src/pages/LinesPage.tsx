import { ArrowRight } from 'lucide-react';
import type { LinijaDto, StanicaDto } from '../model';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface LinesPageProps {
  lines: LinijaDto[];
  stations: StanicaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (line: LinijaDto) => void;
  onDelete: (id: number) => void;
}

/** Tabela linija, sa prikazom početne i krajnje stanice. */
export function LinesPage({ lines, stations, search, onSearch, onAdd, onEdit, onDelete }: LinesPageProps) {
  const stationName = (id: number) => stations.find((station) => station.id === id)?.naziv ?? `Stanica #${id}`;
  const filtered = lines.filter((line) => line.naziv.toLowerCase().includes(search.toLowerCase()));

  return (
    <CrudPage title="Šifarnik linija" description="Definišite trase i redosled stanica na svakoj liniji." count={lines.length} searchValue={search} onSearchChange={onSearch} onAdd={onAdd}>
      <div className="table-wrap">
        <table>
          <thead><tr><th>ID</th><th>Naziv linije</th><th>Trasa</th><th>Rok izmene</th><th>Status</th><th /></tr></thead>
          <tbody>
            {filtered.map((line) => (
              <tr key={line.id}>
                <td>#{line.id}</td>
                <td><b>{line.naziv}</b><small className="subcell">{line.opis}</small></td>
                <td>{stationName(line.polaznaStanicaId)} <ArrowRight size={12} /> {stationName(line.dolaznaStanicaId)}<small className="subcell">{line.stajalista?.length ?? 0} stajališta</small></td>
                <td>{line.rokIzmene} min</td><td><StatusBadge status={line.status} /></td>
                <td><ActionButtons onEdit={() => onEdit(line)} onDelete={() => onDelete(line.id)} /></td>
              </tr>
            ))}
            {filtered.length === 0 && <tr><td colSpan={6}>Nema linija za zadatu pretragu.</td></tr>}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}
