using Application.Note.Commands.CreateNote;
using FluentValidation;

namespace Application.Validators.CreateNote;

public class CreateNoteCommandValidator: AbstractValidator<CreateNoteCommand>
{
    public CreateNoteCommandValidator()
    {
        RuleFor(p => p.EnglishName)
            .NotNull().WithMessage("Поле 'Слово' не указано")
            .NotEmpty().WithMessage("Поле 'Слово' не может быть пустым")
            .MaximumLength(25).WithMessage("Максимальная длина поле 'Слова' 25 символов")
            .MinimumLength(2).WithMessage("Минимальная длина поле 'Слова' 2 символа");

        RuleFor(p => p.Examples)
            .Must(ex => ex?.Count <= 3)
            .WithMessage("Максимальное кол-во значений поля 'Пример' которое можно указать - 3");
        
        RuleFor(p => p.Translations)
            .Must(t => t?.Count <= 3)
            .WithMessage("Максимальное кол-во значений поля 'Перевод' которое можно указать - 3");
    }
}
