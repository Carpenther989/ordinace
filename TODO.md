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

- [ ] **Inline validace a podbarvení chyb při zakládání pacienta (místo `alert()`):**
  - **Cíl:** Při zadání neplatného rodného čísla / čísla pojištěnce nebo jiného chybného údaje při vytváření pacienta nezobrazovat nativní browserový `alert()`, ale podbarvit příslušné vstupní pole (červené zvýraznění) a zobrazit srozumitelnou inline chybovou hlášku přímo u pole / ve formuláři.
- [ ] **Odstranění loga z hlavičky aplikace:**
  - **Cíl:** Odebrat stávající „AI slop“ logo z horní hlavičky v `index.html` a ponechat hlavičku čistou bez loga.

- [x] **Proporcionální vykreslování rezervací v kalendáři (Realistický čas vs. 15min mřížka):**
  - **Cíl:** Ponechat vizuální mřížku po 15minutových řádcích pro snadnou orientaci personálu, ale samotné bloky rezervací vykreslovat proporcionálně podle skutečné délky (např. 5min nebo 20min rezervace zabere přesně odpovídající výšku, nikoliv celý 15min / 30min blok).
  - **Implementace:**
    - `CalendarSlotDto` / `CalendarService` / `CalendarController` vrací kompletní seznam překrývajících se rezervací (`appointments`) s přesnými časy začátku a konce.
    - `renderAppointmentCards` v `app.js` + `.appointment-card` (včetně `.compact` varianty pro 5–10min bloky) v `app.css` umisťuje karty absolutně podle `top` a `height`.
    - Zbylý volný 5minutový prostor v rámci 15min buňky zůstává vizuálně volný a klikatelný pro navazující rezervace.
- [x] **Vizuál rezervace v kalendáři (jednotný blok):**
  - Sjednoceno zobrazení rezervací přesahujících do více časových bloků (např. 30, 45 nebo 60 minut). První buňka nese popisek (jméno, poznámka), navazující buňky jsou propojené bez oddělovačů rámečku (`slot-occupied-start`, `slot-occupied-cont`, `slot-occupied-end`).
- [x] **Úprava ukazatele aktuálního času (časové osy):**
  - Červená časová osa zachována přes celou šířku kalendáře (`left: 0; right: 0;`).
  - Popisky časového rastru v levém sloupci zarovnány doprava (`text-align: right; padding-right: 0.625rem;`).
  - Časový štítek zkompaktněn (zobrazen samotný čas bez předpony „Teď: “) a ukotven na levý okraj (`left: 4px;`). Tím je zaručeno, že se štítek nepřekrývá s hodinovými popisky ani s rezervacemi ve sloupcích dnů.
- [x] **Oprava rezervace schůzek (doktorka Eva Novotná / odpolední ordinační hodiny):**
  - **Příčina vyřešena:** Formulář `appointment-form` a `absence-form` odesílaly data pomocí `toISOString()`, což posouvalo lokální čas do UTC (např. 13:15 se změnilo na 12:15 UTC v zimním čase, což spadalo mimo ordinační hodiny 13:00–18:00).
  - **Oprava:** Zavedena funkce `formatLocalDateTimeLocal(date)` pro zachování lokálního nemocničního času (ISO formát bez UTC posunu: `YYYY-MM-DDTHH:mm:ss`), aktualizováno odesílání rezervací i absencí a doplněn integrační/jednotkový test `ValidateAppointmentTime_AcceptsAfternoonSlot_DoctorEvaNovotna`.
- [x] **Oprava zobrazování rezervací v kalendáři a Dockeru (Timezone & DataSeeder):**
  - Sjednoceny datové typy v PostgreSQL schématu na `timestamp without time zone`, aby se eliminovaly nežádoucí UTC konverze při dotazování slotů diáře.
  - V [DataSeeder.cs](file:///u:/PPRO/Ordinace/src/Ordinace.Persistence/DataSeeder.cs) implementována metoda `SeedSampleAppointmentsAsync`, která automaticky generuje realistické plánované rezervace pro všechny tři lékaře (MUDr. Hrubá, MUDr. Svoboda, MUDr. Novotná) na aktuální týden.
  - Všechny xUnit testy (27/27) procházejí v rámci Docker multi-stage buildu a kalendář v prohlížeči zobrazuje obsazené termíny (modré bloky s jmény a důvody návštěvy).
- [x] **Git commit dokumentace:** Schválení a uložení aktualizované dokumentace do Gitu.
- [x] **Příprava projektového skeletu a kompletní implementace:**
  - [x] Konfigurace Docker Compose (`docker-compose.yml`) s PostgreSQL databází a multi-stage `Dockerfile`.
  - [x] Inicializace backendového projektu (třívrstvá architektura: Presentation, Application, Domain, Persistence).
  - [x] Nastavení databázových modelů, inicializace schématu a seedování syntetických dat (cca 900 pacientů, 3 lékaři, číselník výkonů VZP).
  - [x] Implementace automatizovaných testů (xUnit) pokrývajících detekci překryvů, validaci ordinačních hodin a rodných čísel.
  - [x] Implementace ergonomického webového rozhraní pro paní Věru a tablety lékařů s podporou Light/Dark mode.
