# Ordinace Na Vyhlídce – Rezervační systém ordinace

> **Semestrální projekt předmětu Pokročilé programování (PPRO)**  
> **Fakulta informatiky a managementu, Univerzita Hradec Králové (FIM UHK)**  
> **Akademický rok / semestr:** ZS 2026/2027  
> **Zadání:** Varianta A – Rezervace v ordinaci  
> **Klient:** MUDr. Jana Hrubá, Ordinace Na Vyhlídce  

---

## 1. Úvod a kontext projektu

Tento projekt řeší vývoj komplexního rezervačního a evidenčního systému pro soukromou lékařskou praxi **Ordinace Na Vyhlídce**, kterou vede **MUDr. Jana Hrubá**.

### 1.1 Současný stav (As-Is)
- **Provoz ordinace:** V ordinaci působí celkem 3 lékaři na částečné úvazky a paní Věra na recepci.
- **Klientská základna:** Přibližně 900 registrovaných pacientů, z nichž polovina dochází na pravidelné kontroly.
- **Současná praxe:**
  - Využívá se papírový diář na recepci s ručními tužkovými zápisy.
  - Při telefonátu pacienta musí paní Věra listovat diářem a složitě hledat volné termíny.
  - V případě nemoci lékaře je nutné ručně dohledávat a obvolávat celý seznam objednaných pacientů.
  - Na konci měsíce paní Věra ručně přepisuje vykázané zdravotní výkony do tabulky pro zdravotní pojišťovny, což jí pravidelně zabere celý jeden podvečer.
  - **Kritický problém:** Za poslední rok došlo minimálně dvakrát k situaci, kdy na stejný čas seděli v čekárně dva pacienti (kolize / double booking). Klientka to označuje za nepřijatelnou ostudu ordinace.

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
   - Okamžité vyhledávání podle příjmení nebo telefonního čísla (údaje, které pacient sděluje do telefonu).
2. **Lékaři a ordinační hodiny:**
   - Evidence lékařů ordinace.
   - Definice ordinačních hodin pro každého lékaře zvlášť (různé dny a časy).
   - Podpora více pracovišť / adres – jeden z lékařů ordinuje v úterý odpoledne na jiné adrese, kde se přes tento systém objednávat nesmí.
3. **Rezervace na konkrétní termín u konkrétního lékaře:**
   - Rezervaci zadává recepce (paní Věra) na konkrétní čas k vybranému lékaři.
   - Součástí rezervace je textová poznámka specifikující důvod návštěvy pacienta.
4. **Záznam o návštěvě a provedených výkonech:**
   - Při fyzickém příchodu pacienta se zaznamená uskutečnění návštěvy a soupis provedených výkonů.
   - Výkony se vybírají z číselníku výkonů (kód výkonu, název, bodové ohodnocení).
   - Vazba M:N mezi návštěvou a výkony – v rámci jedné návštěvy probíhá více výkonů a stejný výkon se opakuje u mnoha návštěv.
   - Možnost zadat počet / násobnost výkonu (např. 3× aplikace).
5. **Zrušení rezervace a statistika nespolehlivosti:**
   - Zaznamenání zrušení termínu pacientem (např. telefonická omluva).
   - Sledování pacientů s častým rušením termínů (např. přehled „kdo letos zrušil kolikrát“).
6. **Přehled volných termínů (Týdenní kalendář):**
   - Zobrazení volných a obsazených časových oken pro zvoleného lékaře a týden.
   - Stěžejní a nejčastěji využívaná funkce recepce pro rychlé odbavení volajícího pacienta.
7. **Měsíční výkaz pro pojišťovny:**
   - Generování souhrnného výkazu za zvolený kalendářní měsíc a vybraného lékaře.
   - Seznam provedených výkonů, četnost a celkový součet bodů pro ušetření dosavadní manuální práce.

---

### 2.2 Na čem klient trvá (Obchodní pravidla – vynucená aplikací)

- **Pravidlo 1 – Zákaz kolizí rezervací:**
  Dvě rezervace na stejný čas u stejného lékaře nesmí jít založit za žádných okolností (ani ručně, ani omylem). Validace musí probíhat na úrovni aplikační logiky i databáze (transakce, zamykání, vylučující omezení).
- **Pravidlo 2 – Omezení ordinační dobou:**
  Rezervaci nelze založit mimo platné ordinační hodiny daného lékaře ani na externím neobjednatelném pracovišti.
- **Pravidlo 3 – Časová kauzalita výkonů:**
  Zdravotní výkon nelze přiřadit k návštěvě, která se dosud neuskutečnila (v budoucnu či neproběhlé).
- **Pravidlo 4 – Nemazatelnost historie pacienta:**
  Historie záznamů pacienta se nesmí fyzicky smazat z databáze („Když se něco stane, musím doložit, co jsme kdy dělali.“). Řešeno principem soft-delete, auditním logem a striktním zákazem kaskádového mazání lékařských dat.

---

### 2.3 Co klient prohodil mimochodem (Ergonomie, UX a budoucí vize)

- **UX pro paní Věru:** Rozhraní musí být maximálně srozumitelné, přímočaré a odolné proti chybám obsluhy („paní Věra s počítačem moc nekamarádí“).
- **Vysoká rychlost odezvy:** Žádné čekání na načítání dat; při vyzvánějícím telefonu musí mít recepční data okamžitě před sebou.
- **Tablet pro lékaře:** Responzivní webové rozhraní, použitelné i na dotykovém tabletu lékaře přímo v ordinaci.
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
   - Minimálně 5 entit: `Patient`, `Doctor`, `WorkingHours` / `Workplace`, `Appointment`, `MedicalProcedure` (+ vazební entita `AppointmentProcedure`).
   - Minimálně jedna vazba M:N: `Appointment` $\leftrightarrow$ `MedicalProcedure` s doplňkovým atributem `count` (počet provedení).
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

---

## 5. Rozhodnutí (Architecture Decision Record – ADR)

Tato sekce zachycuje architektonická a funkční rozhodnutí k otevřeným bodům ze zadání a bude průběžně doplňována o dohody z konzultací a cvičení.

### ADR-01: Délka jednoho termínu rezervace
- **Kontext:** Klientka uvedla, že délka závisí „podle toho, co se dělá“. Není dořešeno, zda má mít diář pevnou mřížku (např. po 15 minutách), nebo zda má mít rezervace vlastní délku.
- **Rozhodnutí:**
  Diář bude postaven na základní časové mřížce o kroku **15 minut** (nejmenší atomická jednotka). Každá rezervace bude mít explicitní počáteční čas (`StartTime`) a koncový čas (`EndTime`), přičemž délka rezervace bude vždy celočíselným násobkem 15 minut (standardně 15, 30, 45 nebo 60 minut podle zvoleného typu návštěvy/vyšetření).
- **Odůvodnění:**
  Umožňuje přehlednou vizualizaci v týdenním kalendáři pro paní Věru (pevná mřížka) a zároveň dává flexibilitu pro delší výkony bez fragmentace diáře na nezarovnané časy.

### ADR-02: Kdo zakládá rezervaci (Recepce vs. Pacient)
- **Kontext:** Klientka nejprve řekla, že rezervace zadává výhradně recepce, ale následně zmínila možnost internetového objednávání pacientů.
- **Rozhodnutí:**
  V primární fázi systém implementuje rozhraní **výhradně pro recepci (paní Věru)**. Byznys logika rezervací a detekce kolizí však bude zapouzdřena v aplikační službě za jednotným REST API.
- **Odůvodnění:**
  Návrh chrání klíčovou potřebu paní Věry (rychlost, jednoduchost). Díky čisté vrstvě API bude v budoucnu možné doprogramovat pacientský veřejný portál jako samostatného klienta bez zásahu do doménového jádra.

### ADR-03: Životní cyklus a sémantika zrušené rezervace
- **Kontext:** Klientka chce, aby zrušená rezervace „zmizela z diáře“ (uvolnila místo pro jiného pacienta), ale zároveň požaduje statistiku nespolehlivých pacientů („paní Krátká nepřišla pětkrát“).
- **Rozhodnutí:**
  Entita `Appointment` (Rezervace) bude obsahovat stavový atribut `Status` s hodnotami:
  - `PLANNED` (Naplánovaná)
  - `COMPLETED` (Uskutečněná návštěva – lze evidovat výkony)
  - `CANCELLED` (Zrušená pacientem nebo lékařem)
  - `NO_SHOW` (Pacient se nedostavil bez omluvy)
  
  Při zrušení rezervace se její stav změní na `CANCELLED` a zaznamená se čas zrušení. V algoritmu pro vyhledávání volných slotů a detekci kolizí se berou v úvahu pouze aktivní stavy (`PLANNED`). Vizuálně se v kalendáři slot okamžitě uvolní jako volný. Záznam však v databázi zůstává, což umožňuje vygenerovat statistiky rušení i kompletní historii pacienta.
- **Odůvodnění:**
  Tento přístup plně uspokojuje obě zdánlivě protichůdné podmínky bez jakékoliv ztráty dat či zmatku v kalendáři.

### ADR-04: Jednoznačná totožnost pacienta a eliminace duplicit
- **Kontext:** V ordinaci se stává, že „paní Nováková je v diáři třikrát“. Klientka nespecifikovala unikátní klíč ani reakci na duplicitu.
- **Rozhodnutí:**
  Jednoznačným identifikátorem pacienta v systému bude **číslo pojištěnce (rodné číslo bez lomítka)**, které má v databázi unikátní index (`UNIQUE`). Při zakládání nového pacienta systém navíc provádí kontrolu shody na kombinaci `Příjmení + Telefon`. V případě nalezení existující shody aplikace recepční zobrazí výstrahu s možností vybrat stávajícího pacienta, místo vytvoření duplikátu.
- **Odůvodnění:**
  Zabraňuje vzniku vícenásobných karet téhož pacienta a garantuje integritu zdravotnické historie.

### ADR-05: Řešení nemoci / nepřítomnosti lékaře
- **Kontext:** Pokud lékař onemocní, klientka neví, jak má systém reagovat (hromadně zrušit, přesunout, obvolat).
- **Rozhodnutí:**
  Bude implementována funkce **„Nahlásit nepřítomnost lékaře“** pro zadaný časový interval. Systém:
  1. Zablokuje dané období proti novým rezervacím.
  2. Označí dotčené rezervace příznakem `DOCTOR_UNAVAILABLE` (nebo nabídne jejich hromadné převedení do stavu k řešení).
  3. Recepční paní Věře vygeneruje přehledný **krizový seznam pacientů k obvolání** se jmény, telefonními čísly a původními časy, doplněný o asistenta pro přesun k jinému ordinujícímu lékaři jedním kliknutím.
- **Odůvodnění:**
  Systém nepřeplánuje pacienty automaticky bez jejich vědomí (což by vedlo k chaosu v čekárně), ale poskytne paní Věře maximální servis pro bleskové vyřešení situace.

---

## 6. Záznam budoucích změn a dohod s klientem

*Tento oddíl slouží pro záznam změn požadavků vzešlých z konzultací a cvičení:*
- *(Zatím beze změn – výchozí zadání verze 1 z 28. září 2026).*
