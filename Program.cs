using RagDemo.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.ResolveDependencies(builder.Configuration);

var app = builder.Build();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<KnowledgeBaseSeeder>();
    await seeder.SeedAsync();
}

app.Run();
