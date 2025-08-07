using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Infra;
using OrgaSys.Server.Repository.Repositories.Sistema;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Core.Infra;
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

builder.Services.AddScoped<NHibernate.ISession>(provider =>
{
    var sessionFactory = provider.GetRequiredService<NHibernate.ISessionFactory>();
    return sessionFactory.OpenSession();
});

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

// Configuração do banco de dados
var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection string is not configured.");

SessionFactoryContainer.Current.Add("default", SessionFactoryCreator.BuildSessionFactory("default", defaultConnectionString));

app.Run();
