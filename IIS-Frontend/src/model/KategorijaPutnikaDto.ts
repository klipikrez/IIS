import type { Status } from './StanicaDto';

export interface KategorijaPutnikaDto {
  id: number;
  naziv: string;
  minimalneGodine: number | null;
  maksimalneGodine: number | null;
  status: Status;
}

export interface CreateKategorijaPutnikaDto {
  naziv: string;
  minimalneGodine: number | null;
  maksimalneGodine: number | null;
  status: Status;
}

export type UpdateKategorijaPutnikaDto = CreateKategorijaPutnikaDto;