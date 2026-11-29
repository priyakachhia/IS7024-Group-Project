using System.Net.Http.Json;
using System.Text.Json;
using Cincy_Biz_Advisor.Models;
using Microsoft.Extensions.Options;

namespace Cincy_Biz_Advisor.Services;

/// <summary>
/// Settings for the QC Spot parking feed (another student group's API),
/// read from the "Parking" section of appsettings.json.
/// </summary>
public sealed class ParkingOptions
{
    public const string SectionName = "Parking";

    public string BaseUrl { get; set; } = "https://qc-spot-app-bkggbag2h6cjf6at.westus3-01.azurewebsites.net/";
    public string FeedPath { get; set; } = "open-spots.json";
    public int TimeoutSeconds { get; set; } = 15;
}

/// <summary>
/// Thrown when the parking feed cannot be reached or read.
/// UserMessage is safe to show on the page; the inner exception has the details for the log.
/// </summary>
public sealed class ParkingUnavailableException : Exception
{
    public string UserMessage { get; }

    public ParkingUnavailableException(string userMessage, Exception? innerException = null)
        : base("The parking feed is unavailable.", innerException)
    {
        UserMessage = userMessage;
    }
}

/// <summary>Reads open parking spots from the other group's feed. An interface so tests can use a fake.</summary>
public interface IParkingFeedService
{
    Task<IReadOnlyList<ParkingSpot>> GetOpenSpotsAsync(CancellationToken cancellationToken = default);
}

public sealed class ParkingFeedService : IParkingFeedService
{
    public const string UnavailableMessage = "Parking information is currently unavailable. Please try again later.";

    private readonly HttpClient _httpClient;
    private readonly ParkingOptions _options;
    private readonly ILogger<ParkingFeedService> _logger;

    public ParkingFeedService(HttpClient httpClient, IOptions<ParkingOptions> options, ILogger<ParkingFeedService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ParkingSpot>> GetOpenSpotsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            ParkingFeed? feed = await _httpClient.GetFromJsonAsync<ParkingFeed>(_options.FeedPath, cancellationToken);
            return feed?.Spots ?? [];
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not reach the parking feed.");
            throw new ParkingUnavailableException(UnavailableMessage, ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            // The HttpClient timed out (the user did not cancel).
            _logger.LogWarning(ex, "The parking feed timed out.");
            throw new ParkingUnavailableException(UnavailableMessage, ex);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "The parking feed returned data we could not read.");
            throw new ParkingUnavailableException(UnavailableMessage, ex);
        }
    }
}