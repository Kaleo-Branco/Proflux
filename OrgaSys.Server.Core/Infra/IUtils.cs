using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Infra;

public interface IUtils
{
    bool IsAspNetApplication { get; }

    string PathRaizApp { get; }

    string ObterAppSettings(string key);

    string CreateRandomPassword(int passwordLength);
}
