import { request } from './apiClient';
import type { KonferencijaBasicInfoDto } from '../model/KonferencijaDto';

export class KonferencijaService {
  /** GET api/Konferencija (backend ovaj odgovor kešira u Redis-u) */
  get(): Promise<KonferencijaBasicInfoDto> {
    return request<KonferencijaBasicInfoDto>('/api/Konferencija');
  }
}

export const konferencijaService = new KonferencijaService();
