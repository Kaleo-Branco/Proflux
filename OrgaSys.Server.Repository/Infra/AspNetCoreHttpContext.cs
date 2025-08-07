using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Infra
{
    public static class AspNetCoreHttpContext
    {
        public static IHttpContextAccessor HttpContextAccessor { get; set; }

        public static Microsoft.AspNetCore.Http.HttpContext Current => HttpContextAccessor?.HttpContext;
    }
}
