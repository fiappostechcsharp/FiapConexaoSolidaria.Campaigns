using FiapConexaoSolidaria.Campaigns.Dtos;
using FluentValidation;

namespace FiapConexaoSolidaria.Campaigns.Validacao;

// A regra de data de fim no passado fica no CampanhaService: na edição depende da data já gravada.
public sealed class SalvarCampanhaRequestValidator : AbstractValidator<SalvarCampanhaRequest>
{
    public SalvarCampanhaRequestValidator()
    {
        RuleFor(r => r.Titulo).NotEmpty().MaximumLength(150);
        RuleFor(r => r.Descricao).NotEmpty().MaximumLength(2000);
        RuleFor(r => r.DataInicio).NotNull();
        RuleFor(r => r.DataFim).NotNull();
        RuleFor(r => r.DataFim)
            .GreaterThan(r => r.DataInicio)
            .When(r => r.DataInicio is not null && r.DataFim is not null)
            .WithMessage("A data de fim deve ser posterior à data de início.");
        RuleFor(r => r.MetaFinanceira)
            .GreaterThan(0).WithMessage("A meta financeira deve ser maior que zero.")
            .PrecisionScale(18, 2, true);
        RuleFor(r => r.Status).NotNull();
    }
}
