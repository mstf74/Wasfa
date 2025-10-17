namespace Application.Helpers
{
    public class OperationResult<T> where T : class
    {
        public bool Success { get; set; }
        public string[] Errors { get; set; }
        public T Data { get; set; }

        public static OperationResult<T> SuccessResult(T Data = null) =>
            new OperationResult<T>() { Success = true, Data = Data };

        public static OperationResult<T> FailureResult(string[] errors) =>
            new OperationResult<T> { Success = false, Errors = errors };
    }
}
