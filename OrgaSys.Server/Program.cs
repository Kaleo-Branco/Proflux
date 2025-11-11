using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Infra;
using OrgaSys.Server.Repository.Repositories.Sistema;
using OrgaSys.Server.Service.Sistema;
using System.Reflection;
using System.Text;
using System.Security.Claims;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Context;
using OrgaSys.Server.Repository.Repositories.Infra;

var builder = WebApplication.CreateBuilder(args);

// Configurações de email
var emailSettings = builder.Configuration.GetSection("EmailSettings");

builder.Services.AddScoped<IEmailRepository>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var emailSettings = configuration.GetSection("EmailSettings");
    return new EmailRepository(
        emailSettings["SmtpServer"],
        int.Parse(emailSettings["SmtpPort"]),
        emailSettings["SmtpUser"],
        emailSettings["SmtpPass"],
        emailSettings["From"]
    );
});

// Registra automaticamente todos os serviços e repositórios
builder.Services.AddServicesAndRepositories(
    Assembly.GetExecutingAssembly(), // Assembly atual
    typeof(UsuarioService).Assembly, // Assembly do OrgaSys.Server.Service
    typeof(UsuarioRepository).Assembly // Assembly do OrgaSys.Server.Repository
);

// Adicione serviços necessários
builder.Services
    .AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new FlexibleEnumJsonConverterFactory());
        o.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração do banco de dados
var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection string is not configured.");

// Registro do ISessionFactory como singleton
builder.Services.AddSingleton<NHibernate.ISessionFactory>(provider =>
{
    return SessionFactoryCreator.BuildSessionFactory("default", defaultConnectionString);
});

// Registro do ISession como scoped
//builder.Services.AddScoped<NHibernate.ISession>(provider =>
//{
//    var sessionFactory = provider.GetRequiredService<NHibernate.ISessionFactory>();
//    return sessionFactory.OpenSession();
//});

// CurrentContextProvider e outros serviços
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentContextProvider, CurrentContextProvider>();
builder.Services.AddScoped<ISessionProvider, SessionProvider>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped<IAutoMapperToMapperMethods, AutoMapperToMapperMethods>();

// Configuração de autenticação JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    var key = builder.Configuration["Jwt:Key"];
    var issuer = builder.Configuration["Jwt:Issuer"];
    var audience = builder.Configuration["Jwt:Audience"];

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name,
        ClockSkew = TimeSpan.Zero
    };

    options.SaveToken = true;
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure o pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseMiddleware<NHibernateSessionMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseDefaultFiles();
app.UseStaticFiles();

// Configuração do banco de dados para uso global (SessionFactoryContainer)
SessionFactoryContainer.Current.Add("default", SessionFactoryCreator.BuildSessionFactory("default", defaultConnectionString));

// Exemplo de configuração FluentNHibernate (ajuste conforme necessário)
Fluently.Configure()
    .Database(MsSqlConfiguration.MsSql2012.ConnectionString(defaultConnectionString))
    .CurrentSessionContext<LazySessionContext>() // Adicione esta linha!
    // ...restante da configuração
;

app.Run();
