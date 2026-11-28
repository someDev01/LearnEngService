using Application.Auth.Commands.VerifyAdmin;
using Application.Common.Email;
using FluentValidation;

namespace Application.Validators.VerifyCodeAdmin;

public class VerificationCodeAdminCommandValidator: AbstractValidator<VerificationCodeAndSecretAdminCommand>
{
    public VerificationCodeAdminCommandValidator()
    {
        RuleFor(p => p.Email)
            .NotEmpty().WithMessage("Заполните поле 'Email'");

        When(e => !string.IsNullOrWhiteSpace(e.Email), () =>
        {
            RuleFor(p => p.Email)
                .Must(e => e.IsValidEmailAndGmail()).WithMessage("Поле 'Email' должно содержать @mail и .ru");
        });

        RuleFor(p => p.Code)
            .NotEmpty().WithMessage("Введите поле 'Код'")
            .Length(5).WithMessage("Поле 'Код' должно быть 5-и значным");
    }
}
