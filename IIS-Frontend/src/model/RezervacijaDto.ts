export interface CreateRezervacijaDto {
  polazakId: number;
  imePutnika: string;
  prezimePutnika: string;
  email: string;
  mestoIds: number[];
}

export type UpdateRezervacijaDto = Omit<CreateRezervacijaDto, 'polazakId'>;

/** Podaci koje backend vraća za jednu rezervaciju pronađenu po email adresi. */
export interface MojaKartaDto {
  id: number;
  kodRezervacije: string;
  datumKreiranja: string;
  status: 'Iskoriscena' | 'Aktivna' | 'Istekla' | 'Otkazana' | string;
  imePutnika: string;
  prezimePutnika: string;
  email: string;
  brojPutnika: number;
  ukupnaCena: number | null;
  polazakId: number;
  vremePolaska: string;
  vremeDolaska: string;
  nazivLinije: string;
  mesta: string;
}

/** Lokalni podaci prikazani nakon uspešnog POST-a, koji nema response body. */
export type RezervacijaPotvrdaDto = CreateRezervacijaDto;
