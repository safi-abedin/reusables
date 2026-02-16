using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LCManagement.Shared.Pagination
{
    public class PaginatedResponse<T>
    {
        public ICollection<T> Data { get; set; } = new List<T>();
        public int TotalRecords { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}
