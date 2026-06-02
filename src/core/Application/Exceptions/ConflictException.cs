using System.Net;

namespace Application.Exceptions
{
    public class ConflictException : Exception
    {
        public IReadOnlyList<string> ErrorMessages { get; set; } = [];
        public HttpStatusCode StatusCode { get; set; }

        public ConflictException(IReadOnlyList<string> errorMessages = default!, HttpStatusCode statusCode = HttpStatusCode.Conflict)
        {
            ErrorMessages = errorMessages;
            StatusCode = statusCode;
        }
    }
}