/** Leaf color per category, so cups and cards hint at what kind of plant they hold. */
const leafColors: Record<string, string> = {
  "aquatic-plants": "var(--water)",
  "mosses-liverworts": "var(--moss)",
  "terrarium-plants": "var(--leaf)",
  "miniature-orchids": "var(--orchid)",
  "carnivorous-plants": "var(--sundew)",
};

export const leafColorFor = (categorySlug: string) => leafColors[categorySlug] ?? "var(--leaf)";
