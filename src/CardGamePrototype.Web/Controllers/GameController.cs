using System;
using System.Linq;
using CardGamePrototype.Application;
using CardGamePrototype.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CardGamePrototype.Web.Controllers;

public sealed class GameController : Controller
{
    private readonly IGameService _gameService;

    public GameController(IGameService gameService)
    {
        _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        var game = _gameService.StartSampleGame();
        _gameService.StartRound(game.Id);

        var current = _gameService.GetGame(game.Id);
        var round = current.CurrentRound!;

        var model = new GamePageViewModel
        {
            GameId = current.Id,
            PromptText = round.Prompt.Text,
            JudgeName = current.Players.First(p => p.Id == round.JudgePlayerId).Name,
            Players = current.Players.Select(p => p.Name).ToList()
        };

        return View(model);
    }
}
