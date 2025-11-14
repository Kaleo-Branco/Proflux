using System;
using System.Collections.Generic;
using System.Linq;
namespace OrgaSys.Server.Core.Infra
{
    public static class KeyConfiguracao
    {
        public static class Chaves
        {
            public static class Email {
                public const string SMTP_SERVER = "EMAIL_SETTINGS_SMTPSERVER";
                public const string SMTP_PORT = "EMAIL_SETTINGS_SMTPPORT";
                public const string SMTP_USER = "EMAIL_SETTINGS_SMTPUSER";
                public const string SMTP_PASS = "EMAIL_SETTINGS_SMTPPASS";
                public const string FROM = "EMAIL_SETTINGS_FROM";
                public const string IsNotificarAtividadeConcluida = "IS_NOTIFICAR_ATIVIDADE_CONCLUIDA";
            }
        }
    }
}
