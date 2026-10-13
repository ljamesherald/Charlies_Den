import { useEffect, useState } from "react";
import type { CareLevel, LightLevel, PlantEnvironment, PlantFormat, PlantQuery } from "../api/types";
import { useDebouncedValue } from "../hooks/useDebouncedValue";

export const environments: PlantEnvironment[] = ["Aquarium", "Terrarium", "Paludarium", "Vivarium"];
export const careLevels: CareLevel[] = ["Easy", "Moderate", "Advanced"];
export const lightLevels: LightLevel[] = ["Low", "Medium", "High"];
export const formats: { value: PlantFormat; label: string }[] = [
  { value: "TissueCultureCup", label: "Tissue culture cup" },
  { value: "Potted", label: "Potted" },
  { value: "BareRoot", label: "Bare root" },
  { value: "Portion", label: "Portion" },
];

interface FilterPanelProps {
  query: PlantQuery;
  onChange: (changes: Partial<PlantQuery>) => void;
  onReset: () => void;
}

export function FilterPanel({ query, onChange, onReset }: FilterPanelProps) {
  // The text box updates instantly; the URL (and so the API call) waits until typing pauses.
  const [searchText, setSearchText] = useState(query.search ?? "");
  const debouncedSearch = useDebouncedValue(searchText, 350);

  useEffect(() => {
    if ((query.search ?? "") !== debouncedSearch) {
      onChange({ search: debouncedSearch || undefined });
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps -- only react to the debounced text
  }, [debouncedSearch]);

  // Keep the box in sync when the URL changes from outside (Back button, "Clear filters").
  useEffect(() => {
    setSearchText(query.search ?? "");
  }, [query.search]);

  return (
    <form className="filters" role="search" onSubmit={(e) => e.preventDefault()}>
      <div className="field">
        <label htmlFor="search">Search</label>
        <input
          id="search"
          type="search"
          placeholder="Name, Latin name or SKU"
          value={searchText}
          onChange={(e) => setSearchText(e.target.value)}
        />
      </div>

      <fieldset className="field">
        <legend>Kept in</legend>
        <div className="chips">
          {environments.map((environment) => (
            <label key={environment} className="chip">
              <input
                type="radio"
                name="environment"
                checked={query.environment === environment}
                onChange={() => onChange({ environment })}
                onClick={() => {
                  // Clicking the selected chip again clears it.
                  if (query.environment === environment) onChange({ environment: undefined });
                }}
              />
              <span>{environment}</span>
            </label>
          ))}
        </div>
      </fieldset>

      <div className="field">
        <label htmlFor="careLevel">Care</label>
        <select
          id="careLevel"
          value={query.careLevel ?? ""}
          onChange={(e) => onChange({ careLevel: (e.target.value || undefined) as CareLevel | undefined })}
        >
          <option value="">Any</option>
          {careLevels.map((level) => (
            <option key={level} value={level}>
              {level}
            </option>
          ))}
        </select>
      </div>

      <div className="field">
        <label htmlFor="light">Light</label>
        <select
          id="light"
          value={query.light ?? ""}
          onChange={(e) => onChange({ light: (e.target.value || undefined) as LightLevel | undefined })}
        >
          <option value="">Any</option>
          {lightLevels.map((level) => (
            <option key={level} value={level}>
              {level}
            </option>
          ))}
        </select>
      </div>

      <div className="field">
        <label htmlFor="format">Ships as</label>
        <select
          id="format"
          value={query.format ?? ""}
          onChange={(e) => onChange({ format: (e.target.value || undefined) as PlantFormat | undefined })}
        >
          <option value="">Any</option>
          {formats.map((format) => (
            <option key={format.value} value={format.value}>
              {format.label}
            </option>
          ))}
        </select>
      </div>

      <div className="field checks">
        <label className="check">
          <input
            type="checkbox"
            checked={query.inStockOnly ?? false}
            onChange={(e) => onChange({ inStockOnly: e.target.checked || undefined })}
          />
          In stock only
        </label>
        <label className="check">
          <input
            type="checkbox"
            checked={query.rareOnly ?? false}
            onChange={(e) => onChange({ rareOnly: e.target.checked || undefined })}
          />
          Rare plants only
        </label>
      </div>

      <button type="button" className="link-button" onClick={onReset}>
        Clear filters
      </button>
    </form>
  );
}
