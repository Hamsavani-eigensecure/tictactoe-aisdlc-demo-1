# CLAUDE.md

Two-player Tic Tac Toe in a C# console. `SPEC.md` defines what to build; this file defines how.
Read `SPEC.md` before changing code. If the two conflict, or a rule is unclear, stop and ask.

## Tech stack

- .NET 10, C# (the SDK's default language version)
- xUnit for tests
- No other NuGet packages beyond those the `dotnet new xunit` template adds

If `dotnet --version` is not 10.x, stop and tell the user. Do not change the target version yourself.

## Project layout

```
TicTacToe.slnx
Directory.Build.props      nullable on, warnings as errors
.gitignore                 from `dotnet new gitignore`
src/TicTacToe/
  Game.cs                  board, turns, win/draw. No console code.
  BoardRenderer.cs         turns a board into text
  ConsoleGame.cs           prompts, input checks, play-again loop
  Program.cs               connects the real console and Ctrl+C only
tests/TicTacToe.Tests/
  GameTests.cs
  BoardRendererTests.cs
  ConsoleGameTests.cs
```

## Commands

Run from the repository root:

```
dotnet build
dotnet test
dotnet test --filter "FullyQualifiedName~R7_"
dotnet run --project src/TicTacToe
dotnet format --verify-no-changes
```

## Coding rules

- `Game` knows nothing about input or output.
- `ConsoleGame` takes a `TextReader` and a `TextWriter`. Only `Program.cs` uses `Console`.
- Put the Ctrl+C action in a method that takes the writer and an exit callback, so R16 and R17 can be tested without ending the test run.
- Bad player input is normal: handle it with return values, not exceptions.
- Do not use `Console.Clear`, `Console.ReadKey` or cursor positioning; they fail when input or output is redirected.
- Match the text in `SPEC.md` exactly.
- Keep it simple: no interfaces, dependency injection or patterns the spec does not need.

## Testing rules

- Write the failing test first, then the code.
- Start test names with the rule number: `R6_WinOnNinthMove_IsNotADraw`.
- R4 covers all 8 lines, for both X and O.
- Console tests use `StringReader` and `StringWriter`, never the real console. Normalise line endings before comparing.
- A task is finished only when build, test and format commands all pass. Report the real results.

## Git rules

- If there is no repository yet, run `git init -b main` and add `.gitignore` first.
- Commit only when the user asks. When work is ready, summarise it and suggest a commit message.
- One logical change per commit, with a short imperative message that names the rules: `Add win detection (R4, R6)`.
- Do not commit `bin/` or `obj/`.

## Never

- Commit, push, amend, rebase, force or discard changes without being asked.
- Add a database, file storage, network access, a UI framework or an extra package.
- Build anything listed as out of scope in `SPEC.md`.
- Edit `SPEC.md` or this file without the user's approval.
- Delete, skip or weaken a test, or suppress a warning, to get a pass.
- Say something works without having run it.
