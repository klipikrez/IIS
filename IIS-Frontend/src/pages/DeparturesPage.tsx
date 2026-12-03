import type { LinijaDto, PolazakDto } from '../model';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface DeparturesPageProps {
  departures: PolazakDto[];
  lines: LinijaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (departure: PolazakDto) => void;
  onDelete: (id: number) => void;
}

const formatDate = (value: string) => new Date(value).toLocaleString('sr-RS', { dateStyle: 'medium', timeStyle: 'short' });

/** Tabela reda vožnje sa vremenima polaska i dolaska. */
export function DeparturesPage({ departures, lines, search, onSearch, onAdd, onEdit, onDelete }: DeparturesPageProps) {
  const lineName = (id: number) => lines.find((line) => line.id === id)?.naziv ?? `Linija #${id}`;
  const filtered = departures.filter((departure) => (departure.nazivLinije ?? lineName(departure.linijaId)).toLowerCase().includes(search.toLowerCase()));

  return (
    <CrudPage title="Red vožnje" description="Upravljanje vremenima polaska i dolaska regionalnih linija." count={departures.length} searchValue={search} onSearchChange={onSearch} onAdd={onAdd}>
      <div className="table-wrap">
        <table>
          <thead><tr><th>ID</th><th>Linija</th><th>Polazak</th><th>Dolazak</th><th>Status</th><th /></tr></thead>
          <tbody>
            {filtered.map((departure) => (
              <tr key={departure.id}>
                <td>#{departure.id}</td><td><b>{departure.nazivLinije ?? lineName(departure.linijaId)}</b></td>
                <td>{formatDate(departure.vremePolaska)}</td><td>{formatDate(departure.vremeDolaska)}</td>
                <td><StatusBadge status={departure.status} /></td>
                <td><ActionButtons onEdit={() => onEdit(departure)} onDelete={() => onDelete(departure.id)} /></td>
              </tr>
            ))}
            {filtered.length === 0 && <tr><td colSpan={6}>Nema polazaka za zadatu pretragu.</td></tr>}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}
