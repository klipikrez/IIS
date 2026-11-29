import { request } from './apiClient';
import type { DrzavaDto } from '../model/DrzavaDto';

export class DrzavaService {
  /** GET api/Drzava */
  getAll(): Promise<DrzavaDto[]> {
    return request<DrzavaDto[]>('/api/Drzava');
  }
}

export const drzavaService = new DrzavaService();
