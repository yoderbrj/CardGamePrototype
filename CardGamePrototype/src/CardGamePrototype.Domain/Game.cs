using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGamePrototype.Domain;

/// <summary>
/// Represents the game aggregate root.
/// The game controls round lifecycle and judge rotation,
/// while individual round rules are enforced inside <see cref="Round"/>.
/// </summary>
public sealed class Game
{
    private readonly List<Player> _players;
    private int _judgeIndex = -1;

    public Game(Guid id, IEnumerable<Player> players)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Game id is required.", nameof(id));

        if (players is null)
            throw new ArgumentNullException(nameof(players));

        _players = players.ToList();

        if (_players.Count < 3)
            throw new InvalidOperationException("A prototype game requires at least three players.");

        Id = id;
    }

    public Guid Id { get; }
    public IReadOnlyCollection<Player> Players => _players.AsReadOnly();
    public GameStatus Status { get; private set; } = GameStatus.WaitingForPlayers;
    public Round? CurrentRound { get; private set; }

    public void StartGame()
    {
        if (Status != GameStatus.WaitingForPlayers)
            throw new InvalidOperationException("Game has already started.");

        Status = GameStatus.InProgress;
    }

    public void StartRound(PromptCard prompt)
    {
        if (prompt is null)
            throw new ArgumentNullException(nameof(prompt));

        EnsureGameIsInProgress();
        EnsureCurrentRoundIsComplete();

        var judge = GetNextJudge();
        CurrentRound = new Round(prompt, judge.Id);
    }

    public void SubmitResponse(Guid playerId, ResponseCard card)
    {
        if (CurrentRound is null)
            throw new InvalidOperationException("There is no active round.");

        CurrentRound.Submit(playerId, card);
    }

    public void PickWinner(Guid judgeId, Guid winnerId)
    {
        if (CurrentRound is null)
            throw new InvalidOperationException("There is no active round.");

        CurrentRound.PickWinner(judgeId, winnerId);
    }

    private void EnsureGameIsInProgress()
    {
        if (Status != GameStatus.InProgress)
            throw new InvalidOperationException("Game must be in progress before a round can start.");
    }

    private void EnsureCurrentRoundIsComplete()
    {
        // The prototype allows only one active round at a time.
        if (CurrentRound is not null && !CurrentRound.IsComplete)
            throw new InvalidOperationException("Current round must be completed before starting a new one.");
    }

    private Player GetNextJudge()
    {
        _judgeIndex = (_judgeIndex + 1) % _players.Count;
        return _players[_judgeIndex];
    }
}

public enum GameStatus
{
    WaitingForPlayers = 0,
    InProgress = 1
}
