var builder = WebApplication.CreateBuilder(args);

// 1) Déclarer CORS AVANT builder.Build()
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// 2) Activer CORS APRÈS builder.Build()
app.UseCors();

// 3) Données en mémoire (avec category imbriquée)
var products = new[]
{
    new
    {
        Id = 1,
        Name = "Ordinateur portable",
        Price = 1200.50,
        Stock = 25,
        Category = new { Id = 101, Name = "Electronics" }
    },
    new
    {
        Id = 2,
        Name = "Casques d'écoute",
        Price = 50.00,
        Stock = 100,
        Category = new { Id = 102, Name = "Accessoires" }
    }
};

// 4) Endpoint JSON
app.MapGet("/api/productlist", () => products);

app.Run();