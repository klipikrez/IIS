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
  kodRezervacije: string;
  status: string;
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
  cenaZaPrikaz: number;
  valutaZaPrikaz: string;
  valutaOznaka: string | null;
  nazivPromocije: string | null;
  polazakId: number;
  vremePolaska: string;
  vremeDolaska: string;
  nazivLinije: string;
  mesta: string;
}

export type RezervacijaReadDto = Pick<MojaKartaDto, 'kodRezervacije' | 'status'> &
  Partial<Omit<MojaKartaDto, 'kodRezervacije' | 'status'>>;

/** Podaci prikazani nakon slanja zahteva i kasnije provere po kodu. */
export interface RezervacijaPotvrdaDto extends CreateRezervacijaDto, RezervacijaKreiranaDto {
  id?: number;
  datumKreiranja?: string;
  brojPutnika?: number;
  ukupnaCena?: number | null;
  valutaOznaka?: string | null;
  nazivPromocije?: string | null;
  procenatPopusta?: number;
  mesta?: string;
}
