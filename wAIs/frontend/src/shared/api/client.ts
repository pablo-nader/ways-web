const baseUrl = import.meta.env.VITE_API_URL ?? '';

/**
 * Thin fetch wrapper. Will be replaced by an OpenAPI-generated client
 * once the backend exposes its schema.
 */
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
