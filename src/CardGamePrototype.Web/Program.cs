using CardGamePrototype.Application;
using CardGamePrototype.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IGameRepository, InMemoryGameRepository>();
builder.Services.AddSingleton<IDeckProvider, SimpleDeckProvider>();
builder.Services.AddSingleton<IGameService, GameService>();

var app = builder.Build();

app.UseStaticFiles();
app.MapDefaultControllerRoute();

app.Run();
