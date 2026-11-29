using System.Net;
using System.Text;
using Cincy_Biz_Advisor.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Cincy_Biz_Advisor.Tests;

public class ParkingFeedServiceTests
{
    private const string SampleFeed = """
        {
          "spots": [
            {
              "id": "spot-1",
              "address": "100 Joe Nuxhall Way, Cincinnati, OH 45202",
              "availableSpaces": 4,
              "walkingDistance": 0.42,
              "walkingDistanceUnit": "miles",
              "distanceFrom": "Fountain Square",
              "pricePerSpot": 35.00,
              "game": {
                "displayTeam": "Bengals",
                "opponent": "New Orleans Saints",
                "stadium": "Paycor Stadium",
                "start": "2026-11-29T18:00:00Z"
              }
            },
            {
              "id": "spot-2",
              "address": "1241 Elm St, Cincinnati, OH 45202",
              "availableSpaces": 2,
              "walkingDistance": 0.65,
              "walkingDistanceUnit": "miles",
              "distanceFrom": "Fountain Square",
              "pricePerSpot": 25.00,
              "game": null
            }
          ]
        }
        """;

    [Fact]
    public async Task GetOpenSpotsAsync_ReadsSpotsFromFeed()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, SampleFeed);
        ParkingFeedService service = CreateService(handler);

        var spots = await service.GetOpenSpotsAsync();

        Assert.Equal(2, spots.Count);
        Assert.Equal("100 Joe Nuxhall Way, Cincinnati, OH 45202", spots[0].Address);
        Assert.Equal(4, spots[0].AvailableSpaces);
        Assert.Equal(0.42, spots[0].WalkingDistance);
        Assert.Equal(35.00m, spots[0].PricePerSpot);
        Assert.Equal("Bengals", spots[0].Game!.DisplayTeam);
        Assert.Equal("Paycor Stadium", spots[0].Game!.Stadium);
    }

    [Fact]
    public async Task GetOpenSpotsAsync_SpotWithoutGame_HasNullGame()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, SampleFeed);
        ParkingFeedService service = CreateService(handler);

        var spots = await service.GetOpenSpotsAsync();

        Assert.Null(spots[1].Game);
    }

    [Fact]
    public async Task GetOpenSpotsAsync_CallsOpenSpotsJsonPath()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, SampleFeed);
        ParkingFeedService service = CreateService(handler);

        await service.GetOpenSpotsAsync();

        Assert.Equal("/open-spots.json", handler.LastRequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetOpenSpotsAsync_EmptyFeed_ReturnsEmptyList()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, "{\"spots\":[]}");
        ParkingFeedService service = CreateService(handler);

        var spots = await service.GetOpenSpotsAsync();

        Assert.Empty(spots);
    }

    [Fact]
    public async Task GetOpenSpotsAsync_ServerError_ThrowsWithFriendlyMessage()
    {
        var handler = new FakeHandler(HttpStatusCode.InternalServerError, "oops");
        ParkingFeedService service = CreateService(handler);

        var ex = await Assert.ThrowsAsync<ParkingUnavailableException>(
            () => service.GetOpenSpotsAsync());

        Assert.Equal("Parking information is currently unavailable. Please try again later.", ex.UserMessage);
    }

    [Fact]
    public async Task GetOpenSpotsAsync_NetworkFailure_ThrowsWithFriendlyMessage()
    {
        var handler = new FakeHandler(new HttpRequestException("No connection"));
        ParkingFeedService service = CreateService(handler);

        var ex = await Assert.ThrowsAsync<ParkingUnavailableException>(
            () => service.GetOpenSpotsAsync());

        Assert.Equal(ParkingFeedService.UnavailableMessage, ex.UserMessage);
    }

    [Fact]
    public async Task GetOpenSpotsAsync_Timeout_ThrowsWithFriendlyMessage()
    {
        var handler = new FakeHandler(new TaskCanceledException("Timed out"));
        ParkingFeedService service = CreateService(handler);

        var ex = await Assert.ThrowsAsync<ParkingUnavailableException>(
            () => service.GetOpenSpotsAsync());

        Assert.Equal(ParkingFeedService.UnavailableMessage, ex.UserMessage);
    }

    [Fact]
    public async Task GetOpenSpotsAsync_BrokenJson_ThrowsWithFriendlyMessage()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, "this is not json");
        ParkingFeedService service = CreateService(handler);

        var ex = await Assert.ThrowsAsync<ParkingUnavailableException>(
            () => service.GetOpenSpotsAsync());

        Assert.Equal(ParkingFeedService.UnavailableMessage, ex.UserMessage);
    }

    private static ParkingFeedService CreateService(HttpMessageHandler handler)
    {
        var options = new ParkingOptions();
        var client = new HttpClient(handler) { BaseAddress = new Uri(options.BaseUrl) };
        return new ParkingFeedService(client, Options.Create(options), NullLogger<ParkingFeedService>.Instance);
    }

    /// <summary>Pretends to be the QC Spot API so tests never touch the network.</summary>
    private sealed class FakeHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string _body = "";
        private readonly Exception? _exception;

        public Uri? LastRequestUri { get; private set; }

        public FakeHandler(HttpStatusCode statusCode, string body)
        {
            _statusCode = statusCode;
            _body = body;
        }

        public FakeHandler(Exception exception)
        {
            _exception = exception;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequestUri = request.RequestUri;
            if (_exception is not null)
            {
                throw _exception;
            }

            return Task.FromResult(new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_body, Encoding.UTF8, "application/json")
            });
        }
    }
}