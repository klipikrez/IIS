export type Status = 'U obradi' | 'Aktivan' | 'Pasivan';
export interface StanicaDto { id: number; naziv: string; naselje: string | null; status: Status }
export interface CreateStanicaDto { naziv: string; naselje: string | null; status: Status }
export type UpdateStanicaDto = CreateStanicaDto;
