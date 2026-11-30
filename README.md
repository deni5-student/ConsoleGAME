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
