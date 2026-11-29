import type { PredavacForGetPredavanjeDetailsDTO } from './PredavacDto';

// Odgovara enumu IIS_API.Domain.TipPredavanja (backend ga prima kao broj, a vraća kao tekst)
export type TipPredavanja = 0 | 1 | 2;

export const tipoviPredavanja: { value: TipPredavanja; naziv: string }[] = [
  { value: 0, naziv: 'Otvoreno' },
  { value: 1, naziv: 'Zatvoreno' },
  { value: 2, naziv: 'Radionica' },
];

export interface CreatePredavanjeDTO {
  tema: string;
  tipPredavanja: TipPredavanja;
  vremePocetka: string;
  trajanjeUMinutima: number;
  danID: number;
  predavacIDs: number[];
}

export interface UpdatePredavanjeDTO {
  tema: string;
  tipPredavanja: TipPredavanja;
  vremePocetka: string;
  trajanjeUMinutima: number;
  danID: number;
  predavacIDs: number[];
}

export interface GetPredavanjeDTO {
  id: number;
  tema: string;
  tipPredavanja: string;
  vremePocetka: string;
  trajanjeUMinutima: number;
  danID: number;
}

export interface DanForGetPredavanjeDetailsDTO {
  id: number;
  datum: string;
  naziv: string;
  opis: string;
  cena: number;
  kapacitet: number;
}

export interface GetPredavanjeDetailsDTO {
  tema: string;
  tipPredavanja: string;
  vremePocetka: string;
  trajanjeUMinutima: number;
  dan: DanForGetPredavanjeDetailsDTO;
  predavacs?: PredavacForGetPredavanjeDetailsDTO[];
}
