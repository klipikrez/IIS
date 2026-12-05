import { request } from './apiClient';
import type {
  TipPretplateDto,
  CreateTipPretplateDto,
} from '../model/TipPretplateDto';

const endpoint = '/api/TipPretplate';

export const tipPretplateService = {
  getAll: () => request<TipPretplateDto[]>(endpoint),

  create: (data: CreateTipPretplateDto) =>
    request<TipPretplateDto>(endpoint, 'POST', data),

  update: (id: number, data: CreateTipPretplateDto) =>
    request<TipPretplateDto>(`${endpoint}/${id}`, 'PUT', data),

   updateStatus: (id: number, status: TipPretplateDto['status']) =>
    request<void>(`${endpoint}/${id}/status`, 'PATCH', { status }),
};