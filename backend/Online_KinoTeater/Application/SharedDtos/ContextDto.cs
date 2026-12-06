namespace Application.SharedDtos;

public record ContextDto(
    Guid YoutubeVideoId,
    string YoutubeId,
    string YoutubeVideoTitle,
    string Context,
    int Hours,
    int Minutes,
    int Seconds);