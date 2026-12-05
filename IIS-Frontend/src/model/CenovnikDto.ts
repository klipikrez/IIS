import type { Status } from './StanicaDto';

export interface CenovnikDto {
  id: number;
  linijaId: number;
  kategorijaPutnikaId: number;
  tipPretplateId: number | null;
  valutaId: number;
  cena: number;
  datumVazenjaOd: string;
  datumVazenjaDo: string | null;
  status: Status;
}

export interface CreateCenovnikDto {
  linijaId: number;
  kategorijaPutnikaId: number;
  tipPretplateId: number | null;
  valutaId: number;
  cena: number;
  datumVazenjaOd: string;
  datumVazenjaDo: string | null;
  status: Status;
}

export type UpdateCenovnikDto = CreateCenovnikDto;