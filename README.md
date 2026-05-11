# 🐍 Snake Game (WPF - VB.NET)

A classic Snake Game developed using **VB.NET** and **WPF (Windows Presentation Foundation)**.

Control the snake, collect food, grow longer, and survive as long as possible without hitting the walls or yourself.

---

# 🎮 Features

✅ Smooth snake movement
✅ Keyboard controls
✅ Food spawning system
✅ Collision detection
✅ Death screen
✅ Custom sprite/images support
✅ Restartable game logic
✅ WPF Canvas rendering

---

# 🛠 Technologies Used

* VB.NET
* WPF (Windows Presentation Foundation)
* DispatcherTimer
* Canvas Rendering
* Bitmap Images

---

# 📂 Project Structure

```bash id="n6q13r"
snakeGame/
│
├── MainWindow.xaml
├── MainWindow.xaml.vb
├── Assets/
│   ├── Head.png
│   ├── Body.png
│   ├── DeadHead.png
│   ├── DeadBody.png
│   └── Food.png
└── README.md
```

---

# 🚀 Gameplay

The snake moves continuously across the grid.

The player:

* Eats food to grow
* Avoids walls
* Avoids colliding with itself

The game ends when the snake crashes.

---

# 🎯 Controls

| Key | Action     |
| --- | ---------- |
| ↑   | Move Up    |
| ↓   | Move Down  |
| ←   | Move Left  |
| →   | Move Right |

---

# 🧠 Game Mechanics

## 🍎 Food System

Random food is generated on empty grid cells.

When the snake eats food:

* The snake grows
* New food spawns

---

## 💀 Death System

The game ends if:

* The snake hits the wall
* The snake hits its own body

A red:

```text id="z7n5dq"
YOU ARE DEAD!
```

message appears on the screen.

---

# 🎨 Graphics System

The game uses image assets for:

* Snake head
* Snake body
* Dead snake textures
* Food

Assets are loaded using:

```vbnet id="fzb7jg"
BitmapImage
```

---

# ⚙️ Grid System

```vbnet id="35t4iy"
GridSize = 20
CellSize = 20
```

* 20x20 game grid
* Each cell is 20 pixels

---

# ▶️ Running the Game

## Requirements

* Visual Studio 2022
* .NET Desktop Development workload
* WPF support

---

## Run Steps

1. Open the solution in Visual Studio
2. Build the project
3. Run the application

---

# 🧩 Code Structure

## Main Components

### `StartGame()`

Initializes:

* Snake
* Direction
* Timer
* Food

---

### `GameTick()`

Main game loop:

* Moves snake
* Checks collisions
* Detects food collection
* Updates game state

---

### `DrawGame()`

Handles:

* Snake rendering
* Food rendering
* Death screen rendering

---

### `PlaceFood()`

Randomly places food on empty cells.

---

# 🌟 Visual Features

* Image-based snake rendering
* Smooth WPF canvas drawing
* Dynamic death sprites
* Transparent PNG support

---

# 📈 Possible Improvements

Future ideas:

* 🔊 Sound effects
* 🎵 Background music
* 🏆 Score system
* ⏸ Pause menu
* 💾 High score saving
* 🐍 Multiple difficulty modes
* 🌐 Multiplayer support
* 🎨 Themes/skins

---

# 🧠 Learning Objectives

This project helps practice:

* WPF game development
* Timer-based animation
* Keyboard input handling
* Collision detection
* Object management
* Canvas rendering
* VB.NET programming

---

# 📸 Example Gameplay

```text id="2a9mmb"
Snake → Eats Food → Grows Longer → Avoid Obstacles
```

---

# 📄 License

This project is open-source and available under the MIT License.

---

# 👨‍💻 Author

Developed by **[Doğa Kartay]**
