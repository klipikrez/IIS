export interface CreatePrijavaDTO {
  ime: string;
  prezime: string;
  email: string;
  adresa?: string;
  brojTelefona?: string;
  valutaID: number;
  drzavaID: number;
  promoKod?: string;
  danIDs: number[];
}

export interface CreatePrijavaResponseMessage {
  sifra: string;
  email: string;
}

export interface PonistiPrijavuDTO {
  email: string;
  sifra: string;
}

export interface DanForGetPrijavaDTO {
  id: number;
  datum: string;
  naziv: string;
  opis: string;
}

export interface GetPrijavaDTO {
  sifra: string;
  ime: string;
  prezime: string;
  email: string;
  adresa: string | null;
  brojTelefona: string | null;
  valuta: string;
  drzava: string;
  kreiranPromoKod: string;
  iskoriscenPromoKod: string | null;
  ukupnaCena: number;
  dans?: DanForGetPrijavaDTO[];
}
