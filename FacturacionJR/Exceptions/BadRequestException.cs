using System.Net;

namespace FacturacionJR.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
        }

        public int StatusCode => (int)HttpStatusCode.BadRequest;
    }
}