using FluentNHibernate.Data;
using NHibernate;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class UsuarioRepository : NHibernateRepositorio<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(ISessionProvider sessionProvider) : base(sessionProvider) { }

        public Usuario GetUsuarioByEmail(string email)
        {
            try
            {
                var usuario = Session.Query<Usuario>()
                                        .FirstOrDefault(u => u.Email == email && u.Empresa != null && u.Empresa.IsAtivo);

                return usuario;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter usuário", ex);
            }
        }

        public IList<Usuario> ObterTodosPorGrupoId(int grupoId, string? buscarPor = null)
        {
            try
            {
                Grupo grupoAlias = null;

                var query = Session.QueryOver<Usuario>()
                    .JoinAlias(x => x.Grupos, () => grupoAlias)
                    .Where(() => grupoAlias.Id == grupoId);

                if (!string.IsNullOrWhiteSpace(buscarPor))
                {
                    var buscarPorLike = $"%{buscarPor}%";
                    query.Where(
                        Restrictions.Disjunction()
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Nome), buscarPor, MatchMode.Anywhere))
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Apelido), buscarPor, MatchMode.Anywhere))
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Email), buscarPor, MatchMode.Anywhere))
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Documento), buscarPor, MatchMode.Anywhere))
                    );
                }

                return query.List<Usuario>();

            }
            catch (Exception ex)
            {
                throw new Exception(KeyMessages.Usuario.ErroObterUsuario);
            }
        }

        public DetachedCriteria VerificaUsuarioPermissao(Usuario usuario, int idEmpresa)
        {
            Permissao permissaoAlias = null;
            Grupo grupoAlias = null;
            PermissaoGrupo permissaoGrupoAlias = null;

            try
            {
                // Subquery: verifica se o usuário tem permissão via grupo
                var permissaoGrupoSubquery = QueryOver.Of<Usuario>()
                                                    .JoinAlias(x => x.Grupos, () => grupoAlias)
                                                    .JoinAlias(() => grupoAlias.Permissoes, () => permissaoGrupoAlias)
                                                    .Where(() => permissaoGrupoAlias.Permissao.Id == permissaoAlias.Id)
                                                    .And(u => u.Id == usuario.Id)
                                                    .And(u => permissaoGrupoAlias.Empresa.Id == idEmpresa)
                                                    .SelectList(list =>
                                                        list.Select(Projections.Property(() => permissaoGrupoAlias.Permissao.Id))
                                                    )
                                                    .DetachedCriteria;

                return permissaoGrupoSubquery;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao verificar permissão do usuário", ex);
            }
        }

        public IList<Usuario> GetAllUsuarios(string? buscarPor, StatusUsuario? status, int empresaId)
        {
            try
            {
                var query = Session.QueryOver<Usuario>()
                                .Where(u => u.Empresa.Id == empresaId);

                if (!string.IsNullOrWhiteSpace(buscarPor))
                {
                    var buscarPorLike = $"%{buscarPor}%";
                    query.Where(
                        Restrictions.Disjunction()
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Nome), buscarPor, MatchMode.Anywhere))
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Apelido), buscarPor, MatchMode.Anywhere))
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Email), buscarPor, MatchMode.Anywhere))
                            .Add(Restrictions.InsensitiveLike(Projections.Property<Usuario>(u => u.Documento), buscarPor, MatchMode.Anywhere))
                    );
                }

                if (status.HasValue)
                {
                    query.And(u => u.Status == status.Value);
                }

                return query.List();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter todos os usuários", ex);
            }
        }

        public IList<Usuario> ObterPorIds(IList<int> ids)
        {
            try
            {
                return Session.Query<Usuario>()
                                .Where(u => ids.Contains(u.Id) && u.IsAtivo)
                                .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter usuários por IDs", ex);
            }
        }

        public String GetNomeUsuario(int usuarioId, int empresaId)
        {
            try
            {
                var usuario = Session.Query<Usuario>()
                                .Where(u => u.Id == usuarioId && u.Empresa.Id == empresaId && u.IsAtivo)
                                .Select(u => u.Nome)
                                .FirstOrDefault();

                return usuario ?? string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter nome do usuário", ex);
            }
        }

        public Usuario GetUsuarioByEmailAndEmpresaId(string email, int empresaId)
        {
            try
            {
                var usuario = Session.Query<Usuario>()
                                        .FirstOrDefault(u => u.Email == email && u.Empresa.Id == empresaId && u.Empresa.IsAtivo);
                return usuario;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter usuário", ex);
            }
        }
    }
}
