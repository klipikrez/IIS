
import type { CenovnikDto, LinijaDto, KategorijaPutnikaDto, TipPretplateDto, ValutaDto } from '../model';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface CenovniciPageProps {
  cenovnici: CenovnikDto[];
  linije: LinijaDto[];
  kategorije: KategorijaPutnikaDto[];
  tipoviPretplate: TipPretplateDto[];
  valute: ValutaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (cenovnik: CenovnikDto) => void;
  onDelete: (id: number) => void;
}

export function CenovniciPage({
  cenovnici,
  linije,
  kategorije,
  tipoviPretplate,
  valute,
  search,
  onSearch,
  onAdd,
  onEdit,
  onDelete,
}: CenovniciPageProps) {
  const getNaziv = (items: { id: number; naziv: string }[], id: number) =>
    items.find((item) => item.id === id)?.naziv ?? `ID: ${id}`;

  const filtered = cenovnici.filter((cenovnik) => {
    const tekst = [
      getNaziv(linije, cenovnik.linijaId),
      getNaziv(kategorije, cenovnik.kategorijaPutnikaId),
      getNaziv(valute, cenovnik.valutaId),
      cenovnik.tipPretplateId !== null
        ? getNaziv(tipoviPretplate, cenovnik.tipPretplateId)
        : '',
    ].join(' ').toLowerCase();

    return tekst.includes(search.toLowerCase());
  });

  return (
    <CrudPage
      title="Šifarnik cenovnika"
      description="Upravljanje cenama karata prema liniji, kategoriji putnika i tipu pretplate."
      count={cenovnici.length}
      searchValue={search}
      onSearchChange={onSearch}
      onAdd={onAdd}
    >
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Linija</th>
              <th>Kategorija putnika</th>
              <th>Tip pretplate</th>
              <th>Cena</th>
              <th>Valuta</th>
              <th>Važi od</th>
              <th>Važi do</th>
              <th>Status</th>
              <th />
            </tr>
          </thead>
          <tbody>
            {filtered.map((cenovnik) => (
              <tr key={cenovnik.id}>
                <td>#{cenovnik.id}</td>
                <td>{getNaziv(linije, cenovnik.linijaId)}</td>
                <td>{getNaziv(kategorije, cenovnik.kategorijaPutnikaId)}</td>
                <td>
                  {cenovnik.tipPretplateId !== null
                    ? getNaziv(tipoviPretplate, cenovnik.tipPretplateId)
                    : 'Pojedinačna karta'}
                </td>
                <td><b>{cenovnik.cena}</b></td>
                <td>{getNaziv(valute, cenovnik.valutaId)}</td>
                <td>{new Date(cenovnik.datumVazenjaOd).toLocaleDateString('sr-RS')}</td>
                <td>
                  {cenovnik.datumVazenjaDo
                    ? new Date(cenovnik.datumVazenjaDo).toLocaleDateString('sr-RS')
                    : 'Neograničeno'}
                </td>
                <td><StatusBadge status={cenovnik.status} /></td>
                <td>
                  <ActionButtons
                    onEdit={() => onEdit(cenovnik)}
                    onDelete={() => onDelete(cenovnik.id)}
                  />
                </td>
              </tr>
            ))}
            {filtered.length === 0 && (
              <tr>
                <td colSpan={10}>Nema cenovnika za zadatu pretragu.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}
