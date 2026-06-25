# Elevator Control System (C# / WinForms)

A desktop **elevator simulator** built in **C# (.NET Framework, Windows Forms)** for a university Software Engineering module. It simulates a two-floor lift with animated doors and car movement, a control panel, an emergency alarm, and an action log saved to a Microsoft Access database.

Built by **Chelsi Patel** (University of Bedfordshire, 2022).

---

## ✨ Features
- **Animated lift** travelling between Ground and First floors (timer-driven movement).
- **Animated doors** opening and closing.
- **Control panel:** call buttons, open/close doors, floor select (G / 1), and an **emergency alarm / stop**.
- **Floor & direction indicators** (up/down, current floor).
- **Action logging to a database** — every action (with date & time) is written to a Microsoft Access database via OLE DB using **parameterised queries**; the log can be viewed and cleared in-app.

## 🛠️ Tech & concepts
| Area | Detail |
|------|--------|
| Language | C# (.NET Framework) |
| UI | Windows Forms |
| Data | Microsoft Access via OLE DB (ACE) |
| Concepts | Event-driven programming, timers/state machine, parameterised SQL, OOP |

## ▶️ Running it
Open **`ElevatorControl.sln`** in Visual Studio on Windows and run. The action-log feature needs the **Microsoft Access Database Engine (ACE OLE DB)** installed.

> University coursework — built to demonstrate event-driven C# UI programming and database integration.
