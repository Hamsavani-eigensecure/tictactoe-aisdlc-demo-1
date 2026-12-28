# SPEC: Tic Tac Toe (C# console)

Two people play Tic Tac Toe on one keyboard, in a console window.
How to build it is in `CLAUDE.md`.

## Rules

Each rule needs at least one automated test that names it (e.g. `R7_...`).

### Game

- **R1** The board is 3x3. Squares are numbered 1 to 9, left to right, top to bottom (1 = top-left, 9 = bottom-right). A new game starts with all squares free.
- **R2** X always moves first, in every game.
- **R3** After a valid move that does not end the game, the turn passes to the other player.
- **R4** A player wins on completing any of the 8 lines: 3 rows, 3 columns, 2 diagonals.
- **R5** The game is a draw only when all 9 squares are full and nobody has won. It is never declared early.
- **R6** If the 9th move completes a line, it is a win, not a draw.
- **R7** Once a game is won or drawn, no more moves are accepted in it.

### Input

- **R8** Spaces around any input are ignored. Letters work in either case (`q`/`Q`, `y`/`Y`, `n`/`N`).
- **R9** At the move prompt, exactly `1` to `9` chooses that square, if it is free.
- **R10** Any other move input except `q` shows the matching message below. The board and the turn do not change, and the same player is asked again.

  | Input | Message |
  |---|---|
  | Blank | `Please enter a number from 1 to 9, or q to quit.` |
  | Digits only, optionally with a leading `-`, but not `1` to `9` (`0`, `10`, `-1`, `05`, any length) | `Out of range. Enter a number from 1 to 9.` |
  | Anything else (`abc`, `1.5`, `2,3`) | `Not a valid number. Enter a number from 1 to 9.` |
  | Square already taken (e.g. 5) | `Square 5 is already taken. Choose another.` |

- **R11** There is no limit on retries.

### After a game and quitting

- **R12** After a win or draw, the game asks `Play again? (y/n): `. `y` starts a new game with an empty board. `n` exits.
- **R13** Any other answer except `q` shows `Please enter y or n.` and asks again.
- **R14** `q` at any prompt exits at once, without confirmation.
- **R15** End of input (Ctrl+Z then Enter on Windows, Ctrl+D on Linux/macOS, or piped input running out) exits at any prompt.
- **R16** Ctrl+C exits at any time.
- **R17** Every exit in R12 and R14 to R16 prints `Goodbye!` once, returns exit code 0 and shows no stack trace.

## Console behaviour

- **R18** `Tic Tac Toe` is printed once, when the program starts.
- **R19** The board is printed at the start of each game and after every valid move, including the last one. It is not reprinted after invalid input.
- **R20** Free squares show their number; taken squares show `X` or `O`. The layout is exactly:

  ```
   1 | 2 | 3
  ---+---+---
   4 | X | 6
  ---+---+---
   7 | 8 | O
  ```

- **R21** The move prompt names the current player: `Player X, choose a square (1-9, q to quit): `
- **R22** After the final board, the result is printed: `Player X wins!`, `Player O wins!` or `It's a draw!`

Example, end of a game:

```
Player X, choose a square (1-9, q to quit): 5
Square 5 is already taken. Choose another.
Player X, choose a square (1-9, q to quit): 3
 X | X | X
---+---+---
 4 | O | 6
---+---+---
 7 | 8 | O
Player X wins!
Play again? (y/n): n
Goodbye!
```

## Out of scope

- Computer player, online or network play
- Scores, player names, choosing who starts
- Undo, move history, hints, timers
- Other board sizes or rule variants
- Saving anything: no database, no files, no settings
- Any UI framework, colours, sound, mouse or arrow-key input
- Languages other than English

## Done when

- Every rule R1 to R22 has a passing test.
- Build and format checks pass with no warnings.
- A person has played one win and one draw, and pressed Ctrl+C mid-game, in a real console.
