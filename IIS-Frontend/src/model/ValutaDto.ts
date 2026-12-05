import type { Status } from './StanicaDto';

export interface ValutaDto {
  id: number;
  naziv: string;
  oznaka: string;
  status: Status;
}

export interface CreateValutaDto {
  naziv: string;
  oznaka: string;
  status: Status;
}

export type UpdateValutaDto = CreateValutaDto;