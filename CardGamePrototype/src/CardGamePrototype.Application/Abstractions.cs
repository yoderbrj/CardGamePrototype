using System;
using CardGamePrototype.Domain;

namespace CardGamePrototype.Application;

public interface IGameRepository
{
    Game? Get(Guid gameId);
    void Save(Game game);
}

public interface IDeckProvider
{
    PromptCard DrawPrompt();
}

public interface IGameService
{
    Game StartSampleGame();
    void StartRound(Guid gameId);
    void SubmitResponse(Guid gameId, Guid playerId, string responseText);
    void PickWinner(Guid gameId, Guid judgeId, Guid winnerPlayerId);
    Game GetGame(Guid gameId);
}
