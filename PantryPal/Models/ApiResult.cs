// Models/ApiResult.cs
namespace PantryPal.Models
{
    public class ApiResult<T>
    {
        public bool IsSuccessful { get; set; }
        public T? Value { get; set; }
        public string Message { get; set; } = "";
        public static ApiResult<T> Ok(T? value, string msg = "") => new() { IsSuccessful = true, Value = value, Message = msg };
        public static ApiResult<T> Fail(string msg) => new() { IsSuccessful = false, Message = msg };
    }
}
