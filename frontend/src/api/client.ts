import type { ProblemDetails } from "./types";

/** Thrown for any non-2xx response, carrying the API's problem details. */
export class ApiError extends Error {
  readonly status: number;
  readonly problem: ProblemDetails;

  constructor(status: number, problem: ProblemDetails) {
    super(problem.detail ?? problem.title ?? `Request failed with status ${status}`);
    this.name = "ApiError";
    this.status = status;
    this.problem = problem;
  }

  get isNotFound() {
    return this.status === 404;
  }

  /** Field-level messages from a 400 validation response, keyed by camelCase property name. */
  get fieldErrors(): Record<string, string[]> {
    return this.problem.errors ?? {};
  }
}

/** Turns an object into a query string, skipping empty values: {a: 1, b: undefined} -> "?a=1". */
export function toQueryString(params: object): string {
  const search = new URLSearchParams();
  for (const [key, value] of Object.entries(params)) {
    if (value === undefined || value === null || value === "" || value === false) continue;
    search.set(key, String(value));
  }
  const text = search.toString();
  return text ? `?${text}` : "";
}

/**
 * Thin wrapper over fetch: JSON in, JSON out, errors thrown as ApiError.
 * The base URL is relative, so the same build works behind the Vite dev proxy
 * and behind nginx in Docker.
 */
export async function apiFetch<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(path, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(init?.body ? { "Content-Type": "application/json" } : {}),
      ...init?.headers,
    },
  });

  if (!response.ok) {
    let problem: ProblemDetails = { status: response.status, title: response.statusText };
    try {
      problem = (await response.json()) as ProblemDetails;
    } catch {
      // Not JSON (e.g. a proxy error page); keep the status-only problem.
    }
    throw new ApiError(response.status, problem);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}
