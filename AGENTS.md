# AGENTS.md – Pravidla a metodika práce na projektu

Tento dokument slouží jako **lokální pravidlo a operační příručka pro AI asistenta** při práci na semestrálním projektu v repozitáři `Ordinace`.

\---

## 1\. Stručný přehled projektu

Projekt realizuje **informační a rezervační systém pro lékařskou praxi Ordinace Na Vyhlídce** (MUDr. Jana Hrubá) v rámci předmětu **Pokročilé programování (PPRO)** na FIM UHK (ZS 2026/2027). Systém slouží pro evidenci pacientů, lékařů, ordinačních dob, správu termínů návštěv bez kolizí, evidenci vykázaných zdravotních výkonů a měsíční výkaznictví pro pojišťovny.

Veškerá detailní technická specifikace, doménové požadavky, obchodní pravidla, architektonické standardy a záznamy rozhodnutí (ADR) se nacházejí v:
👉 [**Technická dokumentace v README.md**](file:///u:/PPRO/Ordinace/README.md) *(jediný zdroj pravdy – informace zde neduplikujeme)*.

\---

## 2\. Podmínky a metodika práce (Workflow asistenta)

AI asistent je povinen se při jakékoliv činnosti v tomto repozitáři řídit následujícími závaznými pravidly:

### 2.1 Průběžné informování

* Asistent **průběžně a srozumitelně informuje uživatele** o tom, co právě dělá, jaké kroky podniká a jaký je aktuální stav.
* Po každé ucelené operaci asistent shrne výsledek a doporučí další logický krok.

### 2.2 Schvalovací proces pro Git operace (Povinné dotazování)

* **Asistent NIKDY nesmí provést `git commit`, `git push`, přepínání/mazání větví ani vytváření tagů automaticky bez předchozího dotazu a výslovného souhlasu uživatele.**
* Před každým commitem asistent:

  1. Zkontroluje stav pracovního stromu (`git status`, `git diff`).
  2. Předloží uživateli seznam souborů k zahrnutí.
  3. Navrhne výstižnou commit zprávu (dle konvence Conventional Commits).
  4. Požádá uživatele o schválení provedení commitu.

### 2.3 Inkrementální a bezpečný vývoj

* Úkoly řešit postupně po logických celcích (krok za krokem).
* Každá implementovaná komponenta či vrstva musí být ověřena (kompilace, linting, testy).
* Kód nesmí obsahovat slepé uličky ani neověřené masivní zásahy.

### 2.4 Dodržování architektonických standardů PPRO

* **Třívrstvá architektura:** Striktní dodržení jednosměrných závislostí: Prezenční vrstva $\\rightarrow$ Aplikační / Byznys vrstva $\\rightarrow$ Perzistentní / Doménová vrstva.
* **Relační databáze s migracemi v Dockeru:** Všechny změny schématu jsou verzované migracemi.
* **Kontejnerizace:** Aplikace musí být vždy spustitelná příkazem `docker compose up`.
* **Testy:** Byznys pravidla (zejména detekce překryvů rezervací a validace ordinačních hodin) musí mít automatizované testy.
* **Syntetická data a bezpečnost:** Striktní zákaz reálných osobních údajů. Žádná tajemství (hesla, API klíče, tokeny) nesmí přijít do repozitáře.

### 2.5 Správa změn a rozhodnutí (ADR)

* Jakékoliv nové upřesnění nebo změna zadání od klienta (vyučujícího na cvičení) musí být neprodleně zaznamenána do sekce **5. Rozhodnutí** nebo **12. Záznam budoucích změn a dohod s klientem** v souboru [README.md](file:///u:/PPRO/Ordinace/README.md).
* Kód musí být navržen modulárně tak, aby případná změna klientových preferencí nevyžadovala přepisování celého systému.

### 2.6 Struktura a značení variant při návrhu řešení

* Při předkládání návrhů řešení uživateli k rozhodnutí musí asistent strukturovat jednotlivá rozhodnutí a varianty jednoznačným značením:

  * **1 až n:** Číslování jednotlivých rozhodnutí / oblastí k vyřešení (např. *Rozhodnutí 1: Umístění štítku*, *Rozhodnutí 2: Chování při změně měřítka*).
  * **a až z:** Písmenné označení jednotlivých variant / možností pro dané rozhodnutí (např. *Možnost 1a*, *Možnost 1b*, *Možnost 1c*).
* Tento formát umožňuje uživateli rychlý, stručný a zcela jednoznačný výběr (např. odpověď ve formě: „Volím 1a a 2b“).
* Na začátku odpovědi, která bude obsahovat rozhodování vypiš obsah všech rozhodování s příslušným číslem.

