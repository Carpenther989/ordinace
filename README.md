# Ordinace Na Vyhlídce – Rezervační a evidenční systém ordinace

> **Semestrální projekt předmětu Pokročilé programování (PPRO)**  
> **Fakulta informatiky a managementu, Univerzita Hradec Králové (FIM UHK)**  
> **Akademický rok / semestr:** ZS 2026/2027  
> **Zadání:** Varianta A – Rezervace v ordinaci  
> **Klient:** MUDr. Jana Hrubá, Ordinace Na Vyhlídce  

---

## Obsah
1. [Úvod a kontext projektu](#1-úvod-a-kontext-projektu)
2. [Analýza požadavků](#2-analýza-požadavků)
   - [2.1 Co klient chce (Funkční požadavky)](#21-co-klient-chce-funkční-požadavky)
   - [2.2 Na čem klient trvá (Obchodní pravidla)](#22-na-čem-klient-trvá-obchodní-pravidla--vynucená-aplikací)
   - [2.3 Co klient prohodil mimochodem (Ergonomie a vize)](#23-co-klient-prohodil-mimochodem-ergonomie-ux-a-budoucí-vize)
3. [Povinné technické minimum (PPRO standard)](#3-povinné-technické-minimum-standard-předmětu-ppro)
4. [Architektonické jádro: Kde se návrh láme](#4-architektonické-jádro-kde-se-návrh-láme)
5. [Rozhodnutí (Architecture Decision Record – ADR)](#5-rozhodnutí-architecture-decision-record--adr)
6. [Doménový a datový model](#6-doménový-a-datový-model)
   - [6.1 Relační schéma (ER Diagram)](#61-relační-schéma-er-diagram)
   - [6.2 Popis doménových entit a tabulek](#62-popis-doménových-entit-a-tabulek)
7. [Softwarová architektura a vrstvení](#7-softwarová-architektura-a-vrstvení)
   - [7.1 Diagram třívrstvé architektury](#71-diagram-třívrstvé-architektury)
   - [7.2 Zodpovědnosti jednotlivých vrstev](#72-zodpovědnosti-jednotlivých-vrstev)
8. [Klíčové algoritmy a byznys logika](#8-klíčové-algoritmy-a-byznys-logika)
   - [8.1 Algoritmus detekce a prevence překryvů rezervací](#81-algoritmus-detekce-a-prevence-překryvů-rezervací)
   - [8.2 Algoritmus generování volných slotů diáře](#82-algoritmus-generování-volných-slotů-diáře)
   - [8.3 Algoritmus řešení výpadku / nemoci lékaře](#83-algoritmus-řešení-výpadku--nemoci-lékaře)
   - [8.4 Algoritmus měsíčního vyúčtování výkonů](#84-algoritmus-měsíčního-vyúčtování-výkonů)
   - [8.5 Algoritmus zrušení rezervace a statistika nespolehlivosti](#85-algoritmus-zrušení-rezervace-a-statistika-nespolehlivosti)
9. [Návrh REST API rozhraní](#9-návrh-rest-api-rozhraní)
10. [Doporučený technologický stack](#10-doporučený-technologický-stack)
11. [Instalace, spuštění a testování](#11-instalace-spuštění-a-testování)
12. [Záznam budoucích změn a dohod s klientem](#12-záznam-budoucích-změn-a-dohod-s-klientem)

---

## 1. Úvod a kontext projektu

Tento projekt řeší vývoj komplexního rezervačního a evidenčního systému pro soukromou lékařskou praxi **Ordinace Na Vyhlídce**, kterou vede **MUDr. Jana Hrubá**.

### 1.1 Současný stav (As-Is)
- **Provoz ordinace:** V ordinaci působí celkem 3 lékaři na částečné úvazky a paní Věra na recepci.
- **Klientská základna:** Přibližně 900 registrovaných pacientů, z nichž polovina dochází na pravidelné kontroly.
- **Současná praxe a slabá místa:**
  - Využívá se papírový diář na recepci s ručními tužkovými zápisy.
  - Při telefonátu pacienta musí paní Věra listovat diářem a složitě hledat volné termíny.
  - V případě nemoci lékaře je nutné ručně dohledávat a obvolávat celý seznam objednaných pacientů.
  - Na konci měsíce paní Věra ručně přepisuje vykázané zdravotní výkony do tabulky pro zdravotní pojišťovny, což jí pravidelně zabere celý jeden podvečer.
  - **Kritický incident:** Za poslední rok došlo minimálně dvakrát k situaci, kdy na stejný čas seděli v čekárně dva pacienti (kolize / double booking). Klientka to označuje za nepřijatelnou ostudu ordinace.

### 1.2 Cíl projektu (To-Be)
Cílem je digitalizovat provoz recepce a ordinace spolehlivou webovou aplikací, která:
- Zabrání jakýmkoliv kolizím termínů a overbookingu.
- Poskytne okamžitý přehled o volných termínech pro potřeby telefonických objednávek.
- Zautomatizuje evidenci návštěv a vykázaných výkonů včetně generování měsíčních výkazů pro pojišťovny.
- Zachová kompletní a neměnnou historii pacientských záznamů pro potřeby dokazování péče.

---

## 2. Analýza požadavků

### 2.1 Co klient chce (Funkční požadavky)

1. **Evidence pacientů:**
   - Uchovávání údajů: jméno, příjmení, rok narození, telefonní číslo, identifikátor pojištěnce (rodné číslo / číslo pojištěnce), kód zdravotní pojišťovny.
   - Okamžité fulltextové vyhledávání podle příjmení nebo telefonního čísla (údaje, které pacient sděluje do telefonu).
2. **Lékaři a ordinační hodiny:**
   - Evidence lékařů ordinace.
   - Definice ordinačních hodin pro každého lékaře zvlášť (různé dny a časy, kdy je lékař v ordinaci přítomen a přijímá objednávky). Mimo tyto vymezené ordinační hodiny je lékař z pohledu systému jednoduše nedostupný (má volno).
   - Architektonická připravenost na budoucí rozšíření o více pracovišť / poboček (možnost provozovat více ordinací, která je obecnou vlastností systému a není vázána na externí aktivity jednotlivých lékařů).
3. **Rezervace na konkrétní termín u konkrétního lékaře:**
   - Rezervaci zadává recepce (paní Věra) na konkrétní čas k vybranému lékaři.
   - Součástí rezervace je textová poznámka specifikující důvod návštěvy pacienta.
   - Délka rezervace je volitelná v celých násobcích 5 minut, přičemž v dialogu je předvyplněna výchozí délka (továrně 15 minut). Tuto výchozí nabízenou dobu si uživatel (recepce/lékař) může v nastavení aplikace přímo upravit podle zvyklostí a potřeb ordinace (např. trvale nastavit na 10, 20 či 30 minut).
4. **Záznam o návštěvě a provedených výkonech:**
   - Při fyzickém příchodu pacienta se zaznamená uskutečnění návštěvy a soupis provedených výkonů.
   - Výkony se vybírají z číselníku výkonů (kód výkonu, název, bodové ohodnocení).
   - Vazba M:N mezi návštěvou a výkony – v rámci jedné návštěvy probíhá více výkonů a stejný výkon se opakuje u mnoha návštěv.
   - Možnost zadat počet / násobnost výkonu (např. 3× aplikace).
5. **Zrušení rezervace a statistika nespolehlivosti:**
   - Při zrušení rezervace pacientem (např. telefonická omluva) se vytvoří samostatný záznam v evidenci zrušených rezervací, zcela oddělený od aktivních rezervací.
   - Tento záznam o zrušení obsahuje:
     - datum a čas, na kdy byla rezervace původně naplánována (`appointment_date_time`),
     - datum a čas vytvoření původní rezervace (`booked_at`),
     - datum a čas provedení zrušení (`cancelled_at`),
     - identifikační údaje pacienta: jméno, příjmení a rodné číslo / identifikátor pojištěnce (`patient_insurance_id`).
   - Samotná rezervace se z diáře uvolní pro nového pacienta.
   - V systému existuje jednoduchý a přehledný způsob, jak si z tohoto odděleného seznamu vytáhnout agregovaný přehled, kde je jasně vidět, kdo (jméno, příjmení, rodné číslo) a kolikrát v daném období (např. v aktuálním roce) rezervaci zrušil.
6. **Přehled volných termínů (Týdenní kalendář a diář):**
   - **Stěžejní pracovní obrazovka recepce:** Jedná se o nejčastěji využívanou funkci celého systému, u které paní Věra tráví nejvíce času při odbavování volajících pacientů.
   - **Týdenní mřížka diáře:**
     - Přehledné maticové zobrazení pracovního týdne (pondělí až pátek) rozdělené podle ordinačních hodin vybraného lékaře se základním časovým rastrem 5 minut (v UI přednastaveno na výchozí délku 15 minut).
     - Snadné přepínání mezi lékaři (barevně odlišené záložky/přepínače) a rychlá navigace mezi týdny (tlačítka *Předchozí týden*, *Dnes / Aktuální týden*, *Následující týden* a kalendářní rychlý skok na konkrétní datum).
   - **Vizuální rozlišení stavů slotů:**
     - **Volný termín (bílá barva):** Okamžitě identifikovatelné volné časové okno. Kliknutím na slot se rovnou otevírá zjednodušený dialog pro vytvoření rezervace.
     - **Obsazený termín (modrá barva):** Zobrazuje jméno pacienta, orientační délku termínu (15–60 min) a stručnou poznámku k důvodu návštěvy.
     - **Mimo ordinační hodiny (šedá barva):** Doby, kdy lékař v ordinaci neordinuje; systém v těchto časech vizuálně indikuje neaktivitu a neumožňuje kliknutí.
     - **Absence / Nemoc lékaře (oranžová barva):** Zřetelně označený blok nepřítomnosti, aby recepce ihned viděla, že lékař je omluven či nemocen.
   - **Rychlost a ergonomie při telefonickém hovoru:**
     - Blesková odezva bez zdlouhavého načítání celé stránky – data se aktualizují asynchronně (AJAX/Fetch), aby recepční mohla okamžitě reagovat na dotaz pacienta v telefonu.
     - Funkce **„Hledat nejbližší volný termín“**: Asistent umožňující paní Věře na jedno kliknutí nalézt nejbližší volné okno pro konkrétního lékaře nebo v požadované denní době (např. *pouze dopoledne*, *odpoledne*), aniž by musela zdlouhavě listovat týdny dopředu.
   - **Okamžité promítnutí změn:** Jakmile je rezervace zrušena, časový slot se v kalendáři okamžitě vizuálně uvolní (přebarví se do bílé barvy) a je připraven pro nového pacienta.
7. **Měsíční výkaz pro pojišťovny:**
   - Generování souhrnného výkazu za zvolený kalendářní měsíc a vybraného lékaře.
   - Seznam provedených výkonů, četnost a celkový součet bodů pro ušetření dosavadní manuální práce.
8. **Uživatelské nastavení výchozí délky rezervace:**
   - Možnost přímé konfigurace uživatelem (paní Věrou nebo lékařem) v nastavení aplikace.
   - Uživatel si může přímo změnit časový údaj, který se automaticky předvyplňuje v dialogu při zakládání nové rezervace (volba v násobcích 5 minut, výchozí tovární hodnota 15 minut), aniž by byl závislý na zásahu vývojáře.

---

### 2.2 Na čem klient trvá (Obchodní pravidla – vynucená aplikací)

- **Pravidlo 1 – Zákaz kolizí rezervací:**
  Dvě rezervace na stejný čas u stejného lékaře nesmí jít založit za žádných okolností (ani ručně, ani omylem). Validace musí probíhat na úrovni aplikační logiky i databáze (transakce, zamykání, vylučující omezení).
- **Pravidlo 2 – Omezení ordinační dobou:**
  Rezervaci lze vytvořit výhradně v rámci platných ordinačních hodin daného lékaře. Mimo tyto ordinační hodiny systém vytvoření rezervace striktně zablokuje.
- **Pravidlo 3 – Časová kauzalita výkonů:**
  Zdravotní výkon nelze přiřadit k návštěvě, která se dosud neuskutečnila (v budoucnu či neproběhlé).
- **Pravidlo 4 – Nemazatelnost historie pacienta:**
  Historie záznamů pacienta se nesmí fyzicky smazat z databáze („Když se něco stane, musím doložit, co jsme kdy dělali.“). Řešeno principem soft-delete, auditním logem a striktním zákazem kaskádového mazání lékařských dat.

---

### 2.3 Co klient prohodil mimochodem (Ergonomie, UX a budoucí vize)

- **UX pro paní Věru:** Rozhraní musí být maximálně srozumitelné, přímočaré a odolné proti chybám obsluhy („paní Věra s počítačem moc nekamarádí“).
- **Vysoká rychlost odezvy:** Žádné čekání na načítání dat; při vyzvánějícím telefonu musí mít recepční data okamžitě před sebou.
- **Tablet pro lékaře:** Responzivní webové rozhraní, použitelné i na dotykovém tabletu lékaře přímo v ordinaci.
- **Podpora světlého a tmavého režimu (Light & Dark mode):** Kompletní uživatelské rozhraní aplikace podporuje přepínání mezi světlým a tmavým motivem (včetně respektování systémových preferencí uživatele). Režim šetří zrak paní Věry při celodenní práci u monitoru i lékařů v ordinaci, přičemž barevná sémantika slotů diáře (volno, obsazeno, mimo ordinační hodiny, nemoc lékaře) zůstává v obou režimech maximálně kontrastní a čitelná.
- **Online samoobsluha pro pacienty:** Klientka má z online objednávání obavy, ale v budoucnu o něm uvažuje. Architektura backendu musí být navržena přes API tak, aby bylo možné v budoucnu klientský portál jednoduše připojit bez nutnosti refaktoringu jádra systému.

---

## 3. Povinné technické minimum (standard předmětu PPRO)

Projekt splňuje všechna povinná kritéria stanovená sylabem předmětu:
1. **Třívrstvá architektura:**
   - Prezenční vrstva (Web UI / REST API).
   - Aplikační / Byznys vrstva (aplikační služby, doménová pravidla, validační logika).
   - Datová / Perzistentní vrstva (doménové entity, repozitáře, přístup k DB).
   - Závislosti striktně jedním směrem (Prezentace → Aplikace → Doména/Data).
2. **Relační databáze s migracemi:**
   - Relační databáze (např. PostgreSQL) provozovaná v Docker kontejneru.
   - Verzované a reprodukovatelné databázové migrace.
3. **Doménový model:**
   - Minimálně 5 entit: `Patient`, `Doctor`, `Workplace`, `DoctorWorkingHours`, `Appointment`, `MedicalProcedure` (+ vazební entita `AppointmentProcedure`).
   - Minimálně jedna vazba M:N: `Appointment` $\leftrightarrow$ `MedicalProcedure` s doplňkovým atributem `count` (počet provedení) a historickou cenou/body.
4. **Automatizované testování:**
   - Pokrytí jednotkovými (unit) testy pro klíčovou byznys logiku (překryvy, validace ordinačních hodin, výpočet bodů).
   - Integrační testy pro databázovou vrstvu a API endpointy.
5. **Kontejnerizace:**
   - Kompletní a reprodukovatelné spuštění celého systému jedním příkazem `docker compose up`.
6. **Kvalita dat:**
   - Výhradně syntetická testovací data (žádná reálná osobní data pacientů, GDPR).
   - Žádná hesla, klíče ani citlivé konfigurační údaje ve verzovacím systému Git.

---

## 4. Architektonické jádro: Kde se návrh láme

Dle zadání jsou kritickými místy návrhu:
1. **Detekce překrývání termínů:**
   - Výpočet a validace časových intervalů $\langle \text{start}, \text{end} \rangle$.
   - Zajištění atomicity při paralelním požadavku na rezervaci (databázové zámky / transakční izolace), aby dva požadavky nezískaly tentýž slot.
2. **Sémantika zrušené rezervace:**
   - Vyřešení zdánlivého rozporu mezi požadavkem „aby zrušená rezervace zmizela z kalendáře a uvolnila slot“ a požadavkem „mít statistiku, kdo ruší nejčastěji“.
   - Řešeno oddělením do samostatného dedikovaného protokolu zrušení (`CANCELLED_APPOINTMENT`): aktivní slot v kalendáři se uvolní pro nového pacienta a v oddělené knize zrušení vznikne auditní záznam pro statistické vyhodnocení.

---

## 5. Rozhodnutí (Architecture Decision Record – ADR)

Tato sekce zachycuje architektonická a funkční rozhodnutí k otevřeným bodům ze zadání a bude průběžně doplňována o dohody z konzultací a cvičení.

### ADR-01: Délka jednoho termínu rezervace a časový rastr
- **Kontext:** Klientka uvedla, že délka závisí „podle toho, co se dělá“. Není dořešeno, zda má mít diář pevnou mřížku (např. po 15 minutách), nebo zda má mít rezervace vlastní délku, a jak přesně má být rezervace vizuálně vykreslena vůči rastru kalendáře.
- **Rozhodnutí:**
  1. **Základní časová jednotka (5 minut):** Systém pracuje se základním časovým kvantem o kroku **5 minut** (nejmenší atomická jednotka pro maximální flexibilitu). Délka každé rezervace může být libovolným celočíselným násobkem 5 minut (např. 5, 10, 15, 20, 25, 30, 45, 60 minut).
  2. **Časový rastr mřížky (15 minut):** Mřížka kalendáře se pro přehlednost paní Věry vykresluje v 15minutových časových řádcích (07:00, 07:15, 07:30...).
  3. **Vizuální věrnost rezervace skutečnému času (Proporcionální vykreslení):**
     - Rezervace v kalendáři nezabírá celý pevný blok buněk po násobcích 15 minut (např. 20minutová rezervace nesmí zabírat dva celé 15minutové bloky, tj. 30 minut).
     - Karta rezervace je v rámci časového sloupce dne vykreslena **proporcionálně podle své skutečné doby trvání a přesného času začátku** (např. přes CSS absolutní/relativní pozicování: výška karty odpovídá přesně délce rezervace v minutách a její horní odsazení odpovídá přesnému času začátku).
     - Volná časová okna (např. zbývajících 10 minut po 20minutové schůzce začínající v 08:00) zůstávají vizuálně volná a klikatelná pro další rezervace.
  4. **Tovární předvyplnění (15 minut):** V rezervačním formuláři pro recepci je z výroby nastavena výchozí předvyplněná hodnota 15 minut (běžná standardní kontrola).
  5. **Možnost změny předvyplněné doby přímo uživatelem:** Systém explicitně umožňuje personálu (recepci / lékaři) tuto předvyplněnou hodnotu **přímo změnit v nastavení systému** (např. trvale přenastavit na 10, 20 či 30 minut) tak, aby rozhraní plně odpovídalo zvyklostem konkrétní ordinace.
  6. **Ad-hoc úprava při zakládání:** Při zakládání konkrétního termínu má recepční možnost nabízenou délku jednorázově přepsat.
- **Odůvodnění:**
  Základní 5minutový rastr poskytuje lékařům flexibilitu pro krátké procedury (odběry, očkování, rychlé kontroly) i delší specializovaná vyšetření, aniž by docházelo k umělému blokování zbytečně dlouhých slotů. Proporcionální vykreslení karet rezervací nad 15minutovou vodicí mřížkou dává personálu okamžitý a realistický přehled o skutečném vytížení ordinace, odstraňuje vizuální zkreslení délky schůzek a umožňuje efektivně využívat i kratší časová okna.

### ADR-02: Kdo zakládá rezervaci (Recepce vs. Pacient)
- **Kontext:** Klientka nejprve řekla, že rezervace zadává výhradně recepce, ale následně zmínila možnost internetového objednávání pacientů.
- **Rozhodnutí:**
  V primární fázi systém implementuje rozhraní **výhradně pro recepci (paní Věru)**. Byznys logika rezervací a detekce kolizí však bude zapouzdřena v aplikační službě za jednotným REST API.
- **Odůvodnění:**
  Návrh chrání klíčovou potřebu paní Věry (rychlost, jednoduchost). Díky čisté vrstvě API bude v budoucnu možné doprogramovat pacientský veřejný portál jako samostatného klienta bez zásahu do doménového jádra.

### ADR-03: Životní cyklus a sémantika zrušené rezervace
- **Kontext:** Klientka chce, aby zrušená rezervace „zmizela z diáře“ (uvolnila místo pro jiného pacienta), ale zároveň požaduje statistiku nespolehlivých pacientů („paní Krátká nepřišla pětkrát“).
- **Rozhodnutí:**
  Proces zrušení rezervace bude implementován přes **samostatnou dedikovanou entitu `CancelledAppointment` (Kniha zrušených rezervací)**, která je zcela oddělena od tabulky aktivních rezervací:
  1. Při zrušení termínu systém vytvoří záznam v tabulce `cancelled_appointments`, který uchová kompletní snapshot:
     - `appointment_date_time` (plánovaný čas termínu),
     - `booked_at` (čas vytvoření původní rezervace),
     - `cancelled_at` (přesný čas provedení zrušení),
     - `patient_first_name`, `patient_last_name` a `patient_insurance_id` (jméno, příjmení a rodné číslo pacienta),
     - `doctor_id` a `cancellation_reason` (ošetřující lékař a volitelný důvod).
  2. Původní rezervace se z tabulky aktivních rezervací `appointments` odstraní (nebo uvolní), takže slot v diáři lékaře je okamžitě volný a připravený k obsazení novým pacientem.
  3. Nad tabulkou `cancelled_appointments` je postaven jednoduchý agregační report (přehled nespolehlivých pacientů), který zobrazuje seskupený počet zrušení za vybrané období (např. aktuální rok) s možností rozkliknutí jednotlivých událostí.
- **Odůvodnění:**
  Oddělení zrušených termínů do samostatné tabulky zajišťuje stoprocentní čistotu kalendáře a vyhledávání volných slotů (diář neobsahuje žádné neaktivní záznamy), eliminuje riziko chybného započtení do výkazů a zároveň garantuje bleskové dotazování na statistiku rušení bez zatěžování hlavní transakční tabulky rezervací.

### ADR-04: Jednoznačná totožnost pacienta a eliminace duplicit
- **Kontext:** V ordinaci se stává, že „paní Nováková je v diáři třikrát“. Klientka nespecifikovala unikátní klíč ani reakci na duplicitu.
- **Rozhodnutí:**
  Jednoznačným identifikátorem pacienta v systému bude **číslo pojištěnce (rodné číslo bez lomítka)**, které má v databázi unikátní index (`UNIQUE`). Při zakládání nového pacienta systém navíc provádí kontrolu shody na kombinaci `Příjmení + Telefon`. V případě nalezení existující shody aplikace recepční zobrazí výstrahu s možností vybrat stávajícího pacienta, místo vytvoření duplikátu.
- **Odůvodnění:**
  Zabraňuje vzniku vícenásobných karet téhož pacienta a garantuje integritu zdravotnické historie.

### ADR-05: Řešení nemoci / nepřítomnosti lékaře
- **Kontext:** Pokud lékař onemocní, klientka neví, jak má systém reagovat (hromadně zrušit, přesunout, obvolat).
- **Rozhodnutí:**
  Bude implementována funkce **„Nahlásit nepřítomnost lékaře“** pro zadaný časový interval (`DoctorAbsence`). Systém:
  1. Zablokuje dané období proti novým rezervacím.
  2. Označí dotčené rezervace příznakem `DOCTOR_UNAVAILABLE` (nebo nabídne jejich hromadné převedení do stavu k řešení).
  3. Recepční paní Věře vygeneruje přehledný **krizový seznam pacientů k obvolání** se jmény, telefonními čísly a původními časy, doplněný o asistenta pro přesun k jinému ordinujícímu lékaři jedním kliknutím.
- **Odůvodnění:**
  Systém nepřeplánuje pacienty automaticky bez jejich vědomí (což by vedlo k chaosu v čekárně), ale poskytne paní Věře maximální servis pro bleskové vyřešení situace.

---

## 6. Doménový a datový model

Datový model byl navržen tak, aby přísně plnil požadavky klienta i kritéria PPRO (minimálně 5 entit, alespoň jedna vazba M:N, transakční bezpečnost).

### 6.1 Relační schéma (ER Diagram)

```mermaid
erDiagram
    WORKPLACE ||--o{ DOCTOR_WORKING_HOURS : "má rozvrh"
    WORKPLACE ||--o{ APPOINTMENT : "probíhá v"
    DOCTOR ||--o{ DOCTOR_WORKING_HOURS : "ordinuje v"
    DOCTOR ||--o{ DOCTOR_ABSENCE : "má evidovanou absenci"
    DOCTOR ||--o{ APPOINTMENT : "ošetřuje"
    DOCTOR ||--o{ CANCELLED_APPOINTMENT : "byl plánován u"
    PATIENT ||--o{ APPOINTMENT : "je objednán na"
    PATIENT ||--o{ CANCELLED_APPOINTMENT : "má v historii zrušení"
    APPOINTMENT ||--|{ APPOINTMENT_PROCEDURE : "obsahuje"
    MEDICAL_PROCEDURE ||--o{ APPOINTMENT_PROCEDURE : "je vykázán v"

    WORKPLACE {
        uuid id PK
        string name
        string address
        boolean is_active
    }

    DOCTOR {
        uuid id PK
        string first_name
        string last_name
        string title
        string phone
        string email
        string color_code
        boolean is_active
    }

    DOCTOR_WORKING_HOURS {
        uuid id PK
        uuid doctor_id FK
        uuid workplace_id FK
        int day_of_week
        time start_time
        time end_time
        date valid_from
        date valid_to
    }

    DOCTOR_ABSENCE {
        uuid id PK
        uuid doctor_id FK
        timestamp start_time
        timestamp end_time
        string reason
        boolean is_resolved
    }

    PATIENT {
        uuid id PK
        string insurance_id UK "Rodné číslo / ident. pojištěnce"
        string first_name
        string last_name
        int birth_year
        string phone
        string email
        string insurance_company_code
        text note
        boolean is_deleted
        timestamp created_at
    }

    APPOINTMENT {
        uuid id PK
        uuid doctor_id FK
        uuid patient_id FK
        uuid workplace_id FK
        timestamp start_time
        timestamp end_time
        string status "PLANNED | COMPLETED | NO_SHOW"
        text reason_for_visit
        text doctor_notes
        timestamp created_at
        timestamp updated_at
    }

    CANCELLED_APPOINTMENT {
        uuid id PK
        uuid patient_id FK "Vazba na kartu pacienta"
        uuid doctor_id FK "Vazba na lékaře"
        timestamp appointment_date_time "Čas, na kdy byla rezervace"
        timestamp booked_at "Čas vytvoření původní rezervace"
        timestamp cancelled_at "Čas provedení zrušení"
        string patient_first_name "Jméno pacienta v době zrušení"
        string patient_last_name "Příjmení pacienta v době zrušení"
        string patient_insurance_id "Rodné číslo pacienta"
        string cancellation_reason "Důvod zrušení"
    }

    MEDICAL_PROCEDURE {
        uuid id PK
        string code UK "Kód výkonu VZP"
        string name
        int points "Bodové ohodnocení"
        text description
        boolean is_active
    }

    APPOINTMENT_PROCEDURE {
        uuid id PK
        uuid appointment_id FK
        uuid procedure_id FK
        int count "Počet provedení (např. 3x)"
        int points_per_unit "Historický snapshot bodů"
        timestamp recorded_at
    }
```

---

### 6.2 Popis doménových entit a tabulek

#### 1. `WORKPLACE` (Pracoviště)
- Reprezentuje jednotlivá pracoviště / pobočky praxe (výchozím stavem je samotná Ordinace Na Vyhlídce).
- Slouží jako čistá architektonická příprava pro budoucí škálování praxe na více fyzických poboček (multi-branch podpora), přičemž ordinační hodiny i rezervace jsou vztaženy k danému pracovišti.

#### 2. `DOCTOR` (Lékař)
- Evidence lékařů na částečný úvazek.
- Atribut `color_code` slouží pro barevné odlišení v kalendářním týdenním přehledu pro paní Věru.

#### 3. `DOCTOR_WORKING_HOURS` (Ordinační hodiny)
- Definuje týdenní rozvrh lékaře pro jednotlivé dny v týdnu (`day_of_week` 1–7) a časový interval (`start_time`, `end_time`).
- Vazba na `workplace_id` určuje, kde lékař v daný čas ordinuje.

#### 4. `DOCTOR_ABSENCE` (Absence / Nemoc lékaře)
- Eviduje plánovanou i náhlou nepřítomnost lékaře (dovolená, nemoc, školení).
- Slouží algoritmu pro zneplatnění časových oken a sestavení seznamu ohrožených pacientů k obvolání.

#### 5. `PATIENT` (Pacient)
- Základní karta pacienta.
- `insurance_id` (rodné číslo bez lomítka) je unikátní klíč (`UNIQUE INDEX`), který brání duplicitám.
- Indexy nad poli `last_name` a `phone` pro bleskové fulltextové dohledání během vyzvánění telefonu.
- Zásada **nemazatelnosti historie**: Příznak `is_deleted` pro soft-delete; nikdy nedochází k fyzickému mazání záznamů.

#### 6. `APPOINTMENT` (Rezervace / Návštěva)
- Centrální entita zachycující aktivní naplánovaný nebo uskutečněný termín.
- Časové vymezení: `start_time` a `end_time` (interval zarovnaný na násobky 5 minut; v UI výchozí předvyplněná délka 15 minut).
- Životní cyklus řízený stavem `status` (`PLANNED`, `COMPLETED`, `NO_SHOW`).
- Databázový zámek a index proti překryvu: viz sekce 8.1.
- Při zrušení termínu se data z této tabulky bezpečně přenesou do `CANCELLED_APPOINTMENT` a slot se okamžitě uvolní.

#### 7. `CANCELLED_APPOINTMENT` (Kniha zrušených rezervací)
- Samostatná auditní evidence zrušených termínů oddělená od aktivního diáře.
- Uchovává kompletní časový a personální snapshot: plánovaný čas návštěvy (`appointment_date_time`), čas vytvoření původní rezervace (`booked_at`), čas zrušení (`cancelled_at`), jméno, příjmení a rodné číslo (`patient_insurance_id`).
- Slouží jako optimalizovaný zdroj pro rychlé přehledy a statistiky nespolehlivých pacientů bez nutnosti složitého prohledávání aktivních návštěv.

#### 8. `MEDICAL_PROCEDURE` (Číselník výkonů)
- Číselník standardizovaných zdravotních výkonů dle sazebníku pojišťoven.
- Každý výkon má unikátní `code`, `name` a bodovou hodnotu `points`.

#### 9. `APPOINTMENT_PROCEDURE` (M:N vazba návštěva ↔ výkon)
- Spojovací tabulka řešící povinnou vazbu M:N.
- Doplňkový atribut `count` umožňuje evidovat násobné výkony (např. 3 injekce během jedné návštěvy).
- Atribut `points_per_unit` ukládá neměnný historický snapshot bodové hodnoty v čase výkonu (zajišťuje auditní stabilitu starých výkazů i při změně sazebníku).

---

## 7. Softwarová architektura a vrstvení

Projekt striktně implementuje **třívrstvou architekturu** s jednosměrným tokem závislostí dle požadavků PPRO.

### 7.1 Diagram třívrstvé architektury

```mermaid
graph TD
    subgraph Presentation_Layer ["Prezenční vrstva (Web & REST API)"]
        UI["Web UI (Jednoduché rozhraní pro recepci a tablet)"]
        API["REST API Kontrolery / Endpointy"]
        DTO["Request / Response DTOs & Validátory"]
        UI -->|HTTP / JSON| API
        API --> DTO
    end

    subgraph Application_Layer ["Aplikační / Byznys vrstva"]
        AppServices["Aplikační služby (AppointmentService, PatientService, ReportService)"]
        DomainRules["Byznys validace (NoOverlapValidator, WorkingHoursValidator)"]
        Interfaces["Rozhraní repozitářů (IRepository, IUnitOfWork)"]
        AppServices --> DomainRules
        AppServices --> Interfaces
    end

    subgraph Persistence_Layer ["Doménová a perzistentní vrstva"]
        Entities["Doménové entity (Appointment, Patient, Doctor...)"]
        DbContext["ORM / DbContext (Entity Framework / Dapper / SQL)"]
        Migrations["Verzované databázové migrace"]
        Repositories["Implementace repozitářů"]
        Repositories --> DbContext
        DbContext --> Entities
        DbContext --> Migrations
    end

    subgraph Infrastructure ["Infrastruktura"]
        Postgres[(PostgreSQL v Docker kontejneru)]
        DbContext -->|SQL / Connection Pool| Postgres
    end

    %% Jednosměrné toky závislostí
    API -->|Volá metody služeb| AppServices
    Interfaces -.->|Implementováno v| Repositories
```

### 7.2 Zodpovědnosti jednotlivých vrstev

1. **Prezenční vrstva (Presentation Layer):**
   - Rychlé, intuitivní uživatelské rozhraní optimalizované pro recepční paní Věru (velké kontrastní prvky, rychlé klávesové zkratky, okamžité vyhledávání).
   - REST API endpointy přijímající HTTP požadavky, provádějící syntaxovou validaci vstupních DTO a mapující výsledky do JSON.
   - Neobsahuje žádnou byznys logiku.

2. **Aplikační a byznys vrstva (Application / Business Layer):**
   - Mozek celého systému – vynucuje všechna obchodní pravidla specifikovaná klientem.
   - Detekuje překryvy termínů před založením rezervace.
   - Validuje, zda termín spadá do platných ordinačních hodin daného lékaře.
   - Řídí transakce a stavové přechody rezervací.
   - Zajišťuje agregaci bodů pro měsíční výkazy.

3. **Perzistentní a doménová vrstva (Domain & Persistence Layer):**
   - Definuje čisté datové modely a vztahy mezi nimi.
   - Spravuje databázové relace, migrace a integritní omezení.
   - Implementuje repozitáře izolující databázovou technologii od byznys logiky.

---

## 8. Klíčové algoritmy a byznys logika

### 8.1 Algoritmus detekce a prevence překryvů rezervací

Kritickým požadavkem je: *„Dvě rezervace na stejný termín u stejného lékaře nesmí jít založit. Ani omylem, ani ručně.“*

#### Matematická formulace překryvu
Dva časové intervaly $\langle S_1, E_1)$ a $\langle S_2, E_2)$ se překrývají právě tehdy, když platí:
$$\max(S_1, S_2) < \min(E_1, E_2) \iff S_1 < E_2 \land S_2 < E_1$$

#### Dvoustupňová ochrana:
1. **Aplikační validace:**
   Před uložením nové rezervace služba `AppointmentService` provede dotaz do databáze v rámci transakce:
   ```sql
   SELECT COUNT(*) 
   FROM appointments 
   WHERE doctor_id = :doctorId 
     AND status = 'PLANNED'
     AND start_time < :newEndTime 
     AND end_time > :newStartTime;
   ```
   Pokud je výsledek $> 0$, požadavek je okamžitě odmítnut s chybovou hláškou *„Vybraný čas koliduje s existující rezervací.“*

2. **Databázové vylučující omezení (Exclusion Constraint v PostgreSQL):**
   Jako absolutní pojistka proti race-condition při paralelních požadavcích slouží nativní index s GiST operátorem:
   ```sql
   ALTER TABLE appointments 
   ADD CONSTRAINT no_overlapping_appointments 
   EXCLUDE USING gist (
       doctor_id WITH =,
       tsrange(start_time, end_time) WITH &&
   ) WHERE (status = 'PLANNED');
   ```
   Toto pravidlo fyzicky znemožňuje zapsat překrývající se aktivní rezervaci do databáze i při souběhu vláken.

---

### 8.2 Algoritmus generování volných slotů diáře

Funkce pro týdenní přehled lékaře generuje časové bloky se základním rastrem 5 minut (přičemž rezervační dialog primárně nabízí výchozí 15minutové okno):

1. **Načtení ordinační doby:** Pro zadaného lékaře a den v týdnu se vyhledá platný rozvrh v `DOCTOR_WORKING_HOURS` pro dané pracoviště.
2. **Generování bázových slotů:** Interval od `start_time` do `end_time` se rozdělí na 5minutové úseky $[T_i, T_i + 5\text{ min})$.
3. **Odečtení absencí:** Všechny sloty, které zasahují do evidované nepřítomnosti lékaře (`DOCTOR_ABSENCE`), jsou označeny jako `UNAVAILABLE_DOCTOR_ABSENT`.
4. **Odečtení existujících rezervací:** Sloty překrývající se s jakoukoliv rezervací ve stavu `PLANNED` jsou označeny jako `OCCUPIED` (s odkazem na rezervaci pro recepci).
5. **Výstup:** Zbývající sloty jsou označeny jako `AVAILABLE` a připraveny k okamžitému výběru pro objednání.

---

### 8.3 Algoritmus řešení výpadku / nemoci lékaře

Pokud lékař onemocní:
1. Recepce zadá lékaře a období nemoci (od–do).
2. Vytvoří se záznam v tabulce `DOCTOR_ABSENCE`.
3. Systém provede výběr všech dotčených rezervací:
   ```sql
   SELECT a.*, p.first_name, p.last_name, p.phone 
   FROM appointments a
   JOIN patients p ON a.patient_id = p.id
   WHERE a.doctor_id = :doctorId
     AND a.status = 'PLANNED'
     AND a.start_time >= :absenceStart 
     AND a.end_time <= :absenceEnd
   ORDER BY a.start_time ASC;
   ```
4. Rezervace jsou označeny příznakem potřeby řešení.
5. Recepční paní Věře se vygeneruje přehledný **krizový seznam pro obvolání**, kde jedním klikem po telefonátu pacienta termín buď přeplánuje k jinému lékaři, nebo bezpečně zruší.

---

### 8.4 Algoritmus měsíčního vyúčtování výkonů

Nahrazuje zdlouhavý podvečer paní Věry:
1. Vstup: `doctorId`, `year`, `month`.
2. Filtrují se výhradně uskutečněné návštěvy (`status = 'COMPLETED'`) v daném měsíci:
   ```sql
   SELECT 
       mp.code AS procedure_code,
       mp.name AS procedure_name,
       SUM(ap.count) AS total_count,
       mp.points AS points_per_unit,
       SUM(ap.count * ap.points_per_unit) AS total_points
   FROM appointments a
   JOIN appointment_procedures ap ON a.id = ap.appointment_id
   JOIN medical_procedures mp ON ap.procedure_id = mp.id
   WHERE a.doctor_id = :doctorId
     AND a.status = 'COMPLETED'
     AND EXTRACT(YEAR FROM a.start_time) = :year
     AND EXTRACT(MONTH FROM a.start_time) = :month
   GROUP BY mp.code, mp.name, mp.points
   ORDER BY mp.code ASC;
   ```
3. Výstup obsahuje souhrnný počet bodů za lékaře i detailní rozpis jednotlivých kódů pro pojišťovnu s možností exportu (PDF / CSV).

---

### 8.5 Algoritmus zrušení rezervace a statistika nespolehlivosti

#### 1. Průběh zrušení rezervace v transakci:
1. Recepční potvrdí zrušení rezervace pacienta (např. po telefonátu).
2. V rámci jediné atomické databázové transakce proběhne:
   - Zápis do oddělené evidence `cancelled_appointments`:
     ```sql
     INSERT INTO cancelled_appointments (
         id, patient_id, doctor_id, appointment_date_time, booked_at, cancelled_at, 
         patient_first_name, patient_last_name, patient_insurance_id, cancellation_reason
     )
     SELECT 
         gen_random_uuid(), a.patient_id, a.doctor_id, a.start_time, a.created_at, NOW(),
         p.first_name, p.last_name, p.insurance_id, :reason
     FROM appointments a
     JOIN patients p ON a.patient_id = p.id
     WHERE a.id = :appointmentId;
     ```
   - Odstranění původní rezervace z aktivní tabulky `appointments`:
     ```sql
     DELETE FROM appointments WHERE id = :appointmentId;
     ```
3. Termín v diáři lékaře se okamžitě uvolní pro novou rezervaci.

#### 2. Agregace a přehled nespolehlivých pacientů:
Generování přehledu „kdo a kolikrát letos zrušil termín“:
```sql
SELECT 
    patient_insurance_id,
    patient_first_name,
    patient_last_name,
    COUNT(*) AS total_cancellations,
    MAX(cancelled_at) AS last_cancelled_at
FROM cancelled_appointments
WHERE EXTRACT(YEAR FROM cancelled_at) = :year
GROUP BY patient_insurance_id, patient_first_name, patient_last_name
ORDER BY total_cancellations DESC, patient_last_name ASC;
```
Tento jednoduchý agregovaný pohled umožňuje paní Věře na jedno kliknutí vidět pacienty s opakovaným rušením (např. paní Krátká – 5×) a v detailu si rozkliknout přesné časy původních termínů, datum vytvoření i okamžik zrušení.

---

## 9. Návrh REST API rozhraní

| Metoda | Endpoint | Popis |
| :--- | :--- | :--- |
| `GET` | `/api/patients?search={query}` | Bleskové vyhledání pacienta podle příjmení nebo telefonu |
| `GET` | `/api/patients/{id}` | Detail pacienta včetně historie návštěv a zrušení |
| `POST` | `/api/patients` | Založení nového pacienta (s kontrolou duplicity rodného čísla) |
| `GET` | `/api/doctors` | Seznam lékařů ordinace včetně barevného kódu |
| `GET` | `/api/doctors/{id}/working-hours` | Ordinační hodiny vybraného lékaře po dnech a pracovištích |
| `GET` | `/api/calendar/slots?doctorId={id}&date={date}` | Získání vygenerovaných volných a obsazených slotů pro daný den/týden |
| `POST` | `/api/appointments` | Vytvoření nové rezervace (s validací překryvů a ordinační doby) |
| `POST` | `/api/appointments/{id}/cancel` | Zrušení rezervace (zápis snapshotu do oddělené knihy zrušení a uvolnění slotu) |
| `PATCH` | `/api/appointments/{id}/complete` | Označení návštěvy jako proběhlé |
| `POST` | `/api/appointments/{id}/procedures` | Záznam provedených výkonů z číselníku s násobností (pouze pro proběhlou návštěvu) |
| `GET` | `/api/reports/monthly?doctorId={id}&year={y}&month={m}` | Generování měsíčního výkazu výkonů a bodů pro pojišťovny |
| `GET` | `/api/reports/cancellations?year={year}` | Agregovaný přehled nespolehlivých pacientů (kdo a kolikrát zrušil) |
| `GET` | `/api/reports/cancellations/patient/{insuranceId}` | Detail zrušených termínů konkrétního pacienta |
| `POST` | `/api/doctors/{id}/absences` | Nahlášení nemoci lékaře a vygenerování seznamu pacientů k obvolání |

---

## 10. Doporučený technologický stack

Pro splnění všech formálních požadavků předmětu PPRO a zajištění maximální spolehlivosti a ergonomie je navržen následující stack:

- **Backend:** **.NET 9 / ASP.NET Core Web API** (případně Spring Boot / Node.js TypeScript)
  - Silná typová kontrola, špičkový výkon (okamžitá odezva při vyzvánějícím telefonu).
  - **Entity Framework Core:** Verzované migrace, robustní LINQ dotazování, transakční bezpečnost.
- **Databáze:** **PostgreSQL 16**
  - Robustní relační databáze provozovaná v Docker kontejneru.
  - Podpora pokročilých GiST indexů pro vyloučení překryvů intervalů (`tsrange`).
- **Frontend:** **Moderní Web SPA (React + TypeScript + Vite nebo ASP.NET Razor Pages)**
  - Reaktivní, přehledné a bleskurychlé UI navržené přesně na míru paní Věře (žádné zdlouhavé načítání celých stránek).
  - Plná responzivita s podporou dotykových tabletů pro lékaře.
- **Kontejnerizace:** **Docker & Docker Compose**
  - Zajišťuje kompletní a reprodukovatelné sestavení i spuštění celého ekosystému jedním příkazem.
- **Testy:** **xUnit / NUnit & Moq** (Unit testy validačních algoritmů, integrační testy API endpointů).

---

## 11. Instalace, spuštění a testování

### 11.1 Požadavky na prostředí
- Nainstalovaný [Docker Desktop](https://www.docker.com/) podporující `docker compose`.
- Git pro správu verzí.

### 11.2 Spuštění celého systému jedním příkazem
Celé řešení (databáze, migrace, backend API i frontend) se spouští standardním příkazem:
```bash
docker compose up --build
```
Po nastartování je systém automaticky dostupný na:
- Webová aplikace (Recepce): `http://localhost:3000` (nebo `http://localhost:5000`)
- Interaktivní dokumentace REST API (Swagger): `http://localhost:5000/swagger`

### 11.3 Syntetická data (Seeding)
Součástí inicializace je automatický seeding realistických, ale **striktně syntetických dat**:
- 3 testovací lékaři se vzájemně se doplňujícími ordinačními hodinami.
- Číselník standardních zdravotních výkonů VZP.
- Kmen cca 900 synteticky vygenerovaných pacientů (s platnými formáty fiktivních rodných čísel a telefonů).
- Vzorová historie návštěv a zrušených termínů pro ověření statistiky nespolehlivých pacientů i měsíčních výkazů.

### 11.4 Spuštění testů
Spuštění sady automatizovaných testů ověřujících obchodní pravidla:
```bash
dotnet test
```

---

## 12. Záznam budoucích změn a dohod s klientem

*Tento oddíl slouží pro chronologický záznam změn požadavků vzešlých z konzultací a cvičení:*
- **28. září 2026:** Zveřejněno výchozí zadání (verze 1) pro zimní semestr 2026/2027.
- **5. října 2026:** Upřesnění sémantiky rušení rezervací: Zrušená rezervace vytváří samostatný záznam v oddělené knize zrušení (obsahuje plánovaný čas termínu, čas původní rezervace, čas zrušení, jméno, příjmení a rodné číslo). Slot se z diáře uvolní a systém poskytuje dedikovaný agregovaný přehled pacientů s četností rušení.
- **5. října 2026:** Požadavek na podporu světlého a tmavého režimu (Light & Dark mode) pro celou webovou aplikaci (ergonomie pro recepční i lékaře, zachování kontrastu stavových barev slotů).
- **5. října 2026:** Revize ADR-01 (délka termínu a rastr diáře): Základní časová jednotka nastavena na 5 minut (flexibilní plánování v násobcích 5 min), v rezervačním dialogu pro paní Věru zůstává jako výchozí předvyplněná hodnota 15 minut.
- **5. října 2026:** Uživatelská konfigurace výchozí délky termínu: Výchozí předvyplněnou dobu rezervace si může personál přímo v nastavení systému změnit podle svých preferencí (v násobcích 5 minut).
- **23. listopadu 2026:** Upřesnění vizualizace rezervací v kalendáři (ADR-01 revize 2): Mřížka diáře si zachovává přehledný 15minutový vizuální rastr pro snadnou orientaci personálu. Rezervace jsou však vykreslovány proporcionálně podle své skutečné délky (např. 20minutová rezervace má vizuální výšku přesně 20 minut a nezabírá uměle celé dva 15minutové bloky / 30 minut). Zbývající čas v rámci bloku zůstává vizuálně volný pro další plánování.
- **30. listopadu 2026:** Implementace proporcionálního vykreslování rezervací v kalendáři dokončena (`CalendarSlotDto.Appointments`, `renderAppointmentCards`, `.appointment-card` včetně kompaktního režimu pro 5–10min bloky). V rámci jednoho 15minutového řádku mřížky lze nyní zobrazit více krátkých rezervací za sebou a zbývající volné 5minutové úseky zůstávají přímo klikatelné.
