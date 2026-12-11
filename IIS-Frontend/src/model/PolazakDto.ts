import type { Status } from './StanicaDto';
export interface PolazakDto {
  id: number;
  status: Status;
  vremePolaska: string;
  vremeDolaska: string;
  linijaId: number;
  nazivLinije?: string;
  polaznaStanicaId?: number;
  dolaznaStanicaId?: number;
  cena?: number | null;
}
export interface CreatePolazakDto { status: Status; vremePolaska: string; vremeDolaska: string; linijaId: number }
export interface UpdatePolazakDto extends CreatePolazakDto { id: number }
