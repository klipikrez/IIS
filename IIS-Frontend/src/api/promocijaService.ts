import { request } from './apiClient';
import type { PromocijaDto, CreatePromocijaDto } from '../model/PromocijaDto';
const endpoint = '/api/Promocija';
export const promocijaService = {
  getAll: () => request<PromocijaDto[]>(endpoint),
  create: (data: CreatePromocijaDto) => request<PromocijaDto>(endpoint, 'POST', data),
  update: (id: number, data: CreatePromocijaDto) => request<PromocijaDto>(`${endpoint}/${id}`, 'PUT', data),
  delete: (id: number) => request<void>(`${endpoint}/${id}`, 'DELETE'),
};
