import type { Status } from './StanicaDto';
export interface StajalisteDto { stanicaId: number; redosled: number }
export interface LinijaDto { id: number; naziv: string; opis: string | null; rokIzmene: number; polaznaStanicaId: number; dolaznaStanicaId: number; vrstaLinijeId: number; status: Status; stajalista: StajalisteDto[] }
export interface CreateLinijaDto extends Omit<LinijaDto, 'id'> {}
export type UpdateLinijaDto = CreateLinijaDto;
export interface VrstaLinijeDto { id: number; naziv: string; opis: string | null; status: Status }
