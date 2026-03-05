namespace BookStore.Models.Common
{
    public class ServiceResult : ServiceResult<object>
    {
        public static ServiceResult Success() { return new ServiceResult { Successed = true }; }
        public static new ServiceResult Failure(string message) { return new ServiceResult { Successed = false, Message = message }; }
    }
    public class ServiceResult<T>
    {
        public bool Successed { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public static ServiceResult<T> Success(T data) { return new ServiceResult<T> { Successed = true, Data = data }; }
        public static ServiceResult<T> Failure(string message) { return new ServiceResult<T> { Successed = false, Message = message }; }
    }
}
