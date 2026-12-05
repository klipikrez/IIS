import { request } from './apiClient';
import type {
  ValutaDto,
  CreateValutaDto,
} from '../model/ValutaDto';

const endpoint = '/api/Valuta';

export const valutaService = {
  getAll: () => request<ValutaDto[]>(endpoint),

  create: (data: CreateValutaDto) =>
    request<ValutaDto>(endpoint, 'POST', data),

  update: (id: number, data: CreateValutaDto) =>
    request<ValutaDto>(`${endpoint}/${id}`, 'PUT', data),

  updateStatus: (id: number, status: ValutaDto['status']) =>
    request<void>(`${endpoint}/${id}/status`, 'PATCH', { status }),
};