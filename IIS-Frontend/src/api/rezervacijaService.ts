import { ApiError, request } from './apiClient';
import type { CreateRezervacijaDto, MojaKartaDto } from '../model/RezervacijaDto';

export const rezervacijaService = {
  /** Kreira privremenu rezervaciju za odabrani polazak i mesta. */
  create: (data: CreateRezervacijaDto) =>
    request<void>('/api/Rezervacija', 'POST', data),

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
