import type { components } from "./schema";

// Short names for types generated from the API (schema.d.ts).
// schema.d.ts is never edited by hand: run `npm run api:generate` instead.
type Schemas = components["schemas"];

export type MeDto = Schemas["MeDto"];
export type MeMembershipDto = Schemas["MeMembershipDto"];
export type ProblemDetails = Schemas["ProblemDetails"];
