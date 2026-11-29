export interface CreateDanDto {
  datum: string;
  naziv: string;
  opis: string;
  cena: number;
  kapacitet: number;
}

export interface UpdateDanDto {
  datum: string;
  naziv: string;
  opis: string;
  cena: number;
  kapacitet: number;
}

export interface GetDanDto {
  id: number;
  datum: string;
  naziv: string;
  opis: string;
  cena: number;
  kapacitet: number;
}
