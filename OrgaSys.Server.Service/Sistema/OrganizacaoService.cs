using OrgaSys.Server.Repository.Sistema;
using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Sistema
{
    public class OrganizacaoService : IOrganizacaoService
    {
        private readonly IOrganizacaoRepository _organizacaoRepository;

        public OrganizacaoService(IOrganizacaoRepository organizacaoRepository)
        {
            _organizacaoRepository = organizacaoRepository;
        }
        public Organizacao GetById(int organizacaoId)
        {
            return _organizacaoRepository.GetById(organizacaoId);
        }
    }
}
