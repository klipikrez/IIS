import { Pencil, Trash2 } from 'lucide-react';

interface ActionButtonsProps {
  onEdit: () => void;
  onDelete: () => void;
}

/** Standardizovane akcije za izmenu i brisanje zapisa u tabelama. */
export function ActionButtons({ onEdit, onDelete }: ActionButtonsProps) {
  return (
    <div className="row-actions">
      <button type="button" title="Izmeni" onClick={onEdit}>
        <Pencil size={15} />
      </button>
      <button type="button" title="Obriši" className="delete" onClick={onDelete}>
        <Trash2 size={15} />
      </button>
    </div>
  );
}
