export interface PrijavaCreationErrorDto {
  id: number;
  datumKreiranja: string;
  sifra: string | null;
  email: string | null;
  errorMessage: string | null;
}
