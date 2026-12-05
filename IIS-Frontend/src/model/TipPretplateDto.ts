import type { Status } from './StanicaDto';

export interface TipPretplateDto {
  id: number;
  naziv: string;
  trajanjeDana: number;
  status: Status;
}

export interface CreateTipPretplateDto {
  naziv: string;
  trajanjeDana: number;
  status: Status;
}

export type UpdateTipPretplateDto = CreateTipPretplateDto;