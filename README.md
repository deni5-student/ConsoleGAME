# ConsoleGAME 🎮

En C# konsolapplikation med en interaktiv hovedmenu, der samler to klassiske minispil: **Hangman** og **Rock, Paper, Scissors** (Sten, Saks, Papir).

Projektet er udviklet som et **Scrum for One**-forløb over 3 iterationer med fokus på struktureret versionsstyring, feature-branches, Pull Requests og agil opgavestyring på GitHub.

---

## Spil & Funktioner

* **Interaktiv Hovedmenu (`US-07`):** Gør det nemt at vælge spil, håndterer ugyldige menuvalg og vender automatisk tilbage til menuen efter hvert afsluttet spil.
* **Hangman (`US-01` – `US-04`):**
  * Tilfældigt ordvalg via `Random`.
  * Visning af skjulte bogstaver (`_`) og allerede gættede bogstaver via `HashSet<string>`.
  * 6 liv med automatisk vinder- og Game Over-tjek.
  * Input-validering, der afviser ugyldige tegn og gentagne gæt uden at trække liv.
* **Rock, Paper, Scissors (`US-05` – `US-06`):**
  * Valg og validering mod computerens tilfældige modtræk.
  * Løbende pointtavle, hvor kampen afgøres ved **først til 3 point**.

---

## Teknologier & Metode

* **Sprog & Platform:** C# / .NET Console Application
* **Agil Proces (Scrum for One):**
  * **Iteration 1:** Hangman (`US-01` til `US-04`)
  * **Iteration 2:** Rock, Paper, Scissors (`US-05` til `US-06`)
  * **Iteration 3:** Konsol hovedmenu (`US-07`)
* **Git-workflow:** Hver User Story er udviklet på sin egen feature-branch, koblet til sit GitHub Issue og merget ind i `main` via Pull Requests.

---

## Sådan kører du projektet

1. Klon projektet ned på din maskine:
   ```bash
   git clone https://github.com
   ```
2. Åbn `ConsoleGAME.csproj` i Visual Studio (eller kør `dotnet run` i terminalen).


# Scrum for One – GitHub Opskrift

## Opsætning (Før start)
- [ ] Opret Repository (med `README.md` + `VisualStudio` `.gitignore`)
- [ ] Opret Issues med User Story + Acceptkriterier (`- [ ] ...`)
- [ ] Opret Project-tavle, tilføj Issues, og opret Iterationer uden breaks
- [ ] Klon ned i arbejdsmappe og opret projekt (`dotnet new console`)

## Arbejds-loop (Per User Story)
- [ ] Træk kort til **Work In Progress** og tryk **Create a branch** på Issuet
- [ ] Hent branchen lokalt (`git fetch` -> `git checkout <branch>`)
- [ ] Kod og test grundigt med `F5` (inkl. forkerte brugerinputs)
- [ ] Commit og push (`git add .` -> `git commit -m "US-XX: ..."` -> `git push`)
- [ ] **Self-Review i Pull Request:** Tjek *Files changed* mod acceptkriterier, edge cases og læsbarhed, før du trykker **Merge**
- [ ] Opdater `main` lokalt (`git checkout main` -> `git pull`)

## Sprint Afslutning (Efter hver Iteration)
- [ ] **Retrospective (3 min):** Notér 1 ting der gik godt, 1 ting der drillede, og 1 ting du forbedrer i næste sprint



1. Projekt- og værktøjsopsætning (GitHub & Visual Studio)

• Udfordringen: I starten blev projektskabeloner blandet sammen (en Blazor-skabelon i stedet for en ren Console App), og GitHub Projects' standardfiltre (iteration:@current) skjulte opgaverne, når datoerne havde breaks. Samtidig gav mapperettigheder ved kørsel som administrator bøvl.
• Løsningen & læringen: Vi nulstillede og fandt en fast, ren opskrift: opret repository først -> opret issues -> kobl på projekt uden datohuller -> klon ned via terminalen (dotnet new console) i en fast arbejdsmappe (C:\SKOLE\csharp).

2. Kobling mellem Branches, Pull Requests og Kanban Board

• Udfordringen: Da en branch blev oprettet lokalt i terminalen (US-02), lukkede GitHub ikke opgaven automatisk ved merge, fordi der manglede en direkte kobling (Closes #2) mellem Pull Request og Issue.
• Løsningen & læringen: Ved at bruge Create a branch direkte inde fra hvert Issue på GitHub blev branch, Pull Request og Kanban-status bundet 100% sammen, så kortene automatisk flyttede til Done ved merge.

3. Variabel-scope og loop-logik i C# (US-03)

• Udfordringen: I Hangman blev int lives først oprettet inde i while-loopet, så livene blev nulstillet i hver runde, og isWordGuessed manglede at blive sat til false, når der var ugættede bogstaver (_).
• Løsningen & læringen: Flyttede tilstandsvariable (lives, guessedLetters) op før spillets while-loop, så de husker deres værdi mellem runderne, og brugte en boolean-flag (isWordGuessed) til præcist at tjekke vinderbetingelsen.

4. Brugeroplevelse og Console.Clear() (US-04)

• Udfordringen: Fejlbeskeder ved ugyldigt input eller gentagne bogstaver forsvandt øjeblikkeligt, fordi Console.Clear() ryddede skærmen ved starten af næste iteration i loopet.
• Løsningen & læringen: Indførte en string message-variabel til at gemme feedback fra forrige runde og vise den efter Console.Clear(), så brugeren altid får tydelig besked uden at miste liv.




## Refleksion & Logbog – 30. november 2026

Proces og læringskurve med GitHub & Scrum

I dag har jeg arbejdet med at sætte et helt projekt op fra bunden med fokus på Scrum for One i GitHub.
I starten sprang jeg ud i det uden at kende GitHub Projects i dybden, efter kun at have prøvet det en enkelt gang før. Det betød, at jeg brugte en del tid på at opsætte og formulere opgaverne rigtigt, og jeg endte med at måtte slette både mine projekter og repositories og starte forfra flere gange.

Udfordringen var især, at navne, skabeloner og issues ikke passede ordentligt sammen fra start, hvilket gjorde, at tingene blev rodet sammen på en uoverskuelig måde. Det lærte mig vigtigheden af at oprette tingene i den rigtige rækkefølge og holde strukturen helt enkel.

Resultat og udbytte:

Selvom opstarten krævede et par forsøg, har forløbet givet mig en solid forståelse af hele værktøjskæden. Jeg kan nu selvstændigt:

• Oprette et repository, skrive gennemarbejdede issues (User Stories med acceptkriterier) og opbygge et GitHub Project.

• Koble delene sammen til en samlet arbejdsproces, der understøtter Scrum og iterationer.

• Styre og prioritere mine opgaver visuelt på et Kanban Board.

• Arbejde struktureret med versionering ved at oprette feature-branches direkte fra mine issues, committe løbende, oprette Pull Requests og tilføje kommentarer og reviews undervejs.
