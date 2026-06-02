namespace Application.Wrappers
{
    public interface IResponseWrapper
    {
        List<string> Messages { get; set; }
        bool IsSuccess { get; set; }
    }

    public interface IResponseWrapper<out T> : IResponseWrapper
    {
        T Data { get; }
    }
}