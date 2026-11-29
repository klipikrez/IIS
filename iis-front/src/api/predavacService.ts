import { request } from './apiClient';
import type { CreatePredavacDTO, GetPredavacDTO, UpdatePredavacDTO } from '../model/PredavacDto';

export class PredavacService {
  /** GET api/Predavac */
  getAll(): Promise<GetPredavacDTO[]> {
    return request<GetPredavacDTO[]>('/api/Predavac');
  }

  /** GET api/Predavac/{id} - vraća null ako predavač ne postoji (backend vraća 204) */
  getById(id: number): Promise<GetPredavacDTO | null> {
    return request<GetPredavacDTO | null>(`/api/Predavac/${id}`);
  }

  /** POST api/Predavac */
  create(data: CreatePredavacDTO): Promise<GetPredavacDTO> {
    return request<GetPredavacDTO>('/api/Predavac', 'POST', data);
  }

  /** PUT api/Predavac/{id} */
  update(id: number, data: UpdatePredavacDTO): Promise<GetPredavacDTO> {
    return request<GetPredavacDTO>(`/api/Predavac/${id}`, 'PUT', data);
  }

  /** DELETE api/Predavac/{id} */
  async delete(id: number): Promise<void> {
    await request<null>(`/api/Predavac/${id}`, 'DELETE');
  }
}

export const predavacService = new PredavacService();
