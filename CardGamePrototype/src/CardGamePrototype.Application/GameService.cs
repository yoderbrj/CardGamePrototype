using System;
using System.Collections.Generic;
using CardGamePrototype.Domain;

namespace CardGamePrototype.Application;

/// <summary>
/// Coordinates high-level game operations without containing business rules.
/// Rule enforcement stays in the domain model.
/// </summary>
public sealed class GameService : IGameService
{
    private readonly IGameRepository _repository;
    private readonly IDeckProvider _deckProvider;

    public GameService(IGameRepository repository, IDeckProvider deckProvider)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _deckProvider = deckProvider ?? throw new ArgumentNullException(nameof(deckProvider));
    }

    public Game StartSampleGame()
    {
        var players = new List<Player>
        {
            new(Guid.NewGuid(), "Player 1"),
            new(Guid.NewGuid(), "Player 2"),
            new(Guid.NewGuid(), "Player 3")
        };

        var game = new Game(Guid.NewGuid(), players);
        game.StartGame();

        _repository.Save(game);
        return game;
    }

    public void StartRound(Guid gameId)
    {
        var game = RequireGame(gameId);
        var prompt = _deckProvider.DrawPrompt();

        game.StartRound(prompt);
        _repository.Save(game);
    }

    public void SubmitResponse(Guid gameId, Guid playerId, string responseText)
    {
        if (playerId == Guid.Empty)
            throw new ArgumentException("Player id is required.", nameof(playerId));

        if (string.IsNullOrWhiteSpace(responseText))
            throw new ArgumentException("Response text is required.", nameof(responseText));

        var game = RequireGame(gameId);
        var responseCard = new ResponseCard(Guid.NewGuid().ToString(), responseText.Trim());

        game.SubmitResponse(playerId, responseCard);
        _repository.Save(game);
    }

    public void PickWinner(Guid gameId, Guid judgeId, Guid winnerPlayerId)
    {
        if (judgeId == Guid.Empty)
            throw new ArgumentException("Judge id is required.", nameof(judgeId));

        if (winnerPlayerId == Guid.Empty)
            throw new ArgumentException("Winner player id is required.", nameof(winnerPlayerId));

        var game = RequireGame(gameId);

        game.PickWinner(judgeId, winnerPlayerId);
        _repository.Save(game);
    }

    public Game GetGame(Guid gameId)
    {
        return RequireGame(gameId);
    }

    private Game RequireGame(Guid gameId)
    {
        if (gameId == Guid.Empty)
            throw new ArgumentException("Game id is required.", nameof(gameId));

        var game = _repository.Get(gameId);

        if (game is null)
            throw new InvalidOperationException("Game was not found.");

        return game;
    }
}
