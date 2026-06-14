using System.Net;

namespace FacturacionJR.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }

        public int StatusCode => (int)HttpStatusCode.NotFound;
    }
}