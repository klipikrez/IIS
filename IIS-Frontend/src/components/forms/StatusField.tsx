import type { Status } from '../../model';
import { FormField } from '../ui/FormField';

const statuses: Status[] = ['U obradi', 'Aktivan', 'Pasivan'];

export function StatusField({ value, onChange }: { value: Status; onChange: (value: Status) => void }) {
  return (
    <FormField label="Status">
      <select value={value} onChange={(event) => onChange(event.target.value as Status)}>
        {statuses.map((status) => <option key={status} value={status}>{status}</option>)}
      </select>
    </FormField>
  );
}
