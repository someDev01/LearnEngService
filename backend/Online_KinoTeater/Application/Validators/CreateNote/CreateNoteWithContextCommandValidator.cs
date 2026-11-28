using Application.Note.Commands.CreateNote;
using FluentValidation;

namespace Application.Validators.CreateNote;

public class CreateNoteWithContextCommandValidator: AbstractValidator<CreateNoteWithContextCommand>
{
    public CreateNoteWithContextCommandValidator()
    {
        RuleFor(p => p.Word)
            .NotNull().WithMessage("Поле 'Слово' не указано")
            .NotEmpty().WithMessage("Поле 'Слово' не может быть пустым")
            .MaximumLength(20).WithMessage("Максимальная длина поля 'Слова' 20 символов")
            .MinimumLength(2).WithMessage("Минимальная длина поля 'Слова' 2 символа");

        RuleFor(p => p.Context)
            .NotNull().WithMessage("Поле 'Контекст' не указан")
            .NotEmpty().WithMessage("Поле 'Контекст' не может быть пустым")
            .MaximumLength(100).WithMessage("Максимальная длина поля 'Контекста' 100 символов")
            .MinimumLength(6).WithMessage("Минимальная длина поля 'Контекста' 6 символа");
    }
}
