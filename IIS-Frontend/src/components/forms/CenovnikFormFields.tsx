
import type {
  LinijaDto,
  KategorijaPutnikaDto,
  TipPretplateDto,
  ValutaDto,
} from '../../model';
import type { CenovnikFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

interface CenovnikFormFieldsProps {
  value: CenovnikFormData;
  lines: LinijaDto[];
  kategorije: KategorijaPutnikaDto[];
  tipoviPretplate: TipPretplateDto[];
  valute: ValutaDto[];
  onChange: (value: CenovnikFormData) => void;
}

export function CenovnikFormFields({
  value,
  lines,
  kategorije,
  tipoviPretplate,
  valute,
  onChange,
}: CenovnikFormFieldsProps) {
  return (
    <>
      <FormField label="Linija">
        <select
          required
          value={value.linijaId}
          onChange={(event) => onChange({ ...value, linijaId: Number(event.target.value) })}
        >
          <option value={0} disabled>Izaberite liniju</option>
          {lines.filter((line) => line.status === 'Aktivan').map((line) => (
            <option key={line.id} value={line.id}>{line.naziv}</option>
          ))}
        </select>
      </FormField>

      <FormField label="Kategorija putnika">
        <select
          required
          value={value.kategorijaPutnikaId}
          onChange={(event) => onChange({ ...value, kategorijaPutnikaId: Number(event.target.value) })}
        >
          <option value={0} disabled>Izaberite kategoriju</option>
          {kategorije.filter((item) => item.status === 'Aktivan').map((item) => (
            <option key={item.id} value={item.id}>{item.naziv}</option>
          ))}
        </select>
      </FormField>

      <FormField label="Tip pretplate">
        <select
          value={value.tipPretplateId ?? ''}
          onChange={(event) => onChange({
            ...value,
            tipPretplateId: event.target.value === '' ? null : Number(event.target.value),
          })}
        >
          <option value="">Bez pretplate (pojedinačna karta)</option>
          {tipoviPretplate.filter((item) => item.status === 'Aktivan').map((item) => (
            <option key={item.id} value={item.id}>{item.naziv}</option>
          ))}
        </select>
      </FormField>

      <FormField label="Valuta">
        <select
          required
          value={value.valutaId}
          onChange={(event) => onChange({ ...value, valutaId: Number(event.target.value) })}
        >
          <option value={0} disabled>Izaberite valutu</option>
          {valute.filter((item) => item.status === 'Aktivan').map((item) => (
            <option key={item.id} value={item.id}>{item.naziv} ({item.oznaka})</option>
          ))}
        </select>
      </FormField>

      <FormField label="Cena">
        <input
          required
          type="number"
          min="0"
          step="0.01"
          value={value.cena}
          onChange={(event) => onChange({ ...value, cena: Number(event.target.value) })}
        />
      </FormField>

      <FormField label="Datum važenja od">
        <input
          required
          type="date"
          value={value.datumVazenjaOd}
          onChange={(event) => onChange({ ...value, datumVazenjaOd: event.target.value })}
        />
      </FormField>

      <FormField label="Datum važenja do (opciono)">
        <input
          type="date"
          value={value.datumVazenjaDo ?? ''}
          onChange={(event) => onChange({
            ...value,
            datumVazenjaDo: event.target.value || null,
          })}
        />
      </FormField>

      <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
    </>
  );
}
