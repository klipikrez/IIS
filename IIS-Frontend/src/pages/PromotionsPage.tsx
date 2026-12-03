import { CalendarDays, Pencil, Trash2 } from 'lucide-react';
import type { PromocijaDto } from '../model';
import { CrudPage } from '../components/ui/CrudPage';
import { StatusBadge } from '../components/ui/StatusBadge';

interface PromotionsPageProps {
  promotions: PromocijaDto[];
  search: string;
  onSearch: (value: string) => void;
  onAdd: () => void;
  onEdit: (promotion: PromocijaDto) => void;
  onDelete: (id: number) => void;
}

const formatDate = (value: string) => new Date(value).toLocaleDateString('sr-RS');

/** Kartice aktivnih i prethodno definisanih promotivnih ponuda. */
export function PromotionsPage({ promotions, search, onSearch, onAdd, onEdit, onDelete }: PromotionsPageProps) {
  const filtered = promotions.filter((promotion) => promotion.naziv.toLowerCase().includes(search.toLowerCase()));

  return (
    <CrudPage title="Promotivne ponude" description="Kreirajte popuste i povežite ih sa odgovarajućim linijama." count={promotions.length} searchValue={search} onSearchChange={onSearch} onAdd={onAdd}>
      <div className="promo-grid">
        {filtered.map((promotion) => (
          <article className="promo-card" key={promotion.id}>
            <div className="promo-top"><span className="promo-label">PROMOCIJA</span><StatusBadge status={promotion.status} /></div>
            <div className="discount">{promotion.procenatPopusta}<sup>%</sup><small>POPUSTA</small></div>
            <h3>{promotion.naziv}</h3>
            <p>{promotion.opis || 'Specijalna ponuda za vaše putovanje.'}</p>
            <div className="promo-dates"><CalendarDays size={14} />{formatDate(promotion.datumOd)} – {formatDate(promotion.datumDo)}</div>
            <div className="promo-lines">{promotion.linijaIds?.length ?? 0} povezanih linija</div>
            <div className="promo-actions">
              <button onClick={() => onEdit(promotion)}><Pencil size={14} /> Izmeni</button>
              <button className="danger-link" onClick={() => onDelete(promotion.id)}><Trash2 size={14} /> Obriši</button>
            </div>
          </article>
        ))}
        {filtered.length === 0 && <p>Nema promocija za zadatu pretragu.</p>}
      </div>
    </CrudPage>
  );
}
