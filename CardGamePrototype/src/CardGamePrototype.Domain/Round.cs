using System;
using System.Collections.Generic;
using System.Linq;

namespace CardGamePrototype.Domain;

/// <summary>
/// Represents a single playable round.
/// The round owns submission rules and winner selection.
/// </summary>
public sealed class Round
{
    private readonly List<Submission> _submissions = new();

    public Round(PromptCard prompt, Guid judgePlayerId)
    {
        Prompt = prompt ?? throw new ArgumentNullException(nameof(prompt));
        JudgePlayerId = judgePlayerId == Guid.Empty
            ? throw new ArgumentException("Judge id is required.", nameof(judgePlayerId))
            : judgePlayerId;
    }

    public PromptCard Prompt { get; }
    public Guid JudgePlayerId { get; }
    public Guid? WinnerPlayerId { get; private set; }
    public bool IsComplete { get; private set; }
    public IReadOnlyCollection<Submission> Submissions => _submissions.AsReadOnly();

    public void Submit(Guid playerId, ResponseCard card)
    {
        if (IsComplete)
            throw new InvalidOperationException("Round is already complete.");

        if (playerId == JudgePlayerId)
            throw new InvalidOperationException("The judge cannot submit a response.");

        if (playerId == Guid.Empty)
            throw new ArgumentException("Player id is required.", nameof(playerId));

        if (card is null)
            throw new ArgumentNullException(nameof(card));

        if (_submissions.Any(s => s.PlayerId == playerId))
            throw new InvalidOperationException("Player has already submitted a response.");

        _submissions.Add(new Submission(playerId, card));
    }

    public void PickWinner(Guid judgeId, Guid winnerPlayerId)
    {
        if (judgeId != JudgePlayerId)
            throw new InvalidOperationException("Only the judge can pick a winner.");

        if (!_submissions.Any(s => s.PlayerId == winnerPlayerId))
            throw new InvalidOperationException("Winner must be one of the submitted responses.");

        WinnerPlayerId = winnerPlayerId;
        IsComplete = true;
    }
}
