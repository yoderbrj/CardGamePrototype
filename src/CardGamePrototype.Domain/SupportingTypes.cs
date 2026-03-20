using System;

namespace CardGamePrototype.Domain;

public sealed class Player
{
    public Player(Guid id, string name)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Player id is required.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Player name is required.", nameof(name));

        Id = id;
        Name = name;
    }

    public Guid Id { get; }
    public string Name { get; }
}

public sealed class PromptCard
{
    public PromptCard(string id, string text)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Prompt id is required.", nameof(id));

        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Prompt text is required.", nameof(text));

        Id = id;
        Text = text;
    }

    public string Id { get; }
    public string Text { get; }
}

public sealed class ResponseCard
{
    public ResponseCard(string id, string text)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Response id is required.", nameof(id));

        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Response text is required.", nameof(text));

        Id = id;
        Text = text;
    }

    public string Id { get; }
    public string Text { get; }
}

public sealed class Submission
{
    public Submission(Guid playerId, ResponseCard card)
    {
        if (playerId == Guid.Empty)
            throw new ArgumentException("Player id is required.", nameof(playerId));

        Card = card ?? throw new ArgumentNullException(nameof(card));
        PlayerId = playerId;
    }

    public Guid PlayerId { get; }
    public ResponseCard Card { get; }
}
