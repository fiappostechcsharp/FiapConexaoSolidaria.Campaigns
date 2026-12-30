using FiapConexaoSolidaria.Campaigns.Dtos;
using FluentValidation;

namespace FiapConexaoSolidaria.Campaigns.Validacao;

public sealed class DoarRequestValidator : AbstractValidator<DoarRequest>
{
    public DoarRequestValidator()
    {
        RuleFor(r => r.IdCampanha).NotEmpty();
        RuleFor(r => r.ValorDoacao)
            .GreaterThan(0).WithMessage("O valor da doação deve ser maior que zero.")
            .PrecisionScale(18, 2, true);
    }
}
