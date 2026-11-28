using Provider;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBasicObjectRepository, InMemoryBasicObjectRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Sample data so `dotnet run` has something to return, e.g. GET /basic/tester
    app.Services.GetRequiredService<IBasicObjectRepository>().Upsert(new BasicObject("tester", 21));
}

app.MapGet("/basic/{id}", (string id, IBasicObjectRepository repository) =>
        repository.Get(id) is { } basicObject
            ? Results.Ok(basicObject)
            : Results.NotFound())
   .WithName("GetBasicObject");

app.Run();

// Exposed so the provider tests can host the app with WebApplicationFactory<Program>.
public partial class Program;
