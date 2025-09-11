using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Movimentos;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class ProjetoService : IProjetoService
    {
        private readonly IProjetoRepository _projetoRepository;
        private readonly IGerenteProjetoRepository _gerenteProjetoRepository;
        private readonly IColunaService _colunaService;

        public ProjetoService(
            IProjetoRepository projetoRepository,
            IColunaService colunaService,
            IGerenteProjetoRepository gerenteProjetoRepository)
        {
            _projetoRepository = projetoRepository;
            _colunaService = colunaService;
            _gerenteProjetoRepository = gerenteProjetoRepository;
        }

        public void Salvar(int empresaId, int usuarioId, Projeto projeto)
        {
            if (projeto == null)
                throw new ArgumentNullException(nameof(projeto));

            projeto.UsuarioCriacaoId = usuarioId;
            projeto.EmpresaId = empresaId;

            _projetoRepository.Salvar(projeto);

            if (projeto.Colunas != null && projeto.Colunas.Count > 0)
            {
                foreach(var coluna in projeto.Colunas)
                {
                    coluna.UsuarioCriacao = usuarioId;
                    coluna.EmpresaId = empresaId;
                    coluna.Projeto = projeto;

                    _colunaService.Salvar(empresaId, usuarioId, coluna);
                }
            }

            if (projeto.Gerentes != null && projeto.Gerentes.Count > 0)
            {
                foreach(var gerente in projeto.Gerentes)
                {
                    gerente.EmpresaId = empresaId;
                    gerente.Projeto = projeto;

                    _gerenteProjetoRepository.Salvar(gerente);
                }
            }
        }
    }
}