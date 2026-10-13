import { afterEach, describe, expect, it, vi } from "vitest";
import { ApiError, apiFetch, toQueryString } from "./client";

const jsonResponse = (body: unknown, status = 200) =>
  new Response(JSON.stringify(body), {
    status,
    headers: { "Content-Type": status >= 400 ? "application/problem+json" : "application/json" },
  });

afterEach(() => {
  vi.unstubAllGlobals();
});

describe("toQueryString", () => {
  it("skips undefined, empty and false values", () => {
    expect(toQueryString({ a: 1, b: undefined, c: "", d: false, e: true })).toBe("?a=1&e=true");
    expect(toQueryString({})).toBe("");
  });
});

describe("apiFetch", () => {
  it("returns parsed JSON for a successful response", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(jsonResponse([{ slug: "aquatic-plants" }])));

    await expect(apiFetch("/api/categories")).resolves.toEqual([{ slug: "aquatic-plants" }]);
  });

  it("throws an ApiError carrying the problem details", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(
        jsonResponse(
          { title: "One or more validation errors occurred.", status: 400, errors: { pageSize: ["Too big"] } },
          400,
        ),
      ),
    );

    const error = await apiFetch("/api/plants?pageSize=500").catch((e: unknown) => e);

    expect(error).toBeInstanceOf(ApiError);
    expect((error as ApiError).status).toBe(400);
    expect((error as ApiError).fieldErrors.pageSize).toEqual(["Too big"]);
  });

  it("flags 404s so callers can show a not-found state", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(new Response("", { status: 404, statusText: "Not Found" })));

    const error = (await apiFetch("/api/plants/nope").catch((e: unknown) => e)) as ApiError;

    expect(error.isNotFound).toBe(true);
  });
});
