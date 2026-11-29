using Cincy_Biz_Advisor.Models;
using Cincy_Biz_Advisor.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cincy_Biz_Advisor.Pages;

public class ParkingModel : PageModel
{
    private readonly IParkingFeedService _parkingFeedService;

    public ParkingModel(IParkingFeedService parkingFeedService)
    {
        _parkingFeedService = parkingFeedService;
    }

    public IReadOnlyList<ParkingSpot> Spots { get; private set; } = [];

    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            Spots = await _parkingFeedService.GetOpenSpotsAsync(cancellationToken);
        }
        catch (ParkingUnavailableException ex)
        {
            ErrorMessage = ex.UserMessage;
        }
    }
}