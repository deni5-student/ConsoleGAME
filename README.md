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
