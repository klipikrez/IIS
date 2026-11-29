export interface CreatePredavacDTO {
  ime: string;
  prezime: string;
}

export interface UpdatePredavacDTO {
  ime: string;
  prezime: string;
}

export interface GetPredavacDTO {
  id: number;
  ime: string;
  prezime: string;
}

export interface PredavacForGetPredavanjeDetailsDTO {
  id: number;
  ime: string;
  prezime: string;
}
