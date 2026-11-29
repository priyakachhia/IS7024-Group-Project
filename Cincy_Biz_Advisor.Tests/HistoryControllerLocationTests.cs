using Cincy_Biz_Advisor.Controllers;
using Cincy_Biz_Advisor.Models;
using Cincy_Biz_Advisor.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Cincy_Biz_Advisor.Tests;

public class HistoryControllerLocationTests
{
    [Fact]
    public async Task Create_ReturnsCreatedWithLocationOfCollection()
    {
        var controller = new HistoryController(new FakeHistoryService());

        ActionResult<HistoryEntry> result = await controller.Create(ValidRequest(), CancellationToken.None);

        var created = Assert.IsType<CreatedResult>(result.Result);
        Assert.Equal(201, created.StatusCode);
        // There is no GET /api/history/{id}, so Location must be the collection URL.
        Assert.Equal("/api/history", created.Location);
    }

    [Fact]
    public async Task Create_ReturnsTheSavedEntryWithTrimmedText()
    {
        var controller = new HistoryController(new FakeHistoryService());
        SaveHistoryRequest request = ValidRequest();
        request.Neighborhood = "  Over-the-Rhine  ";
        request.BusinessType = "  Cafe ";

        ActionResult<HistoryEntry> result = await controller.Create(request, CancellationToken.None);

        var created = Assert.IsType<CreatedResult>(result.Result);
        var saved = Assert.IsType<HistoryEntry>(created.Value);
        Assert.Equal("Over-the-Rhine", saved.Neighborhood);
        Assert.Equal("Cafe", saved.BusinessType);
        Assert.Equal(7, saved.Id);
    }

    private static SaveHistoryRequest ValidRequest() => new()
    {
        Neighborhood = "Over-the-Rhine",
        BusinessType = "Cafe",
        ReportedCrimes = 412,
        BuildingPermits = 87,
        SafetyScore = 62.5,
        GrowthScore = 71.0,
        OverallScore = 66
    };

    /// <summary>Pretends to save entries so tests never touch a database.</summary>
    private sealed class FakeHistoryService : IHistoryService
    {
        public Task<HistoryEntry> AddAsync(HistoryEntry entry, CancellationToken cancellationToken = default)
        {
            entry.Id = 7;
            return Task.FromResult(entry);
        }

        public Task<IReadOnlyList<HistoryEntry>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<HistoryEntry>>(new List<HistoryEntry>());
        }
    }
}