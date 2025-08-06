using NHibernate;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Repository.Infra;
using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Movimentos
{
    public class ProjetoRepository : NHibernateRepositorio<Projeto>, IProjetoRepository
    {
        public IList<Projeto> GetAllProjetos()
        {
            var projeto = Session.QueryOver<Projeto>()
                                //.Where(o => o.EmpresaId == empresaId)
                                //.And(o => o.Situacao == SituacaoFomentoProducao.EmDigitacao)
                                //.And(o => !o.IsDeletado)
                                .List();
            return projeto;
        }
    }
}
