using System;
using System.Collections.Generic;
using CardGamePrototype.Application;
using CardGamePrototype.Domain;

namespace CardGamePrototype.Infrastructure;

public sealed class InMemoryGameRepository : IGameRepository
{
    private readonly Dictionary<Guid, Game> _games = new();

    public Game? Get(Guid gameId)
    {
        _games.TryGetValue(gameId, out var game);
        return game;
    }

    public void Save(Game game)
    {
        if (game is null)
            throw new ArgumentNullException(nameof(game));

        _games[game.Id] = game;
    }
}
