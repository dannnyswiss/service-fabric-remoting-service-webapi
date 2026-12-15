using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Owin.Testing;
using Xunit;

namespace WebApiOwin.Tests
{
    /// <summary>Runs the OWIN pipeline in memory, without a Service Fabric cluster.</summary>
    public sealed class TrackerApiTests : IDisposable
    {
        private readonly TestServer _server = TestServer.Create(app => new Startup().Configuration(app));

        public void Dispose() => _server.Dispose();

        private async Task<string> Get(string path)
        {
            var response = await _server.HttpClient.GetAsync(path);
            return $"{(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}";
        }

        [Fact]
        public async Task Welcomes_on_the_root()
        {
            Assert.Equal("200 \"Welcome to Sheepishly 1.0.0 - The Combleat Sheep Tracking Suite\"", await Get("/"));
        }

        [Theory]
        [InlineData("true", "false")]
        [InlineData("false", "true")]
        public async Task Inverts_a_boolean(string sent, string expected)
        {
            var response = await _server.HttpClient.PostAsync($"/oppBool?myBool={sent}", new StringContent(""));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(expected, await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Echoes_a_string_from_the_path()
        {
            Assert.Equal("200 \"hello\"", await Get("/returnString/hello/greatTime"));
        }

        [Fact]
        public async Task Echoes_the_cat_from_the_path()
        {
            Assert.Equal("200 \"tom\"", await Get("/cat/tom/nevergoesaway"));
        }

        [Fact]
        public async Task Can_answer_as_text_html()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "/");
            request.Headers.Add("Accept", "text/html");

            var response = await _server.HttpClient.SendAsync(request);

            Assert.Equal("text/html", response.Content.Headers.ContentType.MediaType);
        }
    }
}
