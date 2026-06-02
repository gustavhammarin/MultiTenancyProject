namespace Application.Wrappers
{
    public class ResponseWrapper 
    : IResponseWrapper
    {
        public List<string> Messages { get; set; } = [];
        public bool IsSuccess { get; set; }
        public ResponseWrapper() { }

        public static IResponseWrapper Fail()
        {
            return new ResponseWrapper()
            {
                IsSuccess = false
            };
        }
        public static IResponseWrapper Fail(string message)
        {
            return new ResponseWrapper()
            {
                IsSuccess = false,
                Messages = [message]
            };
        }
        public static IResponseWrapper Fail(List<string> messages)
        {
            return new ResponseWrapper()
            {
                IsSuccess = false,
                Messages = messages
            };
        }

        public static Task<IResponseWrapper> FailAsync()
        {
            return Task.FromResult(Fail());
        }
        public static Task<IResponseWrapper> FailAsync(string message)
        {
            return Task.FromResult(Fail(message));
        }
        public static Task<IResponseWrapper> FailAsync(List<string> messages)
        {
            return Task.FromResult(Fail(messages));
        }

        public static IResponseWrapper Success()
        {
            return new ResponseWrapper { IsSuccess = true };
        }
        public static IResponseWrapper Success(string message)
        {
            return new ResponseWrapper { IsSuccess = true, Messages = [message] };
        }

        public static IResponseWrapper Success(List<string> messages)
        {
            return new ResponseWrapper { IsSuccess = true, Messages = messages };
        }
        public static Task<IResponseWrapper> SuccessAsync()
        {
            return Task.FromResult(Success());
        }
        public static Task<IResponseWrapper> SuccessAsync(string message)
        {
            return Task.FromResult(Success(message));
        }
        public static Task<IResponseWrapper> SuccessAsync(List<string> messages)
        {
            return Task.FromResult(Success(messages));
        }
    }

    public class ResponseWrapper<T> 
    : ResponseWrapper, IResponseWrapper<T>
    {
        public ResponseWrapper() { }
        public T Data { get; set; } = default!;

        public new static IResponseWrapper<T> Fail()
        {
            return new ResponseWrapper<T>()
            {
                IsSuccess = false
            };
        }
        public new static IResponseWrapper<T> Fail(string message)
        {
            return new ResponseWrapper<T>()
            {
                IsSuccess = false,
                Messages = [message]
            };
        }
        public new static IResponseWrapper<T> Fail(List<string> messages)
        {
            return new ResponseWrapper<T>()
            {
                IsSuccess = false,
                Messages = messages
            };
        }

        public new static Task<IResponseWrapper<T>> FailAsync()
        {
            return Task.FromResult(Fail());
        }
        public new static Task<IResponseWrapper<T>> FailAsync(string message)
        {
            return Task.FromResult(Fail(message));
        }
        public new static Task<IResponseWrapper<T>> FailAsync(List<string> messages)
        {
            return Task.FromResult(Fail(messages));
        }

        public new static IResponseWrapper<T> Success()
        {
            return new ResponseWrapper<T> { IsSuccess = true };
        }
        public new static IResponseWrapper<T> Success(string message)
        {
            return new ResponseWrapper<T> { IsSuccess = true, Messages = [message] };
        }

        public new static IResponseWrapper<T> Success(List<string> messages)
        {
            return new ResponseWrapper<T> { IsSuccess = true, Messages = messages };
        }
        public new static Task<IResponseWrapper<T>> SuccessAsync()
        {
            return Task.FromResult(Success());
        }
        public new static Task<IResponseWrapper<T>> SuccessAsync(string message)
        {
            return Task.FromResult(Success(message));
        }
        public new static Task<IResponseWrapper<T>> SuccessAsync(List<string> messages)
        {
            return Task.FromResult(Success(messages));
        }

    }
}