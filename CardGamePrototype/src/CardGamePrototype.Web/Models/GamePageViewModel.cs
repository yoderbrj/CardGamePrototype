using System;
using System.Collections.Generic;

namespace CardGamePrototype.Web.Models;

public sealed class GamePageViewModel
{
    public Guid GameId { get; set; }
    public string PromptText { get; set; } = string.Empty;
    public string JudgeName { get; set; } = string.Empty;
    public List<string> Players { get; set; } = new();
}
