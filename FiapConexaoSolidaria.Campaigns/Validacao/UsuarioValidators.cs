using FiapConexaoSolidaria.Campaigns.Dominio;
using FiapConexaoSolidaria.Campaigns.Dtos;
using FluentValidation;

namespace FiapConexaoSolidaria.Campaigns.Validacao;

public sealed class CadastrarDoadorRequestValidator : AbstractValidator<CadastrarDoadorRequest>
{
    public CadastrarDoadorRequestValidator()
    {
        RuleFor(r => r.NomeCompleto).NotEmpty().MaximumLength(150);
        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(r => r.Cpf).Must(cpf => Cpf.TentarNormalizar(cpf, out _)).WithMessage("CPF inválido.");
        RuleFor(r => r.Senha).NotEmpty().MinimumLength(8).MaximumLength(128);
    }
}

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(r => r.Email).NotEmpty();
        RuleFor(r => r.Senha).NotEmpty().MaximumLength(128);
    }
}
