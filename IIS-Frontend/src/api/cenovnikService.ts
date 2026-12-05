import { request } from './apiClient';
import type {
  CenovnikDto,
  CreateCenovnikDto,
} from '../model/CenovnikDto';

const endpoint = '/api/Cenovnik';

export const cenovnikService = {
  getAll: () => request<CenovnikDto[]>(endpoint),

  create: (data: CreateCenovnikDto) =>
    request<CenovnikDto>(endpoint, 'POST', data),

  update: (id: number, data: CreateCenovnikDto) =>
    request<CenovnikDto>(`${endpoint}/${id}`, 'PUT', data),

  updateStatus: (id: number, status: CenovnikDto['status']) =>
    request<void>(`${endpoint}/${id}/status`, 'PATCH', { status }),
};