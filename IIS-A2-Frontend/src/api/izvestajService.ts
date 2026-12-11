import type { ProdajaPretplatnihKarataPoDanimaDto } from '../model/ProdajaPretplatnihKarataPoDanimaDto';
import type { RezervacijePoDanimaDto } from '../model/RezervacijePoDanimaDto';

const API_URL = 'https://localhost:7185/api/Izvestaj';

async function getIzvestaj<T>(
  endpoint: string,
  datumOd?: string,
  datumDo?: string
): Promise<T[]> {
  const params = new URLSearchParams();

  if (datumOd) {
    params.append('datumOd', datumOd);
  }

  if (datumDo) {
    params.append('datumDo', datumDo);
  }

  const query = params.toString();
  const url = `${API_URL}/${endpoint}${query ? `?${query}` : ''}`;
  const response = await fetch(url);

  if (!response.ok) {
    throw new Error(
      `Greška pri učitavanju izveštaja (${response.status}).`
    );
  }

  return await response.json();
}

export const izvestajService = {
  async getPretplatneKartePoDanima(
    datumOd?: string,
    datumDo?: string
  ): Promise<ProdajaPretplatnihKarataPoDanimaDto[]> {
    return getIzvestaj(
      'pretplatne-karte-po-danima',
      datumOd,
      datumDo
    );
  },

  async getRezervacijePoDanima(
    datumOd?: string,
    datumDo?: string
  ): Promise<RezervacijePoDanimaDto[]> {
    return getIzvestaj('rezervacije-po-danima', datumOd, datumDo);
  },
};