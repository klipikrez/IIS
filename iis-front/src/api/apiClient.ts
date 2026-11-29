// Adresa IIS_API backenda (videti IIS_API/Properties/launchSettings.json -> profil "https")
export const API_BASE_URL = 'https://localhost:7215';

/**
 * Iz neuspešnog odgovora (status 4xx/5xx) izvlači poruku koju možemo da prikažemo korisniku.
 * Backend vraća greške u tri oblika:
 *  1) { "message": "..." }                       -> globalni exception handler (Program.cs)
 *  2) { "Naziv": ["...", "..."], ... }           -> FluentValidation (TypedResults.BadRequest(validationResult.ToDictionary()))
 *  3) { "title": "...", "errors": { ... } }      -> ugrađena ASP.NET validacija (ProblemDetails)
 */
export async function getErrorMessageFromResponse(response: Response): Promise<string> {
  let errorMessage = `HTTP greška! status: ${response.status}`;
  try {
    const data = await response.json();

    if (typeof data?.message === 'string') {
      return data.message;
    }

    const source = data?.errors ?? data;
    const messages = Object.values(source ?? {}).filter(Array.isArray).flat();
    if (messages.length > 0) {
      return messages.join(' ');
    }

    if (typeof data?.title === 'string') {
      errorMessage = data.title;
    }
  } catch {
    // telo odgovora nije JSON - ostaje podrazumevana poruka
  }
  return errorMessage;
}

/**
 * Zajednička funkcija koju koriste svi servisi.
 *  - šalje zahtev na backend
 *  - ako status nije 2xx baca Error sa porukom sa backenda
 *  - ako backend ne vrati telo (204 No Content kada kontroler vrati null, ili DELETE) vraća null
 */
export async function request<T>(path: string, method: string = 'GET', body?: unknown): Promise<T> {
  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      method,
      headers: {
        'Content-Type': 'application/json',
      },
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch {
    // fetch baca izuzetak samo kada uopšte nema odgovora (server nije pokrenut, CORS, sertifikat...)
    throw new Error(`Nije moguće povezati se sa serverom (${API_BASE_URL}). Da li je IIS_API pokrenut?`);
  }

  if (!response.ok) {
    throw new Error(await getErrorMessageFromResponse(response));
  }

  const text = await response.text();
  return (text ? JSON.parse(text) : null) as T;
}
