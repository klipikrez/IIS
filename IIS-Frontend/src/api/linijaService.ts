import { request } from './apiClient';
import type { LinijaDto, CreateLinijaDto, VrstaLinijeDto } from '../model/LinijaDto';
const endpoint = '/api/Linija';
export const linijaService = {
  getAll: () => request<LinijaDto[]>(endpoint),
  create: (data: CreateLinijaDto) => request<LinijaDto>(endpoint, 'POST', data),
  update: (id: number, data: CreateLinijaDto) => request<LinijaDto>(`${endpoint}/${id}`, 'PUT', data),
  delete: (id: number) => request<void>(`${endpoint}/${id}`, 'DELETE'),
};
export const vrstaLinijeService = {
  getAll: () => request<VrstaLinijeDto[]>('/api/VrstaLinije'),
};
