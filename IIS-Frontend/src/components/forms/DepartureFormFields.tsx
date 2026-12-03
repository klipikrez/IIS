import type { LinijaDto } from '../../model';
import type { DepartureFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

export function DepartureFormFields({ value, lines, onChange }: { value: DepartureFormData; lines: LinijaDto[]; onChange: (value: DepartureFormData) => void }) {
  return (
    <>
      <FormField label="Linija">
        <select required value={value.linijaId} onChange={(event) => onChange({ ...value, linijaId: Number(event.target.value) })}>
          <option value={0}>Izaberite regionalnu liniju</option>
          {lines.filter((line) => line.status === 'Aktivan').map((line) => <option key={line.id} value={line.id}>{line.naziv}</option>)}
        </select>
      </FormField>
      <div className="form-row">
        <FormField label="Vreme polaska"><input type="datetime-local" required value={value.vremePolaska} onChange={(event) => onChange({ ...value, vremePolaska: event.target.value })} /></FormField>
        <FormField label="Vreme dolaska"><input type="datetime-local" required value={value.vremeDolaska} onChange={(event) => onChange({ ...value, vremeDolaska: event.target.value })} /></FormField>
      </div>
      <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
    </>
  );
}
