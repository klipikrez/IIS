import { Plus, X } from 'lucide-react';
import type { StanicaDto, VrstaLinijeDto } from '../../model';
import type { LineFormData } from './formTypes';
import { FormField } from '../ui/FormField';
import { StatusField } from './StatusField';

interface LineFormFieldsProps {
  value: LineFormData;
  stations: StanicaDto[];
  lineTypes: VrstaLinijeDto[];
  onChange: (value: LineFormData) => void;
}

export function LineFormFields({ value, stations, lineTypes, onChange }: LineFormFieldsProps) {
  const activeStations = stations.filter((station) => station.status === 'Aktivan');
  const updateStop = (index: number, stationId: number) => onChange({
    ...value,
    stajalista: value.stajalista.map((stop, stopIndex) => stopIndex === index ? { ...stop, stanicaId: stationId } : stop),
  });

  return (
    <>
      <FormField label="Naziv linije"><input required value={value.naziv} onChange={(event) => onChange({ ...value, naziv: event.target.value })} /></FormField>
      <FormField label="Opis"><textarea value={value.opis} onChange={(event) => onChange({ ...value, opis: event.target.value })} /></FormField>
      <div className="form-row">
        <FormField label="Polazna stanica">
          <select required value={value.polaznaStanicaId} onChange={(event) => onChange({ ...value, polaznaStanicaId: Number(event.target.value) })}>
            <option value={0}>Izaberite</option>{activeStations.map((station) => <option key={station.id} value={station.id}>{station.naziv}</option>)}
          </select>
        </FormField>
        <FormField label="Dolazna stanica">
          <select required value={value.dolaznaStanicaId} onChange={(event) => onChange({ ...value, dolaznaStanicaId: Number(event.target.value) })}>
            <option value={0}>Izaberite</option>{activeStations.map((station) => <option key={station.id} value={station.id}>{station.naziv}</option>)}
          </select>
        </FormField>
      </div>
      <div className="form-row">
        <FormField label="Vrsta linije">
          <select required value={value.vrstaLinijeId} onChange={(event) => onChange({ ...value, vrstaLinijeId: Number(event.target.value) })}>
            <option value={0}>Izaberite vrstu</option>{lineTypes.filter((type) => type.status === 'Aktivan').map((type) => <option key={type.id} value={type.id}>{type.naziv}</option>)}
          </select>
        </FormField>
        <FormField label="Rok izmene (min)"><input type="number" min="0" value={value.rokIzmene} onChange={(event) => onChange({ ...value, rokIzmene: Number(event.target.value) })} /></FormField>
      </div>
      <FormField label="Stajališta — redosled na liniji">
        <div className="stop-builder">
          {value.stajalista.map((stop, index) => (
            <div className="stop-row" key={`${index}-${stop.redosled}`}>
              <span>{index + 1}</span>
              <select value={stop.stanicaId} onChange={(event) => updateStop(index, Number(event.target.value))}>
                <option value={0}>Izaberite stanicu</option>{activeStations.map((station) => <option key={station.id} value={station.id}>{station.naziv}</option>)}
              </select>
              <button type="button" className="icon-btn" aria-label="Ukloni stajalište" onClick={() => onChange({ ...value, stajalista: value.stajalista.filter((_, stopIndex) => stopIndex !== index) })}><X size={15} /></button>
            </div>
          ))}
          <button type="button" className="add-stop" onClick={() => onChange({ ...value, stajalista: [...value.stajalista, { stanicaId: 0, redosled: value.stajalista.length + 1 }] })}><Plus size={14} /> Dodaj stajalište</button>
        </div>
      </FormField>
      <StatusField value={value.status} onChange={(status) => onChange({ ...value, status })} />
    </>
  );
}
