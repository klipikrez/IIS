import type { LinijaDto, PolazakDto } from '../model';
import type { PromocijaDto } from '../model';
import { BadgePercent } from 'lucide-react';
import { ActionButtons } from '../components/ui/ActionButtons';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';
import { getAvailablePromotionsForDeparture } from '../utils/promocije';

interface DeparturesPageProps {
  departures: PolazakDto[];
  lines: LinijaDto[];
  promotions: PromocijaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (departure: PolazakDto) => void;
  onDelete: (id: number) => void;
}

const formatDate = (value: string) => new Date(value).toLocaleString('sr-RS', { dateStyle: 'medium', timeStyle: 'short' });
const formatPrice = (value: number) => `${value.toLocaleString('sr-RS', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} RSD`;

/** Tabela reda vožnje sa vremenima polaska i dolaska. */
export function DeparturesPage({ departures, lines, promotions, search, onSearch, onAdd, onEdit, onDelete }: DeparturesPageProps) {
  const lineName = (id: number) => lines.find((line) => line.id === id)?.naziv ?? `Linija #${id}`;
  const filtered = departures.filter((departure) => (departure.nazivLinije ?? lineName(departure.linijaId)).toLowerCase().includes(search.toLowerCase()));

  return (
    <CrudPage title="Red vožnje" description="Upravljanje vremenima polaska i dolaska regionalnih linija." count={departures.length} searchValue={search} onSearchChange={onSearch} onAdd={onAdd}>
      <div className="table-wrap">
        <table>
          <thead><tr><th>ID</th><th>Linija</th><th>Polazak</th><th>Dolazak</th><th>Cena / popust</th><th>Status</th><th /></tr></thead>
          <tbody>
            {filtered.map((departure) => {
              const bestPromotion = getAvailablePromotionsForDeparture(departure, promotions)[0];
              const discountedPrice = departure.cena != null && bestPromotion
                ? Number((departure.cena * (100 - bestPromotion.procenatPopusta) / 100).toFixed(2))
                : departure.cena;

              return (
              <tr className={bestPromotion ? 'departure-row--discount' : ''} key={departure.id}>
                <td>#{departure.id}</td><td><b>{departure.nazivLinije ?? lineName(departure.linijaId)}</b>
                  {bestPromotion && <span className="discount-indicator"><BadgePercent size={14} /> Popust {bestPromotion.procenatPopusta}%</span>}
                </td>
                <td>{formatDate(departure.vremePolaska)}</td><td>{formatDate(departure.vremeDolaska)}</td>
                <td>{departure.cena == null ? '—' : bestPromotion ? (
                  <span className="discount-price">
                    <s>{formatPrice(departure.cena)}</s>
                    <b>{formatPrice(discountedPrice ?? departure.cena)}</b>
                    <small>{bestPromotion.naziv}</small>
                  </span>
                ) : formatPrice(departure.cena)}</td>
                <td><StatusBadge status={departure.status} /></td>
                <td><ActionButtons onEdit={() => onEdit(departure)} onDelete={() => onDelete(departure.id)} /></td>
              </tr>
              );
            })}
            {filtered.length === 0 && <tr><td colSpan={7}>Nema polazaka za zadatu pretragu.</td></tr>}
          </tbody>
        </table>
      </div>
    </CrudPage>
  );
}
