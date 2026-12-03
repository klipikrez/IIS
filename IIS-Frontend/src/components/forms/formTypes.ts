import type { Status } from '../../model';

export type EntityType = 'stanica' | 'linija' | 'polazak' | 'promocija';
export interface StationFormData { naziv: string; naselje: string; status: Status }
export interface LineFormData { naziv: string; opis: string; rokIzmene: number; polaznaStanicaId: number; dolaznaStanicaId: number; vrstaLinijeId: number; status: Status; stajalista: { stanicaId: number; redosled: number }[] }
export interface DepartureFormData { status: Status; vremePolaska: string; vremeDolaska: string; linijaId: number }
export interface PromotionFormData { naziv: string; opis: string; procenatPopusta: number; datumOd: string; datumDo: string; status: Status; linijaIds: number[] }
