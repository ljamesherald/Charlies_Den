import { useSearchParams } from "react-router";
import { useCategories, usePlants } from "../api/catalog";
import type { PlantQuery, PlantSort } from "../api/types";
import { CategoryShelf } from "../components/CategoryShelf";
import { FilterPanel } from "../components/FilterPanel";
import { Pagination } from "../components/Pagination";
import { PlantCard } from "../components/PlantCard";
import { StatusMessage } from "../components/StatusMessage";
import { parsePlantQuery, sorts, toSearchParams } from "./catalogParams";

export function CatalogPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const query = parsePlantQuery(searchParams);

  const categories = useCategories();
  const plants = usePlants(query);

  /** Merge filter changes into the URL. Any filter change sends you back to page 1. */
  const updateQuery = (changes: Partial<PlantQuery>) => {
    const next = { ...query, ...changes };
    if (!("page" in changes)) next.page = undefined;
    setSearchParams(toSearchParams(next));
  };

  const goToPage = (page: number) => {
    updateQuery({ page });
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const selectedCategory = categories.data?.find((c) => c.slug === query.category);

  return (
    <div className="catalog">
      <section className="catalog-intro" aria-labelledby="catalog-heading">
        <h1 id="catalog-heading">
          {selectedCategory ? selectedCategory.name : "Lab-grown plants for glass gardens"}
        </h1>
        <p className="lede">
          {selectedCategory
            ? selectedCategory.description
            : "Aquarium, terrarium and orchid plants propagated in sterile culture. Nothing hitchhikes in: no snails, no algae, no pesticides."}
        </p>

        {categories.data && (
          <CategoryShelf
            categories={categories.data}
            selected={query.category}
            onSelect={(category) => updateQuery({ category })}
          />
        )}
      </section>

      <div className="catalog-body">
        <aside className="catalog-filters" aria-label="Filters">
          <details className="filters-disclosure" open>
            <summary>Filters</summary>
            <FilterPanel query={query} onChange={updateQuery} onReset={() => setSearchParams({})} />
          </details>
        </aside>

        <section className="catalog-results" aria-labelledby="results-heading" aria-busy={plants.isFetching}>
          <div className="results-bar">
            <h2 id="results-heading" className="results-count">
              {plants.data
                ? `${plants.data.totalCount} ${plants.data.totalCount === 1 ? "plant" : "plants"}`
                : "Plants"}
            </h2>
            <label className="sort">
              Sort by
              <select
                value={query.sort ?? "Featured"}
                onChange={(e) => updateQuery({ sort: e.target.value as PlantSort })}
              >
                {sorts.map((sort) => (
                  <option key={sort.value} value={sort.value}>
                    {sort.label}
                  </option>
                ))}
              </select>
            </label>
          </div>

          {plants.isPending && <p className="loading">Loading plants…</p>}

          {plants.isError && (
            <StatusMessage
              role="alert"
              title="The catalog didn't load"
              action={
                <button type="button" onClick={() => plants.refetch()}>
                  Try again
                </button>
              }
            >
              {plants.error.message}. Check that the API is running on port 5080.
            </StatusMessage>
          )}

          {plants.data && plants.data.items.length === 0 && (
            <StatusMessage
              title="No plants match these filters"
              action={
                <button type="button" onClick={() => setSearchParams({})}>
                  Clear filters
                </button>
              }
            >
              Try a different environment or care level, or turn off "In stock only".
            </StatusMessage>
          )}

          {plants.data && plants.data.items.length > 0 && (
            <>
              <ul className={`plant-grid${plants.isPlaceholderData ? " is-stale" : ""}`}>
                {plants.data.items.map((plant) => (
                  <li key={plant.id}>
                    <PlantCard plant={plant} />
                  </li>
                ))}
              </ul>
              <Pagination
                page={plants.data.page}
                totalPages={plants.data.totalPages}
                onPageChange={goToPage}
              />
            </>
          )}
        </section>
      </div>
    </div>
  );
}
