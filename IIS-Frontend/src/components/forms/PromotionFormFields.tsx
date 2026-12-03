import type { LinijaDto } from '../../model';
import type { PromotionFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

export function PromotionFormFields({ value, lines, onChange }: { value: PromotionFormData; lines: LinijaDto[]; onChange: (value: PromotionFormData) => void }) {
  const toggleLine = (lineId: number, checked: boolean) => onChange({
    ...value,
    linijaIds: checked ? [...value.linijaIds, lineId] : value.linijaIds.filter((id) => id !== lineId),
  });

  return (
    <>
      <FormField label="Naziv promocije"><input required value={value.naziv} onChange={(event) => onChange({ ...value, naziv: event.target.value })} /></FormField>
      <FormField label="Opis"><textarea value={value.opis} onChange={(event) => onChange({ ...value, opis: event.target.value })} /></FormField>
      <div className="form-row">
        <FormField label="Popust (%)"><input type="number" min="0" max="100" required value={value.procenatPopusta} onChange={(event) => onChange({ ...value, procenatPopusta: Number(event.target.value) })} /></FormField>
        <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
      </div>
      <div className="form-row">
        <FormField label="Važi od"><input type="datetime-local" required value={value.datumOd} onChange={(event) => onChange({ ...value, datumOd: event.target.value })} /></FormField>
        <FormField label="Važi do"><input type="datetime-local" required value={value.datumDo} onChange={(event) => onChange({ ...value, datumDo: event.target.value })} /></FormField>
      </div>
      <FormField label="Linije na koje se promocija odnosi">
        <div className="check-list">
          {lines.map((line) => (
            <label key={line.id}>
              <input type="checkbox" checked={value.linijaIds.includes(line.id)} onChange={(event) => toggleLine(line.id, event.target.checked)} />
              {line.naziv}
            </label>
          ))}
        </div>
      </FormField>
    </>
  );
}
