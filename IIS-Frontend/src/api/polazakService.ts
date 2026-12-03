import { request } from './apiClient';
import type { PolazakDto, CreatePolazakDto } from '../model/PolazakDto';
const endpoint = '/api/Polazak';
export const polazakService = {
  getAll: () => request<PolazakDto[]>(endpoint),
  search: (query: URLSearchParams) => request<PolazakDto[]>(`${endpoint}/search?${query.toString()}`),
  create: (data: CreatePolazakDto) => request<PolazakDto>(endpoint, 'POST', data),
  update: (id: number, data: CreatePolazakDto) => request<PolazakDto>(`${endpoint}/${id}`, 'PUT', data),
  delete: (id: number) => request<void>(`${endpoint}/${id}`, 'DELETE'),
};
