import type { ValutaDto } from '../model';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface ValutePageProps {
  valute: ValutaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (valuta: ValutaDto) => void;
  onDelete: (id: number) => void;
}

/** Tabela šifarnika valuta. */
export function ValutePage({
  valute,
  search,
  onSearch,
  onAdd,
  onEdit,
  onDelete,
}: ValutePageProps) {
  const filtered = valute.filter((valuta) =>
    `${valuta.naziv} ${valuta.oznaka}`
      .toLowerCase()
      .includes(search.toLowerCase()),
  );

  return (
    <CrudPage
      title="Šifarnik valuta"
      description="Upravljanje valutama koje se koriste u cenovnicima."
      count={valute.length}
      searchValue={search}
      onSearchChange={onSearch}
      onAdd={onAdd}
    >
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Naziv valute</th>
              <th>Oznaka</th>
              <th>Status</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {filtered.map((valuta) => (
              <tr key={valuta.id}>
                <td>#{valuta.id}</td>
                <td><b>{valuta.naziv}</b></td>
                <td>{valuta.oznaka}</td>
                <td><StatusBadge status={valuta.status} /></td>
                <td>
                  <ActionButtons
                    onEdit={() => onEdit(valuta)}
                    onDelete={() => onDelete(valuta.id)}
                  />
                </td>
              </tr>
            ))}
            {filtered.length === 0 && (
              <tr>
                <td colSpan={5}>Nema valuta za zadatu pretragu.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}