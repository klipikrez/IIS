import { request } from './apiClient';
import type {
  CreatePredavanjeDTO,
  UpdatePredavanjeDTO,
  GetPredavanjeDTO,
  GetPredavanjeDetailsDTO,
} from '../model/PredavanjeDto';

export class PredavanjeService {
  /** GET api/Predavanje */
  getAll(): Promise<GetPredavanjeDTO[]> {
    return request<GetPredavanjeDTO[]>('/api/Predavanje');
  }

  /** GET api/Predavanje/{id} - vraća null ako predavanje ne postoji (backend vraća 204) */
  getById(id: number): Promise<GetPredavanjeDetailsDTO | null> {
    return request<GetPredavanjeDetailsDTO | null>(`/api/Predavanje/${id}`);
  }

  /** POST api/Predavanje */
  create(data: CreatePredavanjeDTO): Promise<GetPredavanjeDTO> {
    return request<GetPredavanjeDTO>('/api/Predavanje', 'POST', data);
  }

  /** PUT api/Predavanje/{id} */
  update(id: number, data: UpdatePredavanjeDTO): Promise<GetPredavanjeDTO> {
    return request<GetPredavanjeDTO>(`/api/Predavanje/${id}`, 'PUT', data);
  }

  /** DELETE api/Predavanje/{id} */
  async delete(id: number): Promise<void> {
    await request<null>(`/api/Predavanje/${id}`, 'DELETE');
  }
}

export const predavanjeService = new PredavanjeService();
