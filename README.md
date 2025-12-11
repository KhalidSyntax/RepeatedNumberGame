# 🎮 Repeated Number Game

![C#](https://img.shields.io/badge/Language-C%23-blue?style=for-the-badge)
![WinForms](https://img.shields.io/badge/Framework-WinForms-green?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

**Repeated Number Game** is a simple **memory & observation challenge** built with **C# WinForms**.  
Your goal: count how many times a **target number** appears in a **5x5 grid** of random numbers within **10 seconds** per round!

---

## 🚀 Features

- 🎯 **5x5 Grid** of random numbers (1-9)  
- 🏆 **Target Number** changes every round  
- ⏱ **10-second timer** per round  
- ✅ Tracks **correct** and ❌ **wrong answers**  
- 📊 Displays **final results**  
- 🧹 Clean and organized code using **OOP principles**  
- 💡 Uses **2D arrays** to store grid data efficiently  

---

## 🎬 Watch the Game in Action

[![Watch the Game](https://img.youtube.com/vi/cMb5j93rp_E/0.jpg)](https://youtu.be/cMb5j93rp_E)  
*Click the image to watch the 45-second gameplay video on YouTube.*  

---

## 📸 Screenshots

| Round Start | Game Play | Final Results |
|------------|-----------|---------------|
| ![Round Start](Screenshots_temp/round-start.png) | ![Game Play](Screenshots_temp/game-play.png) | ![Final Results](Screenshots_temp/results.png) |

---

## 🧠 How It Works

1. Press **Start Game**  
2. Each round:  
   - Generate a **5x5 matrix** of random numbers  
   - Display numbers in the grid  
   - Select a **Target Number**  
   - Start the **10-second timer**  
3. Enter your answer (how many times the target appears)  
4. Click **Check** → feedback on correctness  
5. Repeat for all rounds  
6. At the end → **Final Results** displayed:  
   - Total rounds  
   - Correct answers  
   - Wrong answers  
   - Win/Lose/Draw status  

---

## 📂 Project Structure

```

RepeatedNumberGame/
│
├── Form1.cs          ← Game logic
├── Form1.Designer.cs ← WinForms UI design
├── Program.cs        ← Application entry point
├── Screenshots/      ← Screenshots of the game
└── README.md         ← Project description

```

---

## 📈 Game Flow

```

Start → Initialize Game → StartRound → Generate Matrix →
Display Grid → Set Target → Start Timer → Check Answer → Next Round →
End Game (if all rounds finished)

```

---

## 🔧 How to Run

1. Open project in **Visual Studio**  
2. Press **Start (F5)**  
3. Choose the number of rounds  
4. Click **Start Game**  
5. Play and enjoy! 🎉  

---

## 👨‍💻 Developer

**KhalidSyntax** – Learning and building projects in **C# WinForms**

---