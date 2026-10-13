import type { PlantQuery, PlantSort } from "../api/types";
import { careLevels, environments, formats, lightLevels } from "../components/FilterPanel";

export const sorts: { value: PlantSort; label: string }[] = [
  { value: "Featured", label: "Rare first" },
  { value: "Name", label: "Name" },
  { value: "PriceLowToHigh", label: "Price, low to high" },
  { value: "PriceHighToLow", label: "Price, high to low" },
  { value: "Newest", label: "Newest" },
];

const oneOf = <T extends string>(allowed: readonly T[], value: string | null): T | undefined =>
  value !== null && (allowed as readonly string[]).includes(value) ? (value as T) : undefined;

/**
 * Filters live in the URL (?category=aquatic-plants&careLevel=Easy) rather than in React state,
 * so a filtered view can be bookmarked or shared and the Back button works.
 * Unknown or malformed values are dropped instead of being sent to the API.
 */
export function parsePlantQuery(params: URLSearchParams): PlantQuery {
  const page = Number(params.get("page"));

  return {
    search: params.get("search") || undefined,
    category: params.get("category") || undefined,
    environment: oneOf(environments, params.get("environment")),
    careLevel: oneOf(careLevels, params.get("careLevel")),
    light: oneOf(lightLevels, params.get("light")),
    format: oneOf(
      formats.map((f) => f.value),
      params.get("format"),
    ),
    inStockOnly: params.get("inStockOnly") === "true" || undefined,
    rareOnly: params.get("rareOnly") === "true" || undefined,
    sort: oneOf(
      sorts.map((s) => s.value),
      params.get("sort"),
    ),
    page: Number.isInteger(page) && page > 1 ? page : undefined,
  };
}

/** The reverse of parsePlantQuery: drops empty values so URLs stay short. */
export function toSearchParams(query: PlantQuery): URLSearchParams {
  const params = new URLSearchParams();
  for (const [key, value] of Object.entries(query)) {
    if (value === undefined || value === null || value === "" || value === false) continue;
    if (key === "page" && value === 1) continue;
    if (key === "sort" && value === "Featured") continue;
    params.set(key, String(value));
  }
  return params;
}
