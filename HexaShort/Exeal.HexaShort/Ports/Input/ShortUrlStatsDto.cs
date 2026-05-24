namespace Exeal.HexaShort.Ports.Input;

public record ShortUrlStatsDto
(
    string Slug,
    string DestinationUrl,
    DateTime CreatedAt,
    int ClickCount,
    int UniqueVisitorCount
);
