import type { Category } from "../api/types";
import { leafColorFor } from "../lib/categoryTheme";
import { CultureCup } from "./CultureCup";

interface CategoryShelfProps {
  categories: Category[];
  selected?: string;
  onSelect: (slug: string | undefined) => void;
}

/**
 * The category filter, drawn as a shelf of culture cups.
 * Each cup's agar level is proportional to how many plants that category holds.
 */
export function CategoryShelf({ categories, selected, onSelect }: CategoryShelfProps) {
  const total = categories.reduce((sum, c) => sum + c.plantCount, 0);
  const largest = Math.max(1, ...categories.map((c) => c.plantCount));

  return (
    <div className="shelf" role="group" aria-label="Filter by category">
      <button
        type="button"
        className="shelf-item"
        aria-pressed={!selected}
        onClick={() => onSelect(undefined)}
      >
        <CultureCup className="shelf-cup" fill={1} />
        <span className="shelf-name">Everything</span>
        <span className="shelf-count">{total} plants</span>
      </button>

      {categories.map((category) => (
        <button
          key={category.id}
          type="button"
          className="shelf-item"
          aria-pressed={selected === category.slug}
          title={category.description}
          onClick={() => onSelect(selected === category.slug ? undefined : category.slug)}
        >
          <CultureCup
            className="shelf-cup"
            fill={category.plantCount / largest}
            leaf={leafColorFor(category.slug)}
          />
          <span className="shelf-name">{category.name}</span>
          <span className="shelf-count">
            {category.plantCount} {category.plantCount === 1 ? "plant" : "plants"}
          </span>
        </button>
      ))}
    </div>
  );
}
