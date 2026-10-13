import { Link } from "react-router";
import type { PlantSummary } from "../api/types";
import { leafColorFor } from "../lib/categoryTheme";
import { careLabel, formatLabel, formatPrice } from "../lib/format";
import { CultureCup } from "./CultureCup";

export function PlantCard({ plant }: { plant: PlantSummary }) {
  return (
    <article className={`plant-card${plant.inStock ? "" : " is-sold-out"}`}>
      <div className="plant-card-visual">
        {plant.imageUrl ? (
          <img src={plant.imageUrl} alt="" loading="lazy" />
        ) : (
          <CultureCup fill={0.4} leaf={leafColorFor(plant.categorySlug)} />
        )}
        {plant.isRare && <span className="badge badge-rare">Rare</span>}
      </div>

      <div className="plant-card-body">
        <h3 className="plant-card-title">
          {/* The whole card is clickable through this link's ::after overlay. */}
          <Link to={`/plants/${plant.slug}`}>{plant.commonName}</Link>
        </h3>
        {plant.scientificName && plant.scientificName !== plant.commonName && (
          <p className="latin">{plant.scientificName}</p>
        )}
        <p className="plant-card-facts">
          {formatLabel(plant.format)}, {careLabel(plant.careLevel).toLowerCase()}
        </p>
      </div>

      <p className="plant-card-price">
        {plant.inStock ? formatPrice(plant.price) : <span className="sold-out">Sold out</span>}
      </p>
    </article>
  );
}
