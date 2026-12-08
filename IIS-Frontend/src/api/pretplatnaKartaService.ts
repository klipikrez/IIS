import { request } from './apiClient';

import type {
  KreirajPretplatnuKartuDto,
  PretplatnaKartaCenaDto,
  PretplatnaKartaDto,
} from '../model/PretplatnaKartaDto';

export const pretplatnaKartaService = {
  getPrice: (
    linijaId: number,
    tipPretplateId: number,
    kategorijaPutnikaId: number,
    datumRodjenja: string
  ) =>
    request<PretplatnaKartaCenaDto>(
      `/api/PretplatnaKarta/cena?linijaId=${linijaId}` +
      `&tipPretplateId=${tipPretplateId}` +
      `&kategorijaPutnikaId=${kategorijaPutnikaId}` +
      `&datumRodjenja=${encodeURIComponent(datumRodjenja)}`
    ),

  create: (data: KreirajPretplatnuKartuDto) =>
    request<PretplatnaKartaDto>(
      '/api/PretplatnaKarta',
      'POST',
      data
    ),

  getByEmail: (email: string) =>
    request<PretplatnaKartaDto[]>(
      `/api/PretplatnaKarta/email/${encodeURIComponent(
        email.trim().toLowerCase()
      )}`
    ),
};