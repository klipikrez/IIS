import type { StationFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

export function StationFormFields({ value, onChange }: { value: StationFormData; onChange: (value: StationFormData) => void }) {
  return (
    <>
      <FormField label="Naziv stanice"><input required value={value.naziv} onChange={(event) => onChange({ ...value, naziv: event.target.value })} /></FormField>
      <FormField label="Naselje"><input value={value.naselje} onChange={(event) => onChange({ ...value, naselje: event.target.value })} /></FormField>
      <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
    </>
  );
}
