# CHANGELOG-UI.md – Historie a verze vizuálu kalendáře

Tento soubor eviduje jednotlivé verze stylů, vizuálu a hover efektů kalendáře, abychom se k nim mohli kdykoliv snadno vrátit nebo je porovnat.

---

## Verze UI

### [v1.0] Výchozí styl (Základní verze)
- **Datum:** do 12. 11. 2026
- **Popis vizuálu:**
  - Standardní ploché buňky kalendáře s jemným oddělovačem `border-subtle`.
  - Obsazené sloty podbarvené světle modře s levým proužkem `border-left: 4px solid var(--slot-occupied-border)`.
- **Hover efekt:**
  - `transform: scale(0.995); filter: brightness(0.97);` (nepatrné zmenšení/stlačení a mírné ztmavení celé buňky).
  - Volný slot: podbarvení do světle modré `var(--primary-subtle)` a modrý rámeček.

---

### [v2.0] Card Glow & Elevation (Moderní vystupující karta s vnitřní září)
- **Datum:** 12. 11. 2026
- **Popis vizuálu:**
  - Zachována čistá mřížka s jemnou strukturou.
- **Hover efekt:**
  - Namísto stlačení dolů (`scale(0.995)`) dochází k **jemnému vystoupení dopředu** (`transform: translateY(-1px)`).
  - Přidán prostorový stín s jemným tónováním (`box-shadow: 0 4px 12px rgba(...)`).
  - **Volný slot (`slot-available:hover`):** 
    - Získá jemný vnitřní obrys s akcentem (`outline: 2px solid var(--primary)` se záporným offsetem).
    - Zobrazí se jemná modrá záře a čistý hover tón bez ztmavení.
  - **Obsazený slot (`slot-occupied:hover`):**
    - Vystoupí do popředí (`z-index: 5`) a získá hlubší stín a zvýrazněný levý akcentový pruh.
  - **Slot mimo ordinační hodiny (`slot-outside`):**
    - Bez animace a bez transformace, kurzor `not-allowed`.
