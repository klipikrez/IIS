
import type { FormEvent, ReactNode } from 'react';
import { X } from 'lucide-react';
import type { LinijaDto, StanicaDto, VrstaLinijeDto, KategorijaPutnikaDto, TipPretplateDto, ValutaDto } from '../../model';
import type {
  DepartureFormData,
  EntityType,
  LineFormData,
  PromotionFormData,
  StationFormData,
  KategorijaPutnikaFormData,
  TipPretplateFormData,
  ValutaFormData,
  CenovnikFormData,
} from './formTypes';

import { StationFormFields } from './StationFormFields';
import { LineFormFields } from './LineFormFields';
import { DepartureFormFields } from './DepartureFormFields';
import { PromotionFormFields } from './PromotionFormFields';
import { KategorijaPutnikaFormFields } from './KategorijaPutnikaFormFields';
import { TipPretplateFormFields } from './TipPretplateFormFields';
import { ValutaFormFields } from './ValutaFormFields';
import { CenovnikFormFields } from './CenovnikFormFields';

interface EntityModalProps {
  type: EntityType;
  editing: boolean;
  busy: boolean;
  error: string;
  stations: StanicaDto[];
  lines: LinijaDto[];
  lineTypes: VrstaLinijeDto[];

  kategorije: KategorijaPutnikaDto[];
  tipoviPretplate: TipPretplateDto[];
  valute: ValutaDto[];

  stationValue: StationFormData;
  lineValue: LineFormData;
  departureValue: DepartureFormData;
  promotionValue: PromotionFormData;
  kategorijaPutnikaValue: KategorijaPutnikaFormData;
  tipPretplateValue: TipPretplateFormData;
  valutaValue: ValutaFormData;
  cenovnikValue: CenovnikFormData;

  onStationChange: (value: StationFormData) => void;
  onLineChange: (value: LineFormData) => void;
  onDepartureChange: (value: DepartureFormData) => void;
  onPromotionChange: (value: PromotionFormData) => void;
  onKategorijaPutnikaChange: (value: KategorijaPutnikaFormData) => void;
  onTipPretplateChange: (value: TipPretplateFormData) => void;
  onValutaChange: (value: ValutaFormData) => void;
  onCenovnikChange: (value: CenovnikFormData) => void;

  onSubmit: (event: FormEvent) => void;
  onClose: () => void;
}

const titles: Record<EntityType, string> = {
  stanica: 'stanicu',
  linija: 'liniju',
  polazak: 'polazak',
  promocija: 'promociju',
  kategorijaPutnika: 'kategoriju putnika',
  tipPretplate: 'tip pretplate',
  valuta: 'valutu',
  cenovnik: 'stavku cenovnika',
};

export function EntityModal(props: EntityModalProps) {
  const { type, editing, busy, error, onSubmit, onClose } = props;
  let fields: ReactNode;

  switch (type) {
    case 'stanica':
      fields = <StationFormFields value={props.stationValue} onChange={props.onStationChange} />;
      break;

    case 'linija':
      fields = <LineFormFields value={props.lineValue} stations={props.stations} lineTypes={props.lineTypes} onChange={props.onLineChange} />;
      break;

    case 'polazak':
      fields = <DepartureFormFields value={props.departureValue} lines={props.lines} onChange={props.onDepartureChange} />;
      break;

    case 'promocija':
      fields = <PromotionFormFields value={props.promotionValue} lines={props.lines} onChange={props.onPromotionChange} />;
      break;

    case 'kategorijaPutnika':
      fields = <KategorijaPutnikaFormFields value={props.kategorijaPutnikaValue} onChange={props.onKategorijaPutnikaChange} />;
      break;

    case 'tipPretplate':
      fields = <TipPretplateFormFields value={props.tipPretplateValue} onChange={props.onTipPretplateChange} />;
      break;

    case 'valuta':
      fields = <ValutaFormFields value={props.valutaValue} onChange={props.onValutaChange} />;
      break;

    case 'cenovnik':
      fields = (
        <CenovnikFormFields
          value={props.cenovnikValue}
          lines={props.lines}
          kategorije={props.kategorije}
          tipoviPretplate={props.tipoviPretplate}
          valute={props.valute}
          onChange={props.onCenovnikChange}
        />
      );
      break;
  }

  return (
    <div className="modal-backdrop" onMouseDown={(event) => {
      if (event.target === event.currentTarget) onClose();
    }}>
      <form className="modal" onSubmit={onSubmit}>
        <div className="modal-head">
          <div>
            <span className="eyebrow">ŠIFARNIK / {editing ? 'IZMENA' : 'NOVI ZAPIS'}</span>
            <h2>{editing ? 'Izmena podataka' : `Dodaj ${titles[type]}`}</h2>
          </div>
          <button type="button" className="icon-btn" onClick={onClose} aria-label="Zatvori">
            <X size={18} />
          </button>
        </div>

        {fields}
        {error && <div className="inline-error">{error}</div>}

        <div className="modal-actions">
          <button type="button" className="outline-btn" onClick={onClose}>Odustani</button>
          <button className="primary-btn" disabled={busy}>
            {busy ? 'Čuvanje…' : 'Sačuvaj podatke'}
          </button>
        </div>
      </form>
    </div>
  );
}
