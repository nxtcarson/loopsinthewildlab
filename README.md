## Loops in the Wild (Console)

A tiny Guild Console showcasing C# loops and safe input.

### Features
- **Count-to-N (while + validation)**: Prompts for a whole number (>= 1) using `int.TryParse` and a validation `while` loop, then counts from 1 to N.
- **Game Menu (do/while)**: A menu that always shows at least once and loops until Exit, with simple responses for each choice.
- **Guild Roster (List + for)**: Seeds a `List<string>`, adds two names from user input, lists all members with a `for` loop, and supports a bonus name search.

### When to use while vs do/while
- **while**: Use when you must validate before the first run (e.g., keep asking until the user enters a valid number).
- **do/while**: Use when the body should run at least once (e.g., show a menu before checking if the user wants to exit).

### Run
```bash
dotnet run
```

### Screenshot
Add a screenshot of the app running (e.g., `screenshot.png`) to the repo root and include it in your classroom submission.

### Submission
- GitHub repo URL (private). Add collaborator `ninjafiveo`.
- Latest commit hash.

