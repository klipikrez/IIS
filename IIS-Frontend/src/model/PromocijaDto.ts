import type { Status } from './StanicaDto';
export interface PromocijaDto { id: number; naziv: string; opis: string | null; procenatPopusta: number; datumOd: string; datumDo: string; status: Status; linijaIds: number[] }
export interface CreatePromocijaDto extends Omit<PromocijaDto, 'id'> {}
export type UpdatePromocijaDto = CreatePromocijaDto;
