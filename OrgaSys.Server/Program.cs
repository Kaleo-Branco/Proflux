using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Infra;
using OrgaSys.Server.Repository.Infra;
using OrgaSys.Server.Repository.Sistema;
using OrgaSys.Server.Service.Connection;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Core.Infra;
using OrgaySys.Server.Repository.Infra;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Adicione serviços necessários
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

// Registro dos serviços da aplicação necessários para NHibernate
builder.Services.AddScoped<ICurrentContext, CurrentContext>();
builder.Services.AddScoped<IAplicacaoService, AplicacaoService>();
builder.Services.AddSingleton<ICacheManager, MemoryCacheManager>();
builder.Services.AddSingleton<IUtils, Utils>();

// NOVA ABORDAGEM: Configuração do NHibernate usando Options Pattern
builder.Services.AddNHibernate(options =>
{
    options.DefaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.TenantConnectionStringTemplate = builder.Configuration.GetConnectionString("TenantConnection");
    options.EnableSchemaUpdate = builder.Environment.IsDevelopment();
    options.EnableLogging = builder.Environment.IsDevelopment();
});

// Registrar o resolver de connection strings
builder.Services.AddScoped<IConnectionStringResolver, ConnectionStringResolver>();

// Corrigir: SessionFactoryProvider deve ser Scoped para evitar dependência de serviço Scoped em Singleton
builder.Services.AddScoped<ISessionFactoryProvider, SessionFactoryProvider>();
// Registra automaticamente todos os serviços e repositórios
builder.Services.AddServicesAndRepositories(
    Assembly.GetExecutingAssembly(), // Assembly atual
    typeof(UsuarioService).Assembly, // Assembly do OrgaSys.Server.Service
    typeof(UsuarioRepository).Assembly // Assembly do OrgaSys.Server.Repository
);

// Registro dos serviços restantes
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
