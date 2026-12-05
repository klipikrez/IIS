
import type { ValutaFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

export function ValutaFormFields({
  value,
  onChange,
}: {
  value: ValutaFormData;
  onChange: (value: ValutaFormData) => void;
}) {
  return (
    <>
      <FormField label="Naziv valute">
        <input
          required
          value={value.naziv}
          onChange={(event) => onChange({ ...value, naziv: event.target.value })}
        />
      </FormField>

      <FormField label="Oznaka valute">
        <input
          required
          maxLength={3}
          value={value.oznaka}
          onChange={(event) => onChange({ ...value, oznaka: event.target.value.toUpperCase() })}
        />
      </FormField>

      <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
    </>
  );
}
