import type { StanicaDto } from '../model';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface StationsPageProps {
  stations: StanicaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (station: StanicaDto) => void;
  onDelete: (id: number) => void;
}

/** Tabela šifarnika železničkih stanica. */
export function StationsPage({ stations, search, onSearch, onAdd, onEdit, onDelete }: StationsPageProps) {
  const filtered = stations.filter((station) => `${station.naziv} ${station.naselje ?? ''}`.toLowerCase().includes(search.toLowerCase()));

  return (
    <CrudPage title="Šifarnik stanica" description="Upravljanje železničkim stanicama i njihovim statusima." count={stations.length} searchValue={search} onSearchChange={onSearch} onAdd={onAdd}>
      <div className="table-wrap">
        <table>
          <thead><tr><th>ID</th><th>Naziv stanice</th><th>Naselje</th><th>Status</th><th /></tr></thead>
          <tbody>
            {filtered.map((station) => (
              <tr key={station.id}>
                <td>#{station.id}</td><td><b>{station.naziv}</b></td><td>{station.naselje || '—'}</td>
                <td><StatusBadge status={station.status} /></td>
                <td><ActionButtons onEdit={() => onEdit(station)} onDelete={() => onDelete(station.id)} /></td>
              </tr>
            ))}
            {filtered.length === 0 && <tr><td colSpan={5}>Nema stanica za zadatu pretragu.</td></tr>}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}
