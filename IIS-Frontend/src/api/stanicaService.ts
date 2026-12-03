import { request } from './apiClient';
import type { StanicaDto, CreateStanicaDto } from '../model/StanicaDto';
const endpoint = '/api/Stanica';
export const stanicaService = {
  getAll: () => request<StanicaDto[]>(endpoint),
  create: (data: CreateStanicaDto) => request<StanicaDto>(endpoint, 'POST', data),
  update: (id: number, data: CreateStanicaDto) => request<StanicaDto>(`${endpoint}/${id}`, 'PUT', data),
  delete: (id: number) => request<void>(`${endpoint}/${id}`, 'DELETE'),
};
