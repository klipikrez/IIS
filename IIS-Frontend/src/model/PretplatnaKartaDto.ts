export interface KreirajPretplatnuKartuDto {
  imePutnika: string;
  prezimePutnika: string;
  userEmail: string;
  datumRodjenja: string;

  linijaId: number;
  tipPretplateId: number;
  kategorijaPutnikaId: number;
}

export interface PretplatnaKartaCenaDto {
  cenovnikId: number;

  osnovnaCena: number;
  procenatPopusta: number;
  iznosPopusta: number;
  cena: number;

  valutaOznaka: string;

  trajanjeDana: number;
  datumPocetka: string;
  datumIsteka: string;
}

export type PretplatnaKartaStatus =
  | 'Aktivna'
  | 'Pasivna'
  | 'Istekla'
  | 'Otkazana';

export interface PretplatnaKartaDto {
  id: number;

  imePutnika: string;
  prezimePutnika: string;
  userEmail: string;

  datumKupovine: string;
  datumPocetka: string;
  datumIsteka: string;

  ukupnaCena: number;
  valutaOznaka: string;
  status: PretplatnaKartaStatus;

  linijaId: number;
  linijaNaziv: string;
  vrstaLinijeNaziv: string;

  tipPretplateId: number;
  tipPretplateNaziv: string;
  trajanjeDana: number;

  kategorijaPutnikaId: number;
  kategorijaPutnikaNaziv: string;

  cenovnikId: number;
}