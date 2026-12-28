# Flatily

Flatily je webová aplikácia na správu nájomných nehnuteľností: bytov, rodinných domov, kancelárií a obchodných priestorov. Nahrádza tabuľky a papierovú evidenciu a dáva vlastníkovi alebo správcovi prehľad o tom, čo je prenajaté, kto platí, kto nie, kedy končia zmluvy a koľko nehnuteľnosti zarábajú.

Je určená správcom budov, menším prenajímateľom (od jedného bytu) aj väčším prenajímateľom s viacerými budovami. Každý používateľ má vlastný účet a vidí len svoje dáta.

## Čo aplikácia rieši

Aplikácia je vo vývoji. Prvá verzia (MVP) bude obsahovať:

- Evidenciu nehnuteľností v hierarchii budova → poschodie → priestor
- Nájomníkov (fyzické aj právnické osoby)
- Nájomné zmluvy

Neskôr pribudnú:

- Predpisy nájomného a záloh, platby, nedoplatky a preplatky
- Prevádzkové náklady, energie a ich ročné vyúčtovanie
- Opravy, údržba a dodávatelia
- Dokumenty a prílohy
- Upozornenia v aplikácii a e-mailom (splatnosť, omeškanie, koniec zmluvy, nová porucha)
- Grafy, reporty a export podkladov pre účtovníka
- Spoločný účet pre viac ľudí (organizácie a roly)
- Portál nájomníka: vlastná zmluva, platby, vyúčtovanie a nahlasovanie porúch
- Inštalácia na plochu telefónu (PWA)

## Štruktúra repozitára

```
flatily/
├── .github/workflows/   CI pipeline (build a testy backendu aj frontendu)
├── backend/             .NET 10 Web API
│   ├── Flatily.Api/                 API (controllery, moduly)
│   ├── Flatily.UnitTests/           unit testy (xUnit v3)
│   ├── Flatily.IntegrationTests/    integračné testy (xUnit v3)
│   ├── Flatily.slnx                 solution
│   └── global.json                  nastavenie .NET SDK a spúšťača testov
└── frontend/            Next.js (App Router, TypeScript)
```

## Požiadavky

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 24 LTS](https://nodejs.org/) a npm
- [Docker](https://www.docker.com/) (pre integračné testy s Testcontainers)

## Spustenie

Web potrebuje bežiace API, preto spusti najprv backend a potom frontend, každý vo vlastnom termináli. Prihlasuje sa účtom zo Supabase Auth.

### Backend

Pri prvom spustení nastav pripojenie na databázu. Uloží sa do user secrets, teda mimo repozitára:

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=...;Port=5432;Database=postgres;Username=...;Password=..." --project Flatily.Api
```

Vytvor alebo aktualizuj tabuľky v databáze:

```bash
dotnet tool restore
dotnet ef database update --project Flatily.Api
```

Spusti API:

```bash
dotnet run --project Flatily.Api
```

API beží na `http://localhost:5255`. V režime Development je k dispozícii aj dokumentácia:

- `http://localhost:5255/scalar`: prehľad endpointov, dajú sa odtiaľ aj volať
- `http://localhost:5255/openapi/v1.json`: OpenAPI dokument, z ktorého sa generujú typy pre web

Nastavenia API sú v `appsettings.json` a `appsettings.Development.json`. Na hostingu sa nastavujú premennými prostredia:

| Premenná | Čo je |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Pripojenie na databázu (tajné) |
| `Supabase__Url` | Adresa projektu Supabase |
| `Cors__AllowedOrigins__0` | Adresa webu, ktorý smie volať API |

Testy:

```bash
cd backend
dotnet test
```

Integračné testy si spúšťajú vlastný Postgres, preto musí bežať Docker.

### Frontend

Pri prvom spustení skopíruj `frontend/.env.example` do `frontend/.env.local` a vyplň hodnoty:

| Premenná | Čo je |
| --- | --- |
| `NEXT_PUBLIC_SUPABASE_URL` | Adresa projektu Supabase, rovnaká ako v API |
| `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY` | Verejný (publishable) kľúč, nikdy nie tajný (secret) |
| `NEXT_PUBLIC_API_URL` | Adresa API, lokálne `http://localhost:5255` |

```bash
cd frontend
npm ci
npm run dev
```

Web beží na `http://localhost:3000`.

Lint a produkčný build:

```bash
npm run lint
npm run build
```

### Typy API pre web

Typy v `frontend/src/lib/api/schema.d.ts` sa generujú z OpenAPI dokumentu a ručne sa neupravujú. Po každej zmene endpointu alebo DTO:

1. spusti API,
2. v priečinku `frontend` spusti `npm run api:generate`,
3. zmenený `schema.d.ts` commitni spolu so zmenou API.
