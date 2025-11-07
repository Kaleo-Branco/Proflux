using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Repository.Repositories.Infra;
using System.Collections.Generic;
using static OrgaSys.Server.Core.Domain.ValueObject.PermissionKey.Movimentos;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public interface IColunaRepository : IRepository<Coluna>
    {
        int ObterTotalDeColunas(int projetoId);
    }
}
