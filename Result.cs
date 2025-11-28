using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.ResultPattern
{
    public class Result<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }
        public static Result<T> SuccessResult(T data, string message = "Operation successful")
        {
            return new Result<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }
        public static Result<T> FailureResult(string message, List<string>? errors = null)
        {
            return new Result<T>
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }
    }
}