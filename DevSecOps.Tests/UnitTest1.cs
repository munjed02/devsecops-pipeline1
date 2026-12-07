using Microsoft.AspNetCore.Mvc.Testing;
using System.Text.Json;
using Xunit;

public class ApiTests
{
    [Fact]
    public async Task Home_ReturnsSuccess()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        response.EnsureSuccessStatusCode();
        Assert.Equal("Healthy",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Version_ReturnsCorrectVersion()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetStringAsync("/version");

        using var json = JsonDocument.Parse(response);

        Assert.Equal("1.0.0",
            json.RootElement.GetProperty("version").GetString());
    }
}