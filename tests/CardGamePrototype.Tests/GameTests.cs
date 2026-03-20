using System;
using System.Collections.Generic;
using CardGamePrototype.Domain;
using Xunit;

namespace CardGamePrototype.Tests;

public sealed class GameTests
{
    [Fact]
    public void StartRound_CreatesRound_WhenGameIsInProgress()
    {
        var players = new List<Player>
        {
            new(Guid.NewGuid(), "A"),
            new(Guid.NewGuid(), "B"),
            new(Guid.NewGuid(), "C")
        };

        var game = new Game(Guid.NewGuid(), players);
        game.StartGame();

        game.StartRound(new PromptCard("p1", "History remembers me as ______."));

        Assert.NotNull(game.CurrentRound);
    }

    [Fact]
    public void Submit_Throws_WhenJudgeAttemptsToPlay()
    {
        var judgeId = Guid.NewGuid();
        var round = new Round(new PromptCard("p1", "Prompt"), judgeId);

        Assert.Throws<InvalidOperationException>(() =>
            round.Submit(judgeId, new ResponseCard("r1", "A bad idea")));
    }

    [Fact]
    public void PickWinner_Throws_WhenCallerIsNotJudge()
    {
        var judgeId = Guid.NewGuid();
        var playerId = Guid.NewGuid();
        var intruderId = Guid.NewGuid();

        var round = new Round(new PromptCard("p1", "Prompt"), judgeId);
        round.Submit(playerId, new ResponseCard("r1", "An answer"));

        Assert.Throws<InvalidOperationException>(() =>
            round.PickWinner(intruderId, playerId));
    }

    [Fact]
    public void Submit_Throws_WhenPlayerSubmitsTwice()
    {
        var judgeId = Guid.NewGuid();
        var playerId = Guid.NewGuid();

        var round = new Round(new PromptCard("p1", "Prompt"), judgeId);
        round.Submit(playerId, new ResponseCard("r1", "First answer"));

        Assert.Throws<InvalidOperationException>(() =>
            round.Submit(playerId, new ResponseCard("r2", "Second answer")));
    }
}
