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

---

## 2. Zbývá zkontrolovat v dokumentaci (navazující body)

- [ ] **ADR-03: Životní cyklus a sémantika zrušené rezervace** (oddělená evidence `CANCELLED_APPOINTMENT`).
- [ ] **ADR-04: Jednoznačná totožnost pacienta a eliminace duplicit** (rodné číslo + kontrola podobnosti).
- [ ] **ADR-05: Řešení nemoci / nepřítomnosti lékaře** (krizový seznam pro obvolání).
- [ ] **Sekce 6: Doménový a datový model** (ER diagram, entity, relace, snapshoty).
- [ ] **Sekce 7: Softwarová architektura a vrstvení** (3-vrstvá architektura, DI, toky dat).
- [ ] **Sekce 8: Klíčové algoritmy a byznys logika** (detekce překryvů, generování slotů, transakční storno, měsíční vyúčtování).
- [ ] **Sekce 9: Návrh REST API rozhraní** (soupis endpointů).
- [ ] **Sekce 10: Doporučený technologický stack** (.NET 9 / PostgreSQL / Web UI / Docker).
- [ ] **Sekce 11: Instalace, spuštění a testování** (`docker compose up`, seeding syntetických dat).
- [ ] **Sekce 12: Záznam budoucích změn a dohod s klientem** (aktuální stav changelogu).

---

## 3. Nadcházející implementační fáze

- [ ] **Git commit dokumentace:** Schválení a uložení aktualizované dokumentace do Gitu.
- [ ] **Příprava projektového skeletu:**
  - [ ] Konfigurace Docker Compose (`docker-compose.yml`) s PostgreSQL databází.
  - [ ] Inicializace backendového projektu (třívrstvá struktura: Presentation, Application, Domain/Persistence).
  - [ ] Nastavení databázových migrací a seedování syntetických dat (cca 900 pacientů, 3 lékaři, číselník výkonů).
