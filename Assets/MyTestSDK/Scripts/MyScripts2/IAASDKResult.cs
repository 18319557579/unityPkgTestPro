namespace IAASDKPRO
{
    public class IAASDKResult<T>
    {
        public bool Success { get; private set; }
        public T Data { get; private set; }
        public string Error { get; private set; }
        private IAASDKResult(bool success, T data, string error)
        {
            Success = success;
            Data = data;
            Error = error;
        }
        public static IAASDKResult<T> Ok(T data) => new IAASDKResult<T>(true, data, null);
        public static IAASDKResult<T> Fail(string error) => new IAASDKResult<T>(false, default, error);
    }
}
