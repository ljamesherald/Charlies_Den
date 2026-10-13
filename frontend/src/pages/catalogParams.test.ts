import { describe, expect, it } from "vitest";
import { parsePlantQuery, toSearchParams } from "./catalogParams";

describe("parsePlantQuery", () => {
  it("reads known filters from the URL", () => {
    const query = parsePlantQuery(
      new URLSearchParams("category=aquatic-plants&environment=Aquarium&careLevel=Easy&inStockOnly=true&page=2"),
    );

    expect(query).toMatchObject({
      category: "aquatic-plants",
      environment: "Aquarium",
      careLevel: "Easy",
      inStockOnly: true,
      page: 2,
    });
  });

  it("drops values the API would reject", () => {
    const query = parsePlantQuery(new URLSearchParams("environment=Desert&sort=Random&page=-4"));

    expect(query.environment).toBeUndefined();
    expect(query.sort).toBeUndefined();
    expect(query.page).toBeUndefined();
  });
});

describe("toSearchParams", () => {
  it("leaves defaults and empty values out of the URL", () => {
    const params = toSearchParams({
      search: "",
      category: "miniature-orchids",
      page: 1,
      sort: "Featured",
      inStockOnly: undefined,
    });

    expect(params.toString()).toBe("category=miniature-orchids");
  });

  it("round-trips through parsePlantQuery", () => {
    const original = { category: "mosses-liverworts", light: "Low", rareOnly: true, page: 3 } as const;

    expect(parsePlantQuery(toSearchParams(original))).toMatchObject(original);
  });
});
