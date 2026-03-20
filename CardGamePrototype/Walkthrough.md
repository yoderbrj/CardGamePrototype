# System Walkthrough

## Example flow: start a round, submit responses, pick a winner

This project is structured so each layer has one job.

### 1. Web layer
The controller accepts input and forwards the request to the application service.  
It does not contain business rules.

### 2. Application layer
`GameService` loads the aggregate, asks the deck provider for a prompt, calls domain methods, and saves the updated game.

### 3. Domain layer
The `Game` aggregate and `Round` entity enforce the actual rules:
- a round cannot start unless the game is in progress
- the judge cannot submit a response
- a player can only submit once
- only the judge can select the winner

### 4. Infrastructure layer
The repository and deck provider are simple implementations that let the rest of the design stay testable and focused.

## Why this matters

This structure makes the important decisions obvious:
- business rules live in the domain
- workflows live in the application layer
- external concerns are behind interfaces
- the controller stays easy to understand
