using Domain.Model.Common;
using Domain.Model.ValueObjects;

namespace Domain.Model.Entyties;

public class Note : Entity
{
    public Guid UserId { get; set; }

    public string Word { get; set; } = string.Empty;

    public List<string> Translations { get; set; } = [];

    public Transcription Transcription { get; set; }

    public Lvl? Lvl { get; set; }

    public List<Example> Examples { get; set; } = [];

    public int RepetitionScore { get; set; }

    public DateTime? LastTrainedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public IReadOnlyCollection<Source> Sources => _sources.AsReadOnly();

    private List<Source> _sources = [];

    protected Note() { }

    private Note(
        Guid userId,
        string word,
        List<string>? translations,
        Transcription transcription,
        List<Example>? examples,
        Lvl? lvl = null,
        Source? source = null)
    {
        UserId = userId;
        Word = word;
        Translations = translations ?? [];
        Transcription = transcription;
        Examples = examples ?? [];
        RepetitionScore = 0;
        Lvl = lvl;
        CreatedAt = DateTime.UtcNow;
        LastTrainedAt = null;
        _sources = source is null ? [] : [source];
    }

    public static Result<Note> Create(
        Guid userId,
        string word,
        List<string>? translations,
        Transcription transcription,
        List<Example>? examples,
        Lvl? lvl = null,
        Source? source = null)
    {
        if (string.IsNullOrWhiteSpace(word))
            return Result<Note>.Failure("Слово заметки на не указано");

        if (transcription is null)
            return Result<Note>.Failure("Транскрипция слова не может быть пустая");

        if (translations?.Count > 3)
            return Result<Note>.Failure("Переводов слова не может быть  больше 3");

        if (examples?.Count > 3)
            return Result<Note>.Failure("Примеров слова не может быть больше 3");

        return Result<Note>.Success(new Note(
            userId,
            word,
            translations ?? [],
            transcription,
            examples ?? [],
            lvl,
            source));
    }

    #region UPDATE PROPETIES
    public Result UpdateWord(string word)
    {
        if (string.IsNullOrWhiteSpace(word))
            return Result.Failure("Слово для изменения не указано");

        Word = word;
        return Result.Success();
    }

    public Result UpdateTranslations(List<string> translations)
    {
        if (translations is null || !translations.Any())
            return Result.Failure("Перевод для изменения не указан");

        Translations = translations;
        return Result.Success();
    }

    public Result UpdateRepetitionScore(bool isCorrect)
    {
        if (isCorrect)
            RepetitionScore++;
        else
            RepetitionScore--;

        RepetitionScore = Math.Max(0, RepetitionScore);
        LastTrainedAt = DateTime.UtcNow;

        return Result.Success();
    }
    #endregion

    #region UPDATE VALUEOBJECTS
    public Result UpdateExamples(List<Example> examples)
    {
        if (examples is null || examples.Count == 0)
            return Result.Failure("Пример для изменения не указан");

        Examples = examples ?? [];
        return Result.Success();
    }

    public Result AddSource(Source source)
    {
        if (source is null)
            return Result.Failure("Источник контекста заметки не указан");

        if (_sources.Any(s => s.YoutubeVideoId == source.YoutubeVideoId &&
                              s.Hours == source.Hours && 
                              s.Minutes == source.Minutes && 
                              s.Seconds == source.Seconds))
            return Result.Failure("Такой источник контекста в заметке уже есть");
        
        _sources.Add(source);
        return Result.Success();
    }

    public Result RemoveSource(Guid youtubeVideoId, int hours, int minutes, int seconds)
    {
        var existingSource = _sources
            .FirstOrDefault(s => s.YoutubeVideoId == youtubeVideoId && 
                                 s.Hours == hours && 
                                 s.Minutes == minutes && 
                                 s.Seconds == seconds);
        if (existingSource is null)
            return Result.Failure("Такого источника контекста в заметке нет");
        
        _sources.Remove(existingSource);
        return Result.Success();
    }
    #endregion
}
