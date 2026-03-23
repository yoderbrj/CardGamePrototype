# Card Game Prototype

## Overview
Card Game Prototype is a turn-based party card game built to explore domain-driven design, state management, and real-world game flow logic in a .NET environment.

The goal of this project was not just to build a playable game, but to model a system with clear rules, enforceable state transitions, and maintainable structure. The application simulates a multiplayer round-based card game where players submit responses to prompts, a rotating judge selects a winner, and the game progresses through multiple rounds.

This project reflects a focus on clean architecture, debugging complex state issues, and iterating toward a more maintainable design.

---

## Features

### Round-based game flow
- Automatic round creation  
- Prompt assignment per round  

### Player interaction
- Card dealing and hand management  
- Card submission per round  

### Judging system
- Rotating judge per round  
- Winner selection logic  

### State management
- Clear transitions between:
  - Waiting for Players  
  - Submitting  
  - Judging  
  - Round Complete  

### UI integration (MVC)
- Displays players, hands, and current round state  
- Supports player selection and interaction  

---

## Tech Stack

- C#  
- .NET (ASP.NET Core MVC)  
- Domain-driven design principles  
- In-memory data handling (prototype stage)  

---

## Architecture & Design Highlights

This project is intentionally structured to demonstrate backend design decisions rather than just UI functionality.

### Domain Modeling
Core entities are modeled around the actual rules of the game:

- Game  
- Round  
- Player  
- Cards (Prompt and Response)  

Each entity owns its behavior, reducing reliance on procedural logic.

---

### State Management
The game enforces strict state transitions:

- A round cannot be judged before submissions are complete  
- Only the assigned judge can select a winner  
- Players can only act during valid phases  

This helps prevent invalid game states and mirrors real-world rule enforcement.

---

### Separation of Concerns
- Domain layer handles business logic  
- Services coordinate game flow  
- Controllers manage HTTP interaction  
- ViewModels shape data for the UI  

---

### Debugging & Iteration
During development, several issues were identified and resolved, including:

- Card dealing inconsistencies between rounds  
- Incorrect state transitions during judging  
- Player hand synchronization issues  

Fixing these required tracing state across multiple layers, reinforcing the importance of clear boundaries and logging.

---

## What I Would Do Next

- Persisting game state (database integration)  
- Real-time multiplayer support (SignalR or similar)  
- Authentication and player sessions  
- Improved UI/UX for gameplay  
- Expanded card decks and content management  
- Automated tests for domain logic  

---

## Why I Built This

This project was built to demonstrate practical software engineering skills beyond basic CRUD applications, specifically:

- Modeling real-world rules in code  
- Managing state transitions in a multi-actor system  
- Structuring a maintainable backend architecture  
- Debugging complex issues across layers  

---

## How to Run

1. Clone the repository  
2. Open the solution in Visual Studio or Rider  
3. Build and run the web project  
4. Navigate to the setup page and start a game  

---

## Notes

This is a prototype and intentionally uses in-memory data storage. The focus is on architecture and behavior, not production deployment.
