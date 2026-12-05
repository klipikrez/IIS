import type { KategorijaPutnikaDto } from '../model';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface KategorijePutnikaPageProps {
  kategorije: KategorijaPutnikaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (kategorija: KategorijaPutnikaDto) => void;
  onDelete: (id: number) => void;
}

/** Tabela šifarnika kategorija putnika. */
export function KategorijePutnikaPage({
  kategorije,
  search,
  onSearch,
  onAdd,
  onEdit,
  onDelete,
}: KategorijePutnikaPageProps) {
  const filtered = kategorije.filter((kategorija) =>
    kategorija.naziv.toLowerCase().includes(search.toLowerCase()),
  );

  return (
    <CrudPage
      title="Šifarnik kategorija putnika"
      description="Upravljanje kategorijama putnika i starosnim ograničenjima."
      count={kategorije.length}
      searchValue={search}
      onSearchChange={onSearch}
      onAdd={onAdd}
    >
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Naziv kategorije</th>
              <th>Minimalne godine</th>
              <th>Maksimalne godine</th>
              <th>Status</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {filtered.map((kategorija) => (
              <tr key={kategorija.id}>
                <td>#{kategorija.id}</td>
                <td><b>{kategorija.naziv}</b></td>
                <td>{kategorija.minimalneGodine ?? '—'}</td>
                <td>{kategorija.maksimalneGodine ?? '—'}</td>
                <td><StatusBadge status={kategorija.status} /></td>
                <td>
                  <ActionButtons
                    onEdit={() => onEdit(kategorija)}
                    onDelete={() => onDelete(kategorija.id)}
                  />
                </td>
              </tr>
            ))}
            {filtered.length === 0 && (
              <tr>
                <td colSpan={6}>Nema kategorija za zadatu pretragu.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}