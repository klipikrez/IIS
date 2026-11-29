import type { PrijavePoDanu, PrijavePoDrzavi } from '../models';

// Adresa IIS_API_Portal backenda (videti IIS_API_Portal/Properties/launchSettings.json -> profil "https")
const BASE_URL = 'https://localhost:7117';

/**
 * Zajednička obrada odgovora:
 *  - nema odgovora (server ugašen, CORS, sertifikat) -> fetch baca izuzetak
 *  - status nije 2xx -> bacamo Error sa statusom i tekstom greške
 *  - inače parsiramo JSON
 */
async function get<T>(path: string): Promise<T> {
  let res: Response;
  try {
    res = await fetch(`${BASE_URL}${path}`, {
      method: 'GET',
      headers: { Accept: 'application/json' },
    });
  } catch {
    throw new Error(`Nije moguće povezati se sa serverom (${BASE_URL}). Da li je IIS_API_Portal pokrenut?`);
  }

  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(`API greška ${res.status}: ${text || res.statusText}`);
  }
  return res.json() as Promise<T>;
}

/** GET api/Prijave/po-danu */
export function getPrijavePoDanu(): Promise<PrijavePoDanu[]> {
  return get<PrijavePoDanu[]>('/api/Prijave/po-danu');
}

/** GET api/Prijave/po-drzavi */
export function getPrijavePoDrzavi(): Promise<PrijavePoDrzavi[]> {
  return get<PrijavePoDrzavi[]>('/api/Prijave/po-drzavi');
}
