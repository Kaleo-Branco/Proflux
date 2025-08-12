using System.Text.RegularExpressions;

namespace OrgaSys.Server.Core.Infra
{
    public static class StringExtensions
    {
        public static bool ValidaEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Regex simples para e-mail
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
        }

        public static bool ValidaTelefone(this string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return false;

            // Aceita formatos nacionais com ou sem DDD, com ou sem máscara
            var regex = new Regex(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$");
            return regex.IsMatch(telefone);
        }

        public static bool ValidaCelular(this string celular)
        {
            if (string.IsNullOrWhiteSpace(celular))
                return false;

            // Aceita celulares nacionais (9 dígitos) com ou sem máscara
            var regex = new Regex(@"^\(?\d{2}\)?\s?9\d{4}-?\d{4}$");
            return regex.IsMatch(celular);
        }

        public static string FormataCpf(this string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return string.Empty;

            var digits = Regex.Replace(cpf, @"\D", "");
            if (digits.Length != 11)
                return cpf;

            return Convert.ToUInt64(digits).ToString(@"000\.000\.000\-00");
        }

        public static string FormataCnpj(this string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return string.Empty;

            var digits = Regex.Replace(cnpj, @"\D", "");
            if (digits.Length != 14)
                return cnpj;

            return Convert.ToUInt64(digits).ToString(@"00\.000\.000\/0000\-00");
        }

        public static string FormataCpfCnpj(this string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return string.Empty;

            var digits = Regex.Replace(valor, @"\D", "");
            if (digits.Length == 11)
                return digits.FormataCpf();
            if (digits.Length == 14)
                return digits.FormataCnpj();

            return valor;
        }

        public static string FormataTelefone(this string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return string.Empty;

            var digits = Regex.Replace(telefone, @"\D", "");
            // Telefone fixo: (XX) XXXX-XXXX
            if (digits.Length == 10)
                return Regex.Replace(digits, @"(\d{2})(\d{4})(\d{4})", "($1) $2-$3");

            return telefone;
        }

        public static string FormataCelular(this string celular)
        {
            if (string.IsNullOrWhiteSpace(celular))
                return string.Empty;

            var digits = Regex.Replace(celular, @"\D", "");
            // Celular: (XX) 9XXXX-XXXX
            if (digits.Length == 11)
                return Regex.Replace(digits, @"(\d{2})(\d{5})(\d{4})", "($1) $2-$3");

            return celular;
        }
    }
}
