using System;
using Microsoft.Extensions.Configuration;

namespace OrgaSys.Server.Core.Infra
{
    public class Utils : IUtils
    {
        private readonly IConfiguration _configuration;

        public Utils(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool IsAspNetApplication => true;

        public string PathRaizApp => AppDomain.CurrentDomain.BaseDirectory;

        public string ObterAppSettings(string key)
        {
            return _configuration[key];
        }

        public string CreateRandomPassword(int passwordLength)
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            var password = new char[passwordLength];
            for (int i = 0; i < passwordLength; i++)
            {
                password[i] = chars[random.Next(chars.Length)];
            }
            return new string(password);
        }
    }
}
