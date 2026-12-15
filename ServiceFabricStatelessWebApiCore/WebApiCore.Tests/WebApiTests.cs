using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;

namespace WebApiCore.Tests;

/// <summary>Runs the web API in memory, without a Service Fabric cluster.</summary>
public sealed class WebApiTests : IAsyncLifetime
{
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        _app = WebApi.Build(builder);
        await _app.StartAsync();
        _client = _app.GetTestClient();
    }

    public async ValueTask DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Lists_the_values()
    {
        Assert.Equal(["value1", "value2"], await _client.GetFromJsonAsync<string[]>("/api/values"));
    }

    [Fact]
    public async Task Returns_one_value()
    {
        Assert.Equal("value", await _client.GetStringAsync("/api/values/5"));
    }

    [Fact]
    public async Task Accepts_writes()
    {
        Assert.Equal(HttpStatusCode.OK, (await _client.PostAsJsonAsync("/api/values", "a")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.PutAsJsonAsync("/api/values/5", "b")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.DeleteAsync("/api/values/5")).StatusCode);
    }

    [Fact]
    public async Task A_non_numeric_id_is_rejected()
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.GetAsync("/api/values/abc")).StatusCode);
    }
}
