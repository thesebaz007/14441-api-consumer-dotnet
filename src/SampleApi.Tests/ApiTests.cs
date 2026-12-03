using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SampleApi.Tests;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_returns_healthy()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Version_reports_a_version_and_environment()
    {
        var info = await _client.GetFromJsonAsync<BuildInfo>("/version");
        Assert.NotNull(info);
        Assert.False(string.IsNullOrWhiteSpace(info.Version));
        Assert.False(string.IsNullOrWhiteSpace(info.Environment));
    }

    [Fact]
    public async Task Customers_can_be_listed_and_created()
    {
        var created = await _client.PostAsJsonAsync("/api/customers", new NewCustomer("Alan Turing", "alan@example.com"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var all = await _client.GetFromJsonAsync<List<Customer>>("/api/customers");
        Assert.Contains(all!, c => c.Name == "Alan Turing");
    }

    [Fact]
    public async Task Creating_a_customer_without_name_is_rejected()
    {
        var response = await _client.PostAsJsonAsync("/api/customers", new NewCustomer(" ", null));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_customer_returns_404()
    {
        var response = await _client.GetAsync("/api/customers/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
