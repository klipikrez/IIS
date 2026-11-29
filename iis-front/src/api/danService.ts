import { request } from './apiClient';
import type { CreateDanDto, UpdateDanDto, GetDanDto } from '../model/DanDto';

export class DanService {
  /** GET api/Dan */
  getAll(): Promise<GetDanDto[]> {
    return request<GetDanDto[]>('/api/Dan');
  }

  /** GET api/Dan/{id} - vraća null ako dan ne postoji (backend vraća 204) */
  getById(id: number): Promise<GetDanDto | null> {
    return request<GetDanDto | null>(`/api/Dan/${id}`);
  }

  /** POST api/Dan */
  create(data: CreateDanDto): Promise<GetDanDto> {
    return request<GetDanDto>('/api/Dan', 'POST', data);
  }

  /** PUT api/Dan/{id} */
  update(id: number, data: UpdateDanDto): Promise<GetDanDto> {
    return request<GetDanDto>(`/api/Dan/${id}`, 'PUT', data);
  }

  /** DELETE api/Dan/{id} */
  async delete(id: number): Promise<void> {
    await request<null>(`/api/Dan/${id}`, 'DELETE');
  }
}

export const danService = new DanService();
