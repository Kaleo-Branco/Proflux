using OrgaSys.Server.Infra;
using OrgaSys.Server.Repository.Infra;
using OrgaSys.Server.Repository.Sistema;
using OrgaSys.Server.Service.Connection;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Core.Infra;
using OrgaySys.Server.Repository.Infra;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Registra automaticamente todos os serviços e repositórios
builder.Services.AddServicesAndRepositories(
    Assembly.GetExecutingAssembly(), // Assembly atual
    typeof(UsuarioService).Assembly, // Assembly do OrgaSys.Server.Service
    typeof(UsuarioRepository).Assembly // Assembly do OrgaSys.Server.Repository
);

// Adicione serviços necessários
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração do banco de dados
var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection string is not configured.");

// Cria e registra o SessionFactory como singleton
var sessionFactory = SessionFactoryCreator.BuildSessionFactory("default", defaultConnectionString);
SessionFactoryContainer.Current.Add("default", sessionFactory);
builder.Services.AddSingleton<NHibernate.ISessionFactory>(sessionFactory);

builder.Services.AddScoped<NHibernate.ISession>(provider =>
{
    var sessionFactory = provider.GetRequiredService<NHibernate.ISessionFactory>();
    return sessionFactory.OpenSession();
});

// Adicione o registro do serviço tenant logo abaixo:
builder.Services.AddScoped<ICurrentTenantService, CurrentTenantService>();

var app = builder.Build();

// Configure o pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
