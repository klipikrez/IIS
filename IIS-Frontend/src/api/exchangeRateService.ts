import { request } from './apiClient';

export interface ExchangeRateDto {
  base: string;
  quote: string;
  rate: number;
  date: string;
}

export const exchangeRateService = {
  getRate: (from: string, to: string) => {
    const query = new URLSearchParams({ from, to });
    return request<ExchangeRateDto>(`/api/ExchangeRate/rate?${query.toString()}`);
  },
};
