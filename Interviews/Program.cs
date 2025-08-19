using Interviews.Lib;
using Interviews.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddSingleton<SomeObjectProvider>()
    .AddSingleton<MyService>();

var app = builder.Build();

app.Run();
