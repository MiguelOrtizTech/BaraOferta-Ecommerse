using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Wrappers
{
    public class ResponseAPI<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; } = 200;
        public T? Data { get; set; }

        public ResponseAPI(T data, string message = "", int statusCode = 200)
        {
            Success = true;
            Message = message;
            StatusCode = statusCode;
            Data = data;
        }

        public ResponseAPI() { }

        public ResponseAPI(string message, int statusCode = 400, bool success = false)
        {
            Success = success;
            Message = message;
            StatusCode = statusCode;
        }
    }
}
