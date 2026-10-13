// TypeScript mirrors of the C# DTOs in CharliesDen.Application/Catalog/CatalogDtos.cs.
// Exercise 5 replaces these hand-written types with ones generated from /openapi/v1.json,
// so the two sides can never drift apart.

export type PlantFormat = "TissueCultureCup" | "Potted" | "BareRoot" | "Portion";
export type CareLevel = "Easy" | "Moderate" | "Advanced";
export type LightLevel = "Low" | "Medium" | "High";
export type PlantEnvironment = "Aquarium" | "Terrarium" | "Paludarium" | "Vivarium";
export type PlantSort = "Featured" | "Name" | "PriceLowToHigh" | "PriceHighToLow" | "Newest";

export interface Category {
  id: string;
  name: string;
  slug: string;
  description: string;
  plantCount: number;
}

export interface PlantSummary {
  id: string;
  sku: string;
  slug: string;
  commonName: string;
  scientificName: string | null;
  categorySlug: string;
  categoryName: string;
  price: number;
  inStock: boolean;
  format: PlantFormat;
  careLevel: CareLevel;
  light: LightLevel;
  environments: PlantEnvironment[];
  isRare: boolean;
  imageUrl: string | null;
}

export interface PlantDetail extends PlantSummary {
  description: string;
  stockQuantity: number;
  createdAtUtc: string;
  updatedAtUtc: string | null;
  concurrencyToken: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

/** Filters for GET /api/plants. Undefined values are left off the query string. */
export interface PlantQuery {
  search?: string;
  category?: string;
  environment?: PlantEnvironment;
  careLevel?: CareLevel;
  format?: PlantFormat;
  light?: LightLevel;
  inStockOnly?: boolean;
  rareOnly?: boolean;
  sort?: PlantSort;
  page?: number;
  pageSize?: number;
}

/** RFC 9457 problem details, the shape of every error from the API. */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  errors?: Record<string, string[]>;
}
