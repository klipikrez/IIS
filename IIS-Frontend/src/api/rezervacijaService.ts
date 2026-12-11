import { ApiError, request } from './apiClient';
import type {
  CreateRezervacijaDto,
  MojaKartaDto,
  RezervacijaCenaDto,
  RezervacijaKreiranaDto,
  RezervacijaReadDto,
  UpdateRezervacijaDto,
} from '../model/RezervacijaDto';

export const rezervacijaService = {
  /** Vraća važeće cene i promocije za polazak. */
  getPrices: (polazakId: number) =>
    request<RezervacijaCenaDto>(`/api/Rezervacija/${polazakId}/cene`),

  /** Šalje zahtev na obradu i vraća kod za kasnije čitanje statusa. */
  create: (data: CreateRezervacijaDto) =>
    request<RezervacijaKreiranaDto>('/api/Rezervacija', 'POST', data),

  /** Čita status i ishod rezervacije preko njenog koda. */
  getByCode: (code: string) =>
    request<RezervacijaReadDto>(`/api/Rezervacija/kod/${encodeURIComponent(code)}`),

  /** Menja podatke putnika i mesta dok je rezervacija još u obradi. */
  update: (id: number, data: UpdateRezervacijaDto) =>
    request<{ ukupnaCena: number | null }>(`/api/Rezervacija/${id}`, 'PUT', data),

  /** Vraća sve rezervacije korisnika; 404 se tretira kao prazan rezultat. */
  getByEmail: async (email: string): Promise<MojaKartaDto[]> => {
    try {
      return await request<MojaKartaDto[]>(
        `/api/Rezervacija/${encodeURIComponent(email.trim().toLowerCase())}`,
      );
    } catch (error) {
      if (error instanceof ApiError && error.status === 404) return [];
      throw error;
    }
  },
};
