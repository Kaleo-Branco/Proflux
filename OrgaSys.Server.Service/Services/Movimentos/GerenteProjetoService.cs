using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class GerenteProjetoService : IGerenteProjetoService
    {
        private readonly IGerenteProjetoRepository _gerenteProjetoRepository;

        public GerenteProjetoService(IGerenteProjetoRepository gerenteProjetoRepository)
        {
            _gerenteProjetoRepository = gerenteProjetoRepository;
        }

        public void Salvar(int empresaId, int projetoId, GerenteProjeto gerenteProjeto)
        {
            if (gerenteProjeto == null)
                throw new FactoringException("Gerenet não pode ser vazio.");

            gerenteProjeto.EmpresaId = empresaId;

            try
            {
                _gerenteProjetoRepository.Salvar(gerenteProjeto);
            }
            catch (Exception ex)
            {
                throw new FactoringException("Erro ao salvar gerente do projeto.", ex);
            }
        }

        public IList<Projeto> GetProjetosGerenciadosPorUsuario(Usuario usuario, int empresaId)
        {
            GerenteProjeto gerenteProjetoAlias = null;

            // 1. Buscar todos os GerenteProjeto do usuário
            var gerenteProjetos = _gerenteProjetoRepository.Session.QueryOver<GerenteProjeto>()
                .Where(gp => gp.EntidadeId == usuario.Id &&
                             gp.EntidadeGerente == TipoEntidade.Usuario &&
                             gp.EmpresaId == empresaId)
                .List();

            // 2. Extrair os ProjetoId
            var projetoIds = gerenteProjetos
                .Where(gp => gp.Projeto != null)
                .Select(gp => gp.Projeto.Id)
                .Distinct()
                .ToList();

            // 3. Consultar todos os projetos com esses IDs
            IList<Projeto> projetos = new List<Projeto>();
            if (projetoIds.Any())
            {
                projetos = _gerenteProjetoRepository.Session.QueryOver<Projeto>()
                    .WhereRestrictionOn(p => p.Id).IsIn(projetoIds)
                    .List();
            }

            return projetos;
        }
    }
}
