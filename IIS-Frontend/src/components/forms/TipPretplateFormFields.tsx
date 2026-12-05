
import type { TipPretplateFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

export function TipPretplateFormFields({
  value,
  onChange,
}: {
  value: TipPretplateFormData;
  onChange: (value: TipPretplateFormData) => void;
}) {
  return (
    <>
      <FormField label="Naziv tipa pretplate">
        <input
          required
          value={value.naziv}
          onChange={(event) => onChange({ ...value, naziv: event.target.value })}
        />
      </FormField>

      <FormField label="Trajanje (dana)">
        <input
          required
          type="number"
          min="1"
          value={value.trajanjeDana}
          onChange={(event) => onChange({ ...value, trajanjeDana: Number(event.target.value) })}
        />
      </FormField>

      <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
    </>
  );
}
