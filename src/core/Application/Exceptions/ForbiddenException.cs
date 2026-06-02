using System.Net;

namespace Application.Exceptions
{
    public class ForbiddenException : Exception
    {
        public IReadOnlyList<string> ErrorMessages { get; set; } = [];
        public HttpStatusCode StatusCode { get; set; }

        public ForbiddenException(IReadOnlyList<string> errorMessages = default!, HttpStatusCode statusCode = HttpStatusCode.Forbidden)
        {
            ErrorMessages = errorMessages;
            StatusCode = statusCode;
        }
    }
}