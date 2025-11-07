using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IGerenteProjetoService
    {
        void Salvar(int empresaId, int projetoId, GerenteProjeto gerenteProjeto);
        IList<Projeto> GetProjetosGerenciadosPorUsuario(Usuario usuario, int empresaId);
    }
}
