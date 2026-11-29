import { request } from './apiClient';
import type {
  CreatePrijavaDTO,
  GetPrijavaDTO,
  CreatePrijavaResponseMessage,
  PonistiPrijavuDTO,
} from '../model/PrijavaDto';
import type { PrijavaCreationErrorDto } from '../model/PrijavaCreationErrorDto';

function emailISifra(email: string, sifra: string) {
  return new URLSearchParams({ email, sifra }).toString();
}

export class PrijavaService {
  /** GET api/Prijava?email=..&sifra=.. - null ako prijava (još) ne postoji */
  get(email: string, sifra: string): Promise<GetPrijavaDTO | null> {
    return request<GetPrijavaDTO | null>(`/api/Prijava?${emailISifra(email, sifra)}`);
  }

  /**
   * POST api/Prijava/Create
   * Backend NE kreira prijavu odmah - zahtev šalje na Redis kanal "prijava_create_queue"
   * i odmah vraća 202 Accepted sa email-om i šifrom. Prijavu kasnije upisuje PrijavaQueueConsumer.
   */
  create(data: CreatePrijavaDTO): Promise<CreatePrijavaResponseMessage> {
    return request<CreatePrijavaResponseMessage>('/api/Prijava/Create', 'POST', data);
  }

  /** POST api/Prijava/Ponisti - backend šalje događaj "PrijavaCancelled" na Redis kanal "prijava_events" */
  async cancel(data: PonistiPrijavuDTO): Promise<void> {
    await request<null>('/api/Prijava/Ponisti', 'POST', data);
  }

  /** GET api/Prijava/error?email=..&sifra=.. - razlog zašto obrada zahteva nije uspela (ili null) */
  getError(email: string, sifra: string): Promise<PrijavaCreationErrorDto | null> {
    return request<PrijavaCreationErrorDto | null>(`/api/Prijava/error?${emailISifra(email, sifra)}`);
  }
}

export const prijavaService = new PrijavaService();
