const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? 'https://localhost:7003').replace(/\/$/, '');

export class ApiError extends Error {
  constructor(public readonly status: number, message: string) {
    super(message);
    this.name = 'ApiError';
  }
}

async function readErrorMessage(response: Response): Promise<string> {
  const fallback = `HTTP greška: ${response.status}`;
  try {
    const data = await response.json();
    if (typeof data?.message === 'string') return data.message;
    if (typeof data?.title === 'string') return data.title;
    const errors = data?.errors ?? data;
    if (errors && typeof errors === 'object') {
      const messages = Object.values(errors).flat().filter((value): value is string => typeof value === 'string');
      if (messages.length) return messages.join(' ');
    }
  } catch {
    // Odgovor nije JSON.
  }
  return fallback;
}

/** Zajednički HTTP klijent koji koriste svi API servisi. */
export async function request<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      method,
      headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
      body: body === undefined ? undefined : JSON.stringify(body),
    });
  } catch {
    throw new Error(
      `Nije moguće povezati se sa serverom (${API_BASE_URL}). Proverite backend, HTTPS sertifikat i CORS.`,
    );
  }

  if (!response.ok) throw new ApiError(response.status, await readErrorMessage(response));
  const responseText = await response.text();
  return (responseText ? JSON.parse(responseText) : null) as T;
}
