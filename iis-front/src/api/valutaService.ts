import { request } from './apiClient';
import type { ValutaDto } from '../model/ValutaDto';

export class ValutaService {
  /** GET api/Valuta */
  getAll(): Promise<ValutaDto[]> {
    return request<ValutaDto[]>('/api/Valuta');
  }
}

export const valutaService = new ValutaService();
