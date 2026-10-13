import { Link, useParams } from "react-router";
import { usePlant } from "../api/catalog";
import { ApiError } from "../api/client";
import { CultureCup } from "../components/CultureCup";
import { StatusMessage } from "../components/StatusMessage";
import { leafColorFor } from "../lib/categoryTheme";
import { environmentsLabel, formatLabel, formatPrice, stockLabel } from "../lib/format";

export function PlantDetailPage() {
  const { slug = "" } = useParams();
  const plant = usePlant(slug);

  if (plant.isPending) {
    return <p className="loading">Loading plant…</p>;
  }

  if (plant.isError) {
    const notFound = plant.error instanceof ApiError && plant.error.isNotFound;
    return (
      <StatusMessage
        role={notFound ? "status" : "alert"}
        title={notFound ? "This plant isn't in the catalog" : "The plant didn't load"}
        action={<Link to="/">Browse all plants</Link>}
      >
        {notFound ? "It may have sold through or been renamed." : plant.error.message}
      </StatusMessage>
    );
  }

  const p = plant.data;

  return (
    <article className="plant-detail">
      <nav className="breadcrumb" aria-label="Breadcrumb">
        <Link to="/">All plants</Link>
        <span aria-hidden="true">/</span>
        <Link to={`/?category=${p.categorySlug}`}>{p.categoryName}</Link>
      </nav>

      <div className="plant-detail-grid">
        <div className="plant-detail-visual">
          {p.imageUrl ? (
            <img src={p.imageUrl} alt={p.commonName} />
          ) : (
            <CultureCup lush fill={0.45} leaf={leafColorFor(p.categorySlug)} />
          )}
        </div>

        <div className="plant-detail-info">
          {p.isRare && <span className="badge badge-rare">Rare</span>}
          <h1>{p.commonName}</h1>
          {p.scientificName && p.scientificName !== p.commonName && <p className="latin large">{p.scientificName}</p>}

          <p className="plant-detail-price">{formatPrice(p.price)}</p>
          <p className={`stock${p.inStock ? "" : " is-out"}`}>{stockLabel(p.stockQuantity)}</p>

          <button
            type="button"
            className="primary"
            disabled
            title="The cart is Exercise 7 in the study guide"
          >
            Add to cart
          </button>

          <p className="plant-detail-description">{p.description}</p>

          <dl className="care-sheet">
            <div>
              <dt>Kept in</dt>
              <dd>{environmentsLabel(p.environments)}</dd>
            </div>
            <div>
              <dt>Care</dt>
              <dd>{p.careLevel}</dd>
            </div>
            <div>
              <dt>Light</dt>
              <dd>{p.light}</dd>
            </div>
            <div>
              <dt>Ships as</dt>
              <dd>{formatLabel(p.format)}</dd>
            </div>
            <div>
              <dt>SKU</dt>
              <dd>{p.sku}</dd>
            </div>
          </dl>
        </div>
      </div>
    </article>
  );
}
