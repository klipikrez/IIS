import { request } from './apiClient';
import type {
  KategorijaPutnikaDto,
  CreateKategorijaPutnikaDto,
} from '../model/KategorijaPutnikaDto';

const endpoint = '/api/KategorijaPutnika';

export const kategorijaPutnikaService = {
  getAll: () => request<KategorijaPutnikaDto[]>(endpoint),

  create: (data: CreateKategorijaPutnikaDto) =>
    request<KategorijaPutnikaDto>(endpoint, 'POST', data),

  update: (id: number, data: CreateKategorijaPutnikaDto) =>
    request<KategorijaPutnikaDto>(`${endpoint}/${id}`, 'PUT', data),

   updateStatus: (id: number, status: KategorijaPutnikaDto['status']) =>
    request<void>(`${endpoint}/${id}/status`, 'PATCH', { status }),
};