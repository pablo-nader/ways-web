const baseUrl = import.meta.env.VITE_API_URL ?? '';

/** Minimal fetch wrapper. Returns the parsed JSON body or throws on non-2xx responses. */
export async function apiFetch<T>(
  path: string,
  init?: RequestInit,
): Promise<T> {
  const response = await fetch(`${baseUrl}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...init,
  });

  if (!response.ok) {
    throw new Error(`API ${response.status} ${response.statusText}`);
  }

  return (await response.json()) as T;
}
