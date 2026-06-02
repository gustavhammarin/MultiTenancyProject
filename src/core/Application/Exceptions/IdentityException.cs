using System.Net;

namespace Application.Exceptions
{
    public class IdentityException : Exception
    {
        public IReadOnlyList<string> ErrorMessages { get; set; } = [];
        public HttpStatusCode StatusCode { get; set; }

        public IdentityException(IReadOnlyList<string> errorMessages = default!, HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        {
            ErrorMessages = errorMessages;
            StatusCode = statusCode;
        }
    }
}