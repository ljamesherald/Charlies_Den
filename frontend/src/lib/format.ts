import type { CareLevel, LightLevel, PlantEnvironment, PlantFormat } from "../api/types";

const currency = new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" });

export const formatPrice = (value: number) => currency.format(value);

const formatLabels: Record<PlantFormat, string> = {
  TissueCultureCup: "Tissue culture cup",
  Potted: "Potted",
  BareRoot: "Bare root",
  Portion: "Portion",
};

export const formatLabel = (format: PlantFormat) => formatLabels[format];

export const careLabel = (level: CareLevel) => `${level} care`;

export const lightLabel = (level: LightLevel) => `${level} light`;

/** ["Aquarium", "Paludarium"] -> "Aquarium & paludarium"; three or more use commas. */
export function environmentsLabel(environments: PlantEnvironment[]): string {
  if (environments.length === 0) return "";
  const [first, ...rest] = environments;
  const lower = rest.map((e) => e.toLowerCase());
  if (lower.length === 0) return first!;
  if (lower.length === 1) return `${first} & ${lower[0]}`;
  return `${first}, ${lower.slice(0, -1).join(", ")} & ${lower.at(-1)}`;
}

/** Stock wording for the detail page: exact counts only when it is running low. */
export function stockLabel(quantity: number): string {
  if (quantity <= 0) return "Sold out";
  if (quantity <= 5) return `Only ${quantity} left`;
  return "In stock";
}
