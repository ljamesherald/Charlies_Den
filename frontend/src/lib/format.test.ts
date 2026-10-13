import { describe, expect, it } from "vitest";
import { environmentsLabel, formatPrice, stockLabel } from "./format";

describe("formatPrice", () => {
  it("formats US dollars with cents", () => {
    expect(formatPrice(9.5)).toBe("$9.50");
  });
});

describe("environmentsLabel", () => {
  it.each([
    [[], ""],
    [["Aquarium"], "Aquarium"],
    [["Aquarium", "Paludarium"], "Aquarium & paludarium"],
    [["Aquarium", "Paludarium", "Vivarium"], "Aquarium, paludarium & vivarium"],
  ] as const)("%j -> %s", (input, expected) => {
    expect(environmentsLabel([...input])).toBe(expected);
  });
});

describe("stockLabel", () => {
  it("shows exact counts only when stock is low", () => {
    expect(stockLabel(0)).toBe("Sold out");
    expect(stockLabel(3)).toBe("Only 3 left");
    expect(stockLabel(40)).toBe("In stock");
  });
});
