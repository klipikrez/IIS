
import type { KategorijaPutnikaFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

export function KategorijaPutnikaFormFields({
  value,
  onChange,
}: {
  value: KategorijaPutnikaFormData;
  onChange: (value: KategorijaPutnikaFormData) => void;
}) {
  return (
    <>
      <FormField label="Naziv kategorije">
        <input
          required
          value={value.naziv}
          onChange={(event) => onChange({ ...value, naziv: event.target.value })}
        />
      </FormField>

      <FormField label="Minimalne godine">
        <input
          type="number"
          min="0"
          value={value.minimalneGodine ?? ''}
          onChange={(event) => onChange({
            ...value,
            minimalneGodine: event.target.value === '' ? null : Number(event.target.value),
          })}
        />
      </FormField>

      <FormField label="Maksimalne godine">
        <input
          type="number"
          min="0"
          value={value.maksimalneGodine ?? ''}
          onChange={(event) => onChange({
            ...value,
            maksimalneGodine: event.target.value === '' ? null : Number(event.target.value),
          })}
        />
      </FormField>

      <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
    </>
  );
}
