using System;

namespace OrgaySys.Server.Core.Infra
{
    public class FactoringException : Exception
    {
        public object AdditionalData { get; set; }
        public string TagName { get; set; }

        public FactoringException()
        {
        }

        public FactoringException(object additionalData) : base()
        {
            this.AdditionalData = additionalData;
        }

        public FactoringException(string mensagem) : base(mensagem)
        {
        }

        public FactoringException(string mensagem, object additionalData) : base(mensagem)
        {
            this.AdditionalData = additionalData;
        }

        public FactoringException(string messageFormat, params object[] args)
            : base(string.Format(messageFormat, args))
        {
        }

        public FactoringException(string messageFormat, object additionalData, params object[] args)
            : base(string.Format(messageFormat, args))
        {
            this.AdditionalData = additionalData;
        }

        public FactoringException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public FactoringException(string message, Exception innerException, object additionalData)
            : base(message, innerException)
        {
            this.AdditionalData = additionalData;
        }
    }
}
