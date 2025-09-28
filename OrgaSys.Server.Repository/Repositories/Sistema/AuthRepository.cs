using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NHibernate;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class AuthRepository : NHibernateRepositorio<Usuario> ,IAuthRepository
    {
        private readonly IConfiguration _configuration;

        public AuthRepository( ISessionProvider sessionProvider, IConfiguration configuration) : base(sessionProvider)
        {
            _configuration = configuration;
        }

        public void SalvarNovoCadastro(Usuario usuario, Empresa empresa)
        {
            using (var transaction = Session.GetCurrentTransaction()?.IsActive == true ? null : Session.BeginTransaction())
            {
                try
                {
                    Session.Save(empresa);
                    Session.Flush();

                    empresa.SetTenantName();
                    Session.Update(empresa);

                    usuario.Empresa = empresa;
                    Session.Save(usuario);

                    transaction?.Commit();
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new FactoringException("Ocorreu um erro ao fazer um novo cadastro, tente novamente mais tarde.");
                }
            }
        }

        public void CreateTenantDatabase(string tenantName)
        {
            // Obtém o diretório raiz da aplicação
            string rootPath = AppDomain.CurrentDomain.BaseDirectory;
            string modelDir = Path.Combine(rootPath, "DataBaseModel");

            // Garante que a pasta existe
            if (!Directory.Exists(modelDir))
                Directory.CreateDirectory(modelDir);

            string novoBanco = tenantName;
            string backupPath = Path.Combine(modelDir, "Tenant_Modelo.bak");
            string dataPath = Path.Combine(modelDir, $"{novoBanco}.mdf");
            string logPath = Path.Combine(modelDir, $"{novoBanco}_log.ldf");

            // Obtém a string de conexão do appsettings.json e troca o banco para master
            string adminConnectionString = _configuration.GetConnectionString("TenantConnection")
                .Replace("{TenantDB}", "master");

            string logicalDataName = null;
            string logicalLogName = null;

            try
            {
                using (var connection = new SqlConnection(adminConnectionString))
                {
                    connection.Open();

                    // 1. Sempre faz backup do modelo antes do restore
                    string backupSql = @"
                        BACKUP DATABASE Tenant_Modelo
                        TO DISK = @BackupPath
                        WITH FORMAT, INIT, NAME = 'Backup do Tenant_Modelo';
                    ";
                    using (var cmd = new SqlCommand(backupSql, connection))
                    {
                        cmd.Parameters.AddWithValue("@BackupPath", backupPath);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Descobre os nomes lógicos dos arquivos do backup
                    using (var cmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @BackupPath", connection))
                    {
                        cmd.Parameters.AddWithValue("@BackupPath", backupPath);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var type = reader["Type"].ToString();
                                if (type == "D")
                                    logicalDataName = reader["LogicalName"].ToString();
                                else if (type == "L")
                                    logicalLogName = reader["LogicalName"].ToString();
                            }
                        }
                    }

                    if (logicalDataName == null || logicalLogName == null)
                        throw new Exception("Não foi possível identificar os nomes lógicos dos arquivos do banco modelo.");

                    // 3. Restaura o banco com novo nome
                    string restoreSql = $@"
                        RESTORE DATABASE [{novoBanco}]
                        FROM DISK = @BackupPath
                        WITH MOVE @LogicalDataName TO @DataPath,
                             MOVE @LogicalLogName TO @LogPath,
                             REPLACE;
                    ";
                    using (var cmd = new SqlCommand(restoreSql, connection))
                    {
                        cmd.Parameters.AddWithValue("@BackupPath", backupPath);
                        cmd.Parameters.AddWithValue("@LogicalDataName", logicalDataName);
                        cmd.Parameters.AddWithValue("@DataPath", dataPath);
                        cmd.Parameters.AddWithValue("@LogicalLogName", logicalLogName);
                        cmd.Parameters.AddWithValue("@LogPath", logPath);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new FactoringException($"Erro ao criar o banco de dados do tenant {tenantName}: {ex.Message}");
            }
        }
    }
}
