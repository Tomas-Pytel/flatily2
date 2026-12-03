# Flatily

Flatily je webová aplikácia na správu nájomných nehnuteľností: bytov, rodinných domov, kancelárií a obchodných priestorov. Nahrádza tabuľky a papierovú evidenciu a dáva vlastníkovi alebo správcovi prehľad o tom, čo je prenajaté, kto platí, kto nie, kedy končia zmluvy a koľko nehnuteľnosti zarábajú.

Je určená správcom budov, menším prenajímateľom (od jedného bytu) aj väčším prenajímateľom s viacerými budovami. Každý používateľ alebo firma má vlastný účet (organizáciu) s oddelenými dátami.

## Čo aplikácia rieši

- Evidencia nehnuteľností v hierarchii budova → poschodie → priestor
- Nájomníci (fyzické aj právnické osoby), nájomné zmluvy a dodatky
- Predpisy nájomného a záloh, platby, nedoplatky, preplatky a depozity
- Prevádzkové náklady, energie a ich ročné vyúčtovanie
- Opravy, údržba a dodávatelia
- Dokumenty a prílohy
- Upozornenia v aplikácii a e-mailom (splatnosť, omeškanie, koniec zmluvy, nová porucha)
- Dashboard, grafy, reporty a export podkladov pre účtovníka
- Portál nájomníka: vlastná zmluva, platby, vyúčtovanie a nahlasovanie porúch
- Inštalácia na plochu telefónu (PWA)

## Roly

| Rola          | Čo robí                                                                     |
| ------------- | --------------------------------------------------------------------------- |
| Administrátor | Spravuje organizáciu: používateľov, nastavenia, šablóny a všetky dáta       |
| Správca       | Spravuje nehnuteľnosti, nájomníkov, zmluvy, platby a opravy a vidí financie |
| Nájomník      | Vidí len svoje zmluvy a platby a nahlasuje poruchy                          |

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

### Backend

```bash
cd backend
dotnet restore
dotnet run --project Flatily.Api
```

API beží na `http://localhost:5255`. Dokumentácia OpenAPI je v režime Development na `http://localhost:5255/openapi/v1.json`.

Testy:

```bash
cd backend
dotnet test
```

### Frontend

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
