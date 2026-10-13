import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router";
import { describe, expect, it } from "vitest";
import type { PlantSummary } from "../api/types";
import { PlantCard } from "./PlantCard";

const plant: PlantSummary = {
  id: "0191a0c4-0000-7000-8000-000000000001",
  sku: "AQ-004",
  slug: "bucephalandra-brownie-blue-aq-004",
  commonName: "Bucephalandra 'Brownie Blue'",
  scientificName: "Bucephalandra sp.",
  categorySlug: "aquatic-plants",
  categoryName: "Aquatic Plants",
  price: 14.99,
  inStock: true,
  format: "TissueCultureCup",
  careLevel: "Moderate",
  light: "Low",
  environments: ["Aquarium", "Paludarium"],
  isRare: true,
  imageUrl: null,
};

const renderCard = (overrides: Partial<PlantSummary> = {}) =>
  render(
    <MemoryRouter>
      <PlantCard plant={{ ...plant, ...overrides }} />
    </MemoryRouter>,
  );

describe("PlantCard", () => {
  it("links to the plant's detail page", () => {
    renderCard();

    expect(screen.getByRole("link", { name: "Bucephalandra 'Brownie Blue'" })).toHaveAttribute(
      "href",
      "/plants/bucephalandra-brownie-blue-aq-004",
    );
  });

  it("shows price, Latin name, format and the rare badge", () => {
    renderCard();

    expect(screen.getByText("$14.99")).toBeInTheDocument();
    expect(screen.getByText("Bucephalandra sp.")).toBeInTheDocument();
    expect(screen.getByText("Tissue culture cup, moderate care")).toBeInTheDocument();
    expect(screen.getByText("Rare")).toBeInTheDocument();
  });

  it("replaces the price with 'Sold out' when out of stock", () => {
    renderCard({ inStock: false });

    expect(screen.getByText("Sold out")).toBeInTheDocument();
    expect(screen.queryByText("$14.99")).not.toBeInTheDocument();
  });
});
