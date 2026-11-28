using Application.Auth.Commands.Send;
using Application.Common.Email;
using FluentValidation;

namespace Application.Validators.SendVerify;

public class SendVerificationsCodeCommandValidator: AbstractValidator<SendAuthenticationCodeCommand>
{
    public SendVerificationsCodeCommandValidator()
    {
        RuleFor(p => p.Email)
            .NotEmpty().WithMessage("Заполните поле 'Email'");

        When(e => !string.IsNullOrWhiteSpace(e.Email), () =>
        {
            RuleFor(p => p.Email)
                .Must(e => e.IsValidEmailAndGmail()).WithMessage("Некорректный формат поля 'Email'. Поле 'Email' содержит '@' и оканчивается на .ru или .com");
        });
    }
}