using OrgaSys.Server.Core.Entidade.Movimentos;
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
    }
}
