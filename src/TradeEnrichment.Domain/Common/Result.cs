namespace TradeEnrichment.Domain.Common
{
    public struct Result<T>
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public T? Value { get; }
        public string Error { get; }

        private Result(bool isSuccess, T? value, string error)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error;
        }

        public static Result<T> Success(T value)
            => new(true, value, string.Empty);

        public static Result<T> Failure(string error)
            => new(false, default, error);

        public Result<T> OnSuccess(Action<T> action)
        {
            if (IsSuccess && Value != null)
                action(Value);
            return this;
        }
        
        public Result<T> OnFailure(Action<string> action)
        {
            if (IsFailure)
                action(Error);
            return this;
        }
    }
}
