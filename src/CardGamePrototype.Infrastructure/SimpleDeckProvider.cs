using System;
using System.Collections.Generic;
using CardGamePrototype.Application;
using CardGamePrototype.Domain;

namespace CardGamePrototype.Infrastructure;

public sealed class SimpleDeckProvider : IDeckProvider
{
    private readonly Queue<string> _prompts = new(new[]
    {
        "History remembers me as ______.",
        "The secret ingredient in medieval stew was ______.",
        "The king was overthrown by ______."
    });

    public PromptCard DrawPrompt()
    {
        // Prototype implementation uses a static prompt source
        // to keep the example focused on flow and rule enforcement.
        var text = _prompts.Count > 0 ? _prompts.Dequeue() : "The empire collapsed because of ______.";
        return new PromptCard(Guid.NewGuid().ToString(), text);
    }
}
