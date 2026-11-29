# Feature Spec: Game-Day Parking (consume another group's API)

## User Story
As a small-business owner or visitor planning around a Cincinnati game day,
I want to see open parking spots with price, walking distance and game time,
so that I can decide where to park and how traffic may affect my business.

## Data Source
- QC Spot group's public JSON feed: GET /open-spots.json
- Base URL: https://qc-spot-app-bkggbag2h6cjf6at.westus3-01.azurewebsites.net/
- Configured in appsettings.json under "Parking" (not hard-coded).
- Game start times arrive in UTC and are displayed in Eastern Time.

## Acceptance Criteria
1. Given the feed is available, when I open /Parking, then I see a table with
   address, spaces, walking distance, price, game and start time.
2. Given the feed returns no spots, then I see "No open parking spots are listed right now."
3. Given the feed is down, slow or returns bad data, then I see a friendly
   message and no stack trace or crash.
4. The page uses HTML and CSS only; styles are scoped with a `parking-` prefix
   so other pages are not affected.
5. The table has a caption and column headers, and text/background colors
   meet contrast requirements.
6. Game start times display in Eastern Time on every machine, including the
   UTC-based Azure server.
7. Automated tests cover success, empty feed, and failure cases using a fake
   HTTP handler (no real network calls).

## Out of Scope
- Booking or paying for a spot.
- Saving parking data to our database.