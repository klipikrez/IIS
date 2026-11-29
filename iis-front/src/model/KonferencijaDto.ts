export interface PredavacForKonferencijaBasicInfoDto {
  id: number;
  ime: string;
  prezime: string;
}

export interface PredavanjeForKonferencijaBasicInfoDto {
  id: number;
  tema: string;
  tipPredavanja: string;
  vremePocetka: string; // ISO 8601 datetime string
  trajanjeUMinutima: number;
  predavaci?: PredavacForKonferencijaBasicInfoDto[];
}

export interface DanKonferencijeBasicInfoDto {
  id: number;
  datum: string; // ISO 8601 date string
  naziv: string;
  opis: string;
  cena: number;
  kapacitet: number;
  predavanja?: PredavanjeForKonferencijaBasicInfoDto[];
}

export interface KonferencijaBasicInfoDto {
  id: number;
  naziv: string;
  opis: string;
  lokacija: string;
  dani?: DanKonferencijeBasicInfoDto[];
}
