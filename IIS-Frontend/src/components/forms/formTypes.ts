import type { Status } from '../../model';

export type EntityType =
  | 'stanica'
  | 'linija'
  | 'polazak'
  | 'promocija'
  | 'kategorijaPutnika'
  | 'tipPretplate'
  | 'valuta'
  | 'cenovnik';

export interface StationFormData {
  naziv: string;
  naselje: string;
  status: Status;
}

export interface LineFormData {
  naziv: string;
  opis: string;
  rokIzmene: number;
  polaznaStanicaId: number;
  dolaznaStanicaId: number;
  vrstaLinijeId: number;
  status: Status;
  stajalista: { stanicaId: number; redosled: number }[];
}

export interface DepartureFormData {
  status: Status;
  vremePolaska: string;
  vremeDolaska: string;
  linijaId: number;
}

export interface PromotionFormData {
  naziv: string;
  opis: string;
  procenatPopusta: number;
  datumOd: string;
  datumDo: string;
  status: Status;
  linijaIds: number[];
}

export interface KategorijaPutnikaFormData {
  naziv: string;
  minimalneGodine: number | null;
  maksimalneGodine: number | null;
  status: Status;
}

export interface TipPretplateFormData {
  naziv: string;
  trajanjeDana: number;
  status: Status;
}

export interface ValutaFormData {
  naziv: string;
  oznaka: string;
  status: Status;
}

export interface CenovnikFormData {
  linijaId: number;
  kategorijaPutnikaId: number;
  tipPretplateId: number | null;
  valutaId: number;
  cena: number;
  datumVazenjaOd: string;
  datumVazenjaDo: string | null;
  status: Status;
}
