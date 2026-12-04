export interface CreateRezervacijaDto {
  polazakId: number;
  imePutnika: string;
  prezimePutnika: string;
  email: string;
  mestoIds: number[];
  cenovnikId: number;
  promocijaId?: number | null;
}

export type UpdateRezervacijaDto = Omit<CreateRezervacijaDto, 'polazakId' | 'cenovnikId' | 'promocijaId'>;

export interface RezervacijaCenaDto {
  cenovnici: OpcijaCenovnikaDto[];
  popusti: PopustRezervacijeDto[];
}

export interface OpcijaCenovnikaDto {
  cenovnikId: number;
  kategorijaPutnikaId: number;
  kategorijaPutnika: string;
  cena: number;
  valutaOznaka: string;
}

export interface PopustRezervacijeDto {
  id: number;
  naziv: string;
  opis: string | null;
  procenatPopusta: number;
}

export interface RezervacijaKreiranaDto {
  ukupnaCena: number;
  valutaOznaka: string;
  nazivPromocije: string | null;
  procenatPopusta: number;
}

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
  valutaOznaka: string | null;
  nazivPromocije: string | null;
  polazakId: number;
  vremePolaska: string;
  vremeDolaska: string;
  nazivLinije: string;
  mesta: string;
}

/** Podaci prikazani nakon što backend potvrdi obračun rezervacije. */
export type RezervacijaPotvrdaDto = CreateRezervacijaDto & RezervacijaKreiranaDto;
