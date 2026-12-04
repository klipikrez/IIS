import { ApiError, request } from './apiClient';
import type {
  CreateRezervacijaDto,
  MojaKartaDto,
  RezervacijaCenaDto,
  RezervacijaKreiranaDto,
  UpdateRezervacijaDto,
} from '../model/RezervacijaDto';

export const rezervacijaService = {
  /** Vraća važeće cene i promocije za polazak. */
  getPrices: (polazakId: number) =>
    request<RezervacijaCenaDto>(`/api/Rezervacija/${polazakId}/cene`),

  /** Kreira rezervaciju uz cenu i popust koje backend ponovo proverava. */
  create: (data: CreateRezervacijaDto) =>
    request<RezervacijaKreiranaDto>('/api/Rezervacija', 'POST', data),

  /** Menja podatke putnika i mesta dok je rezervacija još u obradi. */
  update: (id: number, data: UpdateRezervacijaDto) =>
    request<{ ukupnaCena: number | null }>(`/api/Rezervacija/${id}`, 'PUT', data),

  /** Backend trenutno vraća jednu rezervaciju; 404 znači da nema rezultata. */
  getByEmail: async (email: string): Promise<MojaKartaDto[]> => {
    try {
      const reservation = await request<MojaKartaDto>(
        `/api/Rezervacija/${encodeURIComponent(email.trim().toLowerCase())}`,
      );
      return [reservation];
    } catch (error) {
      if (error instanceof ApiError && error.status === 404) return [];
      throw error;
    }
  },
};
