using FluentValidation;
using MoneifApi.Application.DTOs;

namespace MoneifApi.Application.Validators;

public class ValidateInviteCodeRequestValidator : AbstractValidator<ValidateInviteCodeRequest>
{
    public ValidateInviteCodeRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Código é obrigatório")
            .Length(3, 100).WithMessage("Código deve ter entre 3 e 100 caracteres");
    }
}

public class CreateTransactionRequestValidator : AbstractValidator<CreateTransactionRequest>
{
    public CreateTransactionRequestValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Descrição é obrigatória")
            .Length(1, 255).WithMessage("Descrição deve ter entre 1 e 255 caracteres");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Valor deve ser maior que zero");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Tipo é obrigatório")
            .Must(BeValidTransactionType).WithMessage("Tipo deve ser 'INCOME' ou 'EXPENSE'");

        RuleFor(x => x.Date)
            .LessThanOrEqualTo(DateTime.UtcNow.AddYears(1))
            .WithMessage("Data não pode ser superior a 1 ano no futuro");

        RuleFor(x => x.Category)
            .MaximumLength(100).WithMessage("Categoria deve ter no máximo 100 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.Category));
    }

    private static bool BeValidTransactionType(string type)
    {
        return type.ToUpper() is "INCOME" or "EXPENSE";
    }
}

public class UpdateSettingsRequestValidator : AbstractValidator<UpdateSettingsRequest>
{
    public UpdateSettingsRequestValidator()
    {
        RuleFor(x => x.ExcellentThreshold)
            .GreaterThan(0).WithMessage("Threshold excelente deve ser maior que zero");

        RuleFor(x => x.GoodThreshold)
            .GreaterThan(0).WithMessage("Threshold bom deve ser maior que zero");

        RuleFor(x => x.PoorThreshold)
            .GreaterThanOrEqualTo(0).WithMessage("Threshold ruim deve ser maior ou igual a zero");

        RuleFor(x => x.Theme)
            .NotEmpty().WithMessage("Tema é obrigatório")
            .Must(BeValidTheme).WithMessage("Tema deve ser 'Light' ou 'Dark'");

        RuleFor(x => x)
            .Must(HaveValidThresholds)
            .WithMessage("Thresholds devem seguir: ExcellentThreshold > GoodThreshold > PoorThreshold >= 0");
    }

    private static bool BeValidTheme(string theme)
    {
        return theme.ToLower() is "light" or "dark";
    }

    private static bool HaveValidThresholds(UpdateSettingsRequest request)
    {
        return request.ExcellentThreshold > request.GoodThreshold &&
               request.GoodThreshold > request.PoorThreshold &&
               request.PoorThreshold >= 0;
    }
}