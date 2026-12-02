using System.Reflection;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton<CustomerStore>();

var app = builder.Build();

app.MapOpenApi();

// Build info: version.json is written by the CI package step (build once, promote). Locally we
// fall back to the assembly informational version.
var buildInfo = BuildInfo.Load(AppContext.BaseDirectory);

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
   .WithName("Health");

app.MapGet("/version", (IHostEnvironment env) => Results.Ok(buildInfo with { Environment = env.EnvironmentName }))
   .WithName("Version");

var customers = app.MapGroup("/api/customers").WithTags("Customers");
customers.MapGet("/", (CustomerStore store) => store.All());
customers.MapGet("/{id:int}", (int id, CustomerStore store) =>
    store.Find(id) is { } c ? Results.Ok(c) : Results.NotFound());
customers.MapPost("/", (NewCustomer input, CustomerStore store) =>
{
    if (string.IsNullOrWhiteSpace(input.Name))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["name"] = ["Name is required."] });
    var created = store.Add(input.Name.Trim(), input.Email?.Trim());
    return Results.Created($"/api/customers/{created.Id}", created);
});

app.Run();

public record Customer(int Id, string Name, string? Email);
public record NewCustomer(string Name, string? Email);

public record BuildInfo(string Version, string? Commit, string? BuiltAt, string Environment)
{
    public static BuildInfo Load(string baseDir)
    {
        var path = Path.Combine(baseDir, "version.json");
        if (File.Exists(path))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            var root = doc.RootElement;
            string? Get(string name) => root.TryGetProperty(name, out var v) ? v.GetString() : null;
            return new BuildInfo(Get("version") ?? "0.0.0", Get("commit"), Get("builtAt"), "");
        }
        var informational = typeof(BuildInfo).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0-local";
        return new BuildInfo(informational.Split('+')[0], null, null, "");
    }
}

public sealed class CustomerStore
{
    private readonly List<Customer> _items =
    [
        new(1, "Ada Lovelace", "ada@example.com"),
        new(2, "Grace Hopper", "grace@example.com"),
    ];
    private readonly Lock _gate = new();

    public IReadOnlyList<Customer> All() { lock (_gate) return _items.ToList(); }
    public Customer? Find(int id) { lock (_gate) return _items.FirstOrDefault(c => c.Id == id); }
    public Customer Add(string name, string? email)
    {
        lock (_gate)
        {
            var c = new Customer(_items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1, name, email);
            _items.Add(c);
            return c;
        }
    }
}

public partial class Program;
