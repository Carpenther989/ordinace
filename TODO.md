# TODO – Úkoly a stav realizace projektu

Tento soubor slouží ke sledování průběžného stavu prací, kontrol dokumentace a nadcházejících kroků implementace.

---

## 1. Stav revize technické dokumentace (README.md)

- [x] **Sekce 1: Úvod a kontext projektu (As-Is / To-Be)** – Zkontrolováno vývojářem.
- [x] **Sekce 2: Analýza požadavků** – Zkontrolováno a zpřesněno vývojářem:
  - [x] 2.1 Funkční požadavky (včetně detailu 2.1.5 oddělené knihy zrušení, 2.1.6 týdenního kalendáře a barev slotů, 2.1.8 uživatelské volby výchozí doby).
  - [x] 2.2 Obchodní pravidla.
  - [x] 2.3 Ergonomie a UX (včetně Light/Dark mode).
- [x] **Sekce 3: Povinné technické minimum (PPRO standard)** – Zkontrolováno vývojářem.
- [x] **Sekce 4: Architektonické jádro: Kde se návrh láme** – Zkontrolováno vývojářem.
- [x] **Sekce 5: Rozhodnutí (ADR)**:
  - [x] **ADR-01: Délka jednoho termínu rezervace a časový rastr** – Zkontrolováno a upraveno (5minutový rastr, výchozí hodnota 15 min, uživatelsky konfigurovatelná).
  - [x] **ADR-02: Kdo zakládá rezervaci (Recepce vs. Pacient)** – Zkontrolováno vývojářem.
  - [x] **ADR-03: Životní cyklus a sémantika zrušené rezervace** (oddělená evidence `CANCELLED_APPOINTMENT`) – Zkontrolováno vývojářem.
  - [x] **ADR-04: Jednoznačná totožnost pacienta a eliminace duplicit** (rodné číslo + kontrola podobnosti) – Zkontrolováno vývojářem.
  - [x] **ADR-05: Řešení nemoci / nepřítomnosti lékaře** (krizový seznam pro obvolání) – Zkontrolováno vývojářem.
- [x] **Sekce 6: Doménový a datový model** (ER diagram, entity, relace, snapshoty) – Zkontrolováno vývojářem.
- [x] **Sekce 7: Softwarová architektura a vrstvení** (3-vrstvá architektura, DI, toky dat) – Zkontrolováno vývojářem.
- [x] **Sekce 8: Klíčové algoritmy a byznys logika** (detekce překryvů, generování slotů, transakční storno, měsíční vyúčtování) – Zkontrolováno vývojářem.
- [x] **Sekce 9: Návrh REST API rozhraní** (soupis endpointů) – Zkontrolováno vývojářem.
- [x] **Sekce 10: Doporučený technologický stack** (.NET 9 / PostgreSQL / Web UI / Docker) – Zkontrolováno vývojářem.
- [x] **Sekce 11: Instalace, spuštění a testování** (`docker compose up`, seeding syntetických dat) – Zkontrolováno vývojářem.
- [x] **Sekce 12: Záznam budoucích změn a dohod s klientem** (aktuální stav changelogu) – Zkontrolováno vývojářem.

---

## 2. Zbývá zkontrolovat v dokumentaci (navazující body)

*(Všechny sekce technické specifikace v README.md byly kompletně zkontrolovány a odsouhlaseny.)*

---

## 3. Nadcházející implementační fáze

- [x] **Git commit dokumentace:** Schválení a uložení aktualizované dokumentace do Gitu.
- [x] **Příprava projektového skeletu a kompletní implementace:**
  - [x] Konfigurace Docker Compose (`docker-compose.yml`) s PostgreSQL databází a multi-stage `Dockerfile`.
  - [x] Inicializace backendového projektu (třívrstvá architektura: Presentation, Application, Domain, Persistence).
  - [x] Nastavení databázových modelů, inicializace schématu a seedování syntetických dat (cca 900 pacientů, 3 lékaři, číselník výkonů VZP).
  - [x] Implementace automatizovaných testů (xUnit) pokrývajících detekci překryvů, validaci ordinačních hodin a rodných čísel.
  - [x] Implementace ergonomického webového rozhraní pro paní Věru a tablety lékařů s podporou Light/Dark mode.
