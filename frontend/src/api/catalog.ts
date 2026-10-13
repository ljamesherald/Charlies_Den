import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { ApiError, apiFetch, toQueryString } from "./client";
import type { Category, PagedResult, PlantDetail, PlantQuery, PlantSummary } from "./types";

// Query keys identify cached data. Keeping them in one object avoids typos and
// makes invalidation easy later (e.g. after an admin edits a plant in Exercise 6).
export const catalogKeys = {
  categories: ["categories"] as const,
  plants: (query: PlantQuery) => ["plants", query] as const,
  plant: (slug: string) => ["plant", slug] as const,
};

export const getCategories = () => apiFetch<Category[]>("/api/categories");

export const searchPlants = (query: PlantQuery) =>
  apiFetch<PagedResult<PlantSummary>>(`/api/plants${toQueryString(query)}`);

export const getPlant = (slug: string) =>
  apiFetch<PlantDetail>(`/api/plants/${encodeURIComponent(slug)}`);

export function useCategories() {
  return useQuery({
    queryKey: catalogKeys.categories,
    queryFn: getCategories,
    staleTime: 5 * 60_000, // categories rarely change
  });
}

export function usePlants(query: PlantQuery) {
  return useQuery({
    queryKey: catalogKeys.plants(query),
    queryFn: () => searchPlants(query),
    // Keep showing the previous page while the next one loads, instead of flashing a spinner.
    placeholderData: keepPreviousData,
  });
}

export function usePlant(slug: string) {
  return useQuery({
    queryKey: catalogKeys.plant(slug),
    queryFn: () => getPlant(slug),
    // A 404 won't fix itself; don't retry it.
    retry: (failureCount, error) => !(error instanceof ApiError && error.isNotFound) && failureCount < 2,
  });
}
