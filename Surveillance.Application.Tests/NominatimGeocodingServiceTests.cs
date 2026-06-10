using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Surveillance.Infrastructure.Services;

namespace Surveillance.Application.Tests
{
    internal class FakeHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder ?? throw new ArgumentNullException(nameof(responder));
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_responder(request));
        }
    }

    public class NominatimGeocodingServiceTests
    {
        [Fact]
        public async Task GeocodeAsync_ReturnsFalse_ForEmptyAddress()
        {
            var client = new HttpClient();
            var svc = new NominatimGeocodingService(client);

            var res = await svc.GeocodeAsync(string.Empty);

            Assert.False(res.Success);
            Assert.Contains("empty", res.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task GeocodeAsync_ReturnsFalse_WhenNoResults()
        {
            var handler = new FakeHandler(req => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]")
            });

            var client = new HttpClient(handler);
            var svc = new NominatimGeocodingService(client);

            var res = await svc.GeocodeAsync("some address");

            Assert.False(res.Success);
            Assert.Contains("not found", res.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task GeocodeAsync_ReturnsCoordinates_WhenResponsePresent()
        {
            var json = "[{\"lat\":\"12.34\",\"lon\":\"56.78\",\"display_name\":\"Place X\"}]";

            var handler = new FakeHandler(req => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            });

            var client = new HttpClient(handler);
            var svc = new NominatimGeocodingService(client);

            var res = await svc.GeocodeAsync("any");

            Assert.True(res.Success);
            Assert.Equal(12.34, res.Latitude);
            Assert.Equal(56.78, res.Longitude);
            Assert.Equal("Place X", res.DisplayName);
        }

        [Fact]
        public async Task GeocodeAsync_ReturnsError_OnHttpException()
        {
            var handler = new FakeHandler(req => throw new HttpRequestException("boom"));
            var client = new HttpClient(handler);
            var svc = new NominatimGeocodingService(client);

            var res = await svc.GeocodeAsync("any");

            Assert.False(res.Success);
            Assert.Contains("boom", res.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
    }
}
