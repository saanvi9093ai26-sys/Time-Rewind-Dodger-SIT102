# Time-Rewind Dodger

### SIT102 – Introduction to Programming

A 2D arcade survival game made with **C#** and **SplashKit**. Dodge falling obstacles, build your score, and use the rewind feature to travel back through recent gameplay.

---

## Project Overview

**Time-Rewind Dodger** is a small 2D arcade game. The player controls a green character near the bottom of the window and moves left or right to avoid red obstacles falling from the top.

The goal is to survive for as long as possible and get a high score. The special part of the game is the rewind feature: while playing, the player can hold **R** to move back through saved gameplay states. The game keeps up to 180 snapshots, which is about three seconds at 60 frames per second.

Rewinding uses energy, so it cannot be used forever. Energy slowly builds back up during normal gameplay. This adds a bit of strategy because the player has to decide when to use the rewind.

## Features

- **Player movement:** Move left and right using the arrow keys or A and D.
- **Falling obstacles:** Red obstacles fall from the top of the screen.
- **Collision detection:** The game checks whether an obstacle overlaps the player.
- **Time rewind:** Hold **R** to restore earlier gameplay snapshots, when history and energy are available.
- **Rewind energy:** Rewinding costs one energy unit per restored snapshot. Energy recharges slowly during normal gameplay.
- **Increasing difficulty:** The obstacle spawn interval gets shorter as the score increases, down to a minimum interval of 15 update cycles.
- **Game states:** The game uses Menu, Playing and GameOver states.
- **High score:** The best score is saved in `highscore.txt` and loaded when the game starts.

## Controls

| Key | Action |
|---|---|
| Left Arrow or A | Move left |
| Right Arrow or D | Move right |
| Hold R | Rewind time when history and energy are available |
| Space | Start the game from the menu, or return to the menu after Game Over |

## How the Rewind System Works

The game saves a snapshot during normal gameplay. Each snapshot stores:

- The player's horizontal position.
- A deep copy of the current obstacles.
- The current score.
- The obstacle spawn timer.

The snapshots are kept in a `LinkedList<Snapshot>`. The maximum history size is **180 snapshots**. When another snapshot is added after the limit is reached, the oldest one is removed.

When **R** is held, the game checks whether there is a saved snapshot and at least one unit of energy. If both conditions are met, it removes the newest snapshot from the history and restores the saved player position, obstacles, score and spawn timer. One unit of energy is then used.

The `Obstacle.Clone()` method is used when a snapshot is made. This gives the snapshot its own obstacle objects, rather than references to the live obstacles. Without this deep copy, the old obstacle positions could change as the game continues.

### Rewinding after a collision

When the game reaches the GameOver state, the player can continue holding **R** to rewind. In the current code, the game counts the number of rewind steps since the hit. It returns to the Playing state after at least 60 rewind steps, provided the restored state is no longer a collision.

## Programming Concepts Used

| Concept | Where it is used |
|---|---|
| Classes and objects | `Game`, `Obstacle` and `Snapshot` are all defined in `Program.cs`. |
| `List<Obstacle>` | Holds the obstacles currently active in the game. |
| `LinkedList<Snapshot>` | Keeps the recent history used by the rewind feature. |
| Deep copying | `Obstacle.Clone()` and the `Snapshot` constructor copy obstacle data. |
| Enum and `switch` | `GameState` and switch statements control Menu, Playing and GameOver. |
| Game loop | `Game.Run()` repeatedly processes events, updates the current state and draws the screen. |
| Collision detection | `Game.IsHit()` checks horizontal and vertical overlap. |
| File input/output | `LoadHighScore()` reads `highscore.txt`; `SaveHighScore()` writes the high score. |
| Exception handling | `LoadHighScore()` catches file or parsing errors and starts with a score of 0. |

## Code Structure

The current uploaded source code keeps the main classes together in one file:

```text
Time-Rewind-Dodger/
├── Program.cs       # GameState, Obstacle, Snapshot, Game and Program
├── highscore.txt    # Created/used to store the high score
└── h1.csproj        # C# project file (include this if it is part of your project)
```

The project file name above is based on the project name shown in the supplied repository example. Change it if your actual `.csproj` file has a different name. The high-score file is created or updated by the game when it saves a score.

## Technologies Used

- **Programming language:** C#
- **Game library:** SplashKit
- **Project type:** 2D arcade game

## How to Run

1. Clone or download this repository.
2. Open the `.csproj` project in an environment where SplashKit is installed and configured.
3. Build the project.
4. Run the program.
5. Use the controls listed above to play.

The exact setup commands depend on how SplashKit is configured on your computer. Add any setup instructions required by your course or development environment before sharing the repository.

## Development Stages

The project was built by working through the main game features:

1. Set up the game window and the main game loop.
2. Added player movement and falling obstacles.
3. Added collision detection and the GameOver state.
4. Created snapshots and stored them in a linked list.
5. Added the rewind input and energy system.
6. Added increasing obstacle difficulty and high-score file handling.
7. Tested the game and prepared the project documentation.

## Possible Future Improvements

- Add a visual trail to show where the player has moved.
- Add power-ups that restore rewind energy.
- Add sound effects and a visual effect during rewind.
- Add more obstacle types or patterns.
- Improve the menu and game-over screen.

These are ideas for future versions, not features currently implemented in the uploaded code.



**SAANVI SURI**  
SIT102 – Introduction to Programming


