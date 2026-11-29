namespace Cincy_Biz_Advisor.Models;

/// <summary>
/// The JSON feed from the QC Spot group (/open-spots.json): {"spots":[ ... ]}.
/// Only the fields we show are listed here; other fields in the feed are ignored.
/// </summary>
public sealed class ParkingFeed
{
    public IReadOnlyList<ParkingSpot> Spots { get; init; } = [];
}

/// <summary>One parking spot that still has space.</summary>
public sealed class ParkingSpot
{
    public string Id { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public int AvailableSpaces { get; init; }
    public double WalkingDistance { get; init; }
    public string WalkingDistanceUnit { get; init; } = "miles";
    public string DistanceFrom { get; init; } = string.Empty;
    public decimal PricePerSpot { get; init; }
    public ParkingGame? Game { get; init; }
}

/// <summary>The game the parking spot is offered for.</summary>
public sealed class ParkingGame
{
    public string DisplayTeam { get; init; } = string.Empty;
    public string Opponent { get; init; } = string.Empty;
    public string Stadium { get; init; } = string.Empty;
    public DateTimeOffset Start { get; init; }
}