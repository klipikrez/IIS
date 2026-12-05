import type { TipPretplateDto } from '../model';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface TipoviPretplatePageProps {
  tipovi: TipPretplateDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (tip: TipPretplateDto) => void;
  onDelete: (id: number) => void;
}

/** Tabela šifarnika tipova pretplate. */
export function TipoviPretplatePage({
  tipovi,
  search,
  onSearch,
  onAdd,
  onEdit,
  onDelete,
}: TipoviPretplatePageProps) {
  const filtered = tipovi.filter((tip) =>
    tip.naziv.toLowerCase().includes(search.toLowerCase()),
  );

  return (
    <CrudPage
      title="Šifarnik tipova pretplate"
      description="Upravljanje tipovima pretplate i njihovim trajanjem."
      count={tipovi.length}
      searchValue={search}
      onSearchChange={onSearch}
      onAdd={onAdd}
    >
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Naziv tipa pretplate</th>
              <th>Trajanje (dana)</th>
              <th>Status</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {filtered.map((tip) => (
              <tr key={tip.id}>
                <td>#{tip.id}</td>
                <td><b>{tip.naziv}</b></td>
                <td>{tip.trajanjeDana}</td>
                <td><StatusBadge status={tip.status} /></td>
                <td>
                  <ActionButtons
                    onEdit={() => onEdit(tip)}
                    onDelete={() => onDelete(tip.id)}
                  />
                </td>
              </tr>
            ))}
            {filtered.length === 0 && (
              <tr>
                <td colSpan={5}>Nema tipova pretplate za zadatu pretragu.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}