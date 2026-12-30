using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using FiapConexaoSolidaria.Campaigns.Configuracao;
using FiapConexaoSolidaria.Campaigns.Dados;
using FiapConexaoSolidaria.Campaigns.Erros;
using FiapConexaoSolidaria.Campaigns.Servicos;
using FiapConexaoSolidaria.Campaigns.Validacao;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

var jwt = configuration.GetSection(JwtOptions.Secao).Get<JwtOptions>() ?? new JwtOptions();
if (Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32)
{
    throw new InvalidOperationException("Jwt:SecretKey deve ter pelo menos 32 bytes.");
}

builder.Services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Secao));
builder.Services.Configure<GestorInicialOptions>(configuration.GetSection(GestorInicialOptions.Secao));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
            NameClaimType = ClaimsDoToken.Nome,
            RoleClaimType = ClaimsDoToken.Perfil,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddDbContext<CampanhasDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("Postgres"), npgsql => npgsql.EnableRetryOnFailure()));
builder.Services.AddMensageria(configuration);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<CampanhaService>();
builder.Services.AddScoped<DoacaoService>();

ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("pt-BR");
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<RegraDeNegocioExceptionHandler>();

// O MassTransit registra sozinho o health check do broker.
builder.Services.AddHealthChecks().AddDbContextCheck<CampanhasDbContext>("postgres");

builder.Services
    .AddControllers(options =>
    {
        options.Filters.Add<ValidacaoActionFilter>();
        // Obrigatoriedade fica com o FluentValidation, com mensagem em português.
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false)));

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Conexão Solidária - API de Campanhas", Version = "v1" });
    options.IncludeXmlComments(typeof(Program).Assembly);
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole apenas o token devolvido no login."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

await app.InicializarBancoAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Fica ligado em todo ambiente: a correção do projeto é feita pelo Swagger.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
// Sem dependências: usado no liveness, para banco fora do ar não reiniciar o pod.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });

await app.RunAsync();
