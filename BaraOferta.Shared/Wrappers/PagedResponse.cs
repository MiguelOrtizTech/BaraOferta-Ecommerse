using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Wrappers
{
    public class PagedResponse<T> : ResponseAPI<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecors { get; set; }


        public PagedResponse(T data, int pageNumber, int pageSize, int totalRecords)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecors = totalRecords;
            Data = data;
            TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
        }
        public PagedResponse(string messagge,  int statusCode, bool success)
        {
            Message = messagge;
            StatusCode = statusCode;
            Success = success;
        }

    }
}
