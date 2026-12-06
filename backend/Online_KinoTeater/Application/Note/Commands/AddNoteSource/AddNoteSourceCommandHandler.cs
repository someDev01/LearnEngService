using Application.Interfaces.NoteCache;
using Application.Interfaces.NotePolicy;
using Application.Interfaces.UnitOfWork;
using Application.SharedDtos;
using Domain.Model.Common;
using Domain.Model.ValueObjects;
using Domain.Repositories.Note;
using MediatR;

namespace Application.Note.Commands.AddNoteSource;

public class AddNoteSourceCommandHandler(INoteRepository noteRepository,
    INotePolicyService notePolicyService,
    INoteCacheService noteCacheService,
    IUnitOfWork unitOfWork): IRequestHandler<AddNoteSourceCommand, Result<ContextDto>>
{
    public async Task<Result<ContextDto>> Handle(AddNoteSourceCommand request, CancellationToken cancellationToken)
    {
        #region CHECK RATE LIMIT
        var noteRateLimitResult = await notePolicyService.CheckRateLimitAsync(request.UserId);
        if (!noteRateLimitResult.IsSuccess)
            return Result<ContextDto>.Failure(noteRateLimitResult.Error!);
        #endregion
        
        var existingNote = await noteRepository.GetByIdAsync(request.NoteId, cancellationToken);
        if(existingNote is null)
            return Result<ContextDto>.Failure("Заметка с таким id отсутствует");
        
        var sourceResult = Source.Create(
            request.YoutubeVideoId,
            request.YoutubeId,
            request.YoutubeVideoTitle,
            request.Context,
            request.Hours,
            request.Minutes,
            request.Seconds);
        if (!sourceResult.IsSuccess)
            return Result<ContextDto>.Failure(sourceResult.Error!);
        var source = sourceResult.Value;
        
        var addingResult = existingNote.AddSource(source!);
        if (!addingResult.IsSuccess)
            return Result<ContextDto>.Failure(addingResult.Error!);
        
        await unitOfWork.CommitAsync(cancellationToken);

        var contextDto = new ContextDto(
            source.YoutubeVideoId,
            source.YoutubeId,
            source.YoutubeVideoTitle,
            source.Context,
            source.Hours,
            source.Minutes,
            source.Seconds);

        #region SET RATE LIMIT
        await notePolicyService.SetRateLimitAsync(request.UserId);
        #endregion

        #region SET DAILY LIMIT
        await notePolicyService.IncrementCreateDailyLimitAsync(request.UserId);
        #endregion

        #region DELETE KEYS
        await noteCacheService.InvalidateNotesAsync(request.UserId);
        await noteCacheService.InvalidatePagedNotesAsync(request.UserId, cancellationToken);
        #endregion
        
        return Result<ContextDto>.Success(contextDto);    
    }
}