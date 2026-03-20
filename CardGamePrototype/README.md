# CardGamePrototype

## Overview

CardGamePrototype is a deliberately curated portfolio project that demonstrates how I structure a small but real application using clean boundaries and simple domain modeling.

The repository is intentionally **not** a complete game. Instead, it focuses on the parts a hiring manager can review quickly:
- domain rules
- service orchestration
- interface-driven design
- lightweight MVC wiring
- targeted tests

The goal is to show how I think about building maintainable software, not just how much code I can produce.

## What this demonstrates

- Object-oriented design
- Separation of concerns
- Domain-driven modeling
- Dependency inversion
- Testable business logic
- Practical tradeoffs in a prototype

## Project structure

- `src/CardGamePrototype.Domain`  
  Core business rules and domain objects.

- `src/CardGamePrototype.Application`  
  Application service plus interfaces for persistence and deck access.

- `src/CardGamePrototype.Infrastructure`  
  In-memory repository and a simplified deck provider.

- `src/CardGamePrototype.Web`  
  Thin MVC layer showing how the application service would be consumed.

- `tests/CardGamePrototype.Tests`  
  Focused tests around core rule enforcement.

## Intentional tradeoffs

This project uses simplified implementations on purpose.

- The repository is in-memory instead of database-backed.
- The deck provider returns a small static set of cards instead of loading a full deck.
- The web layer is intentionally thin and minimal.

These choices keep the code reviewable while still demonstrating real design decisions.

## Use of AI tools

AI-assisted tooling was used in a limited and intentional way to help refine documentation, comments, and project presentation.

All architectural choices, domain modeling, and implementation direction were designed and reviewed by the author. AI was used as a productivity tool, not as a substitute for engineering judgment.

## How to talk about this in an interview

A simple explanation of the design:

> “I wanted the domain to own the rules, the application layer to coordinate workflows, the infrastructure layer to supply implementations, and the web layer to stay thin.”

That framing is the core of the project.

## Future enhancements

Natural next steps would be:
- persistent storage
- authenticated players
- SignalR for real-time turns
- richer deck management
- integration tests

## Author

Brad Yoder
