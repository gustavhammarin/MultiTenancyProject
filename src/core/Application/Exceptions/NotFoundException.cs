using System.Net;

namespace Application.Exceptions
{
    public class NotFoundException : Exception
    {
        public IReadOnlyList<string> ErrorMessages { get; set; } = [];
        public HttpStatusCode StatusCode { get; set; }

        public NotFoundException(IReadOnlyList<string> errorMessages = default!, HttpStatusCode statusCode = HttpStatusCode.NotFound)
        {
            ErrorMessages = errorMessages;
            StatusCode = statusCode;
        }
    }
}