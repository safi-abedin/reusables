using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LCManagement.Shared.Pagination
{
    public class PaginationRequest
    {
        public ICollection<AdditionalFilter>? additionalFilters { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string? SortField { get; set; }
        public string? SortOrder { get; set; }
        public string? SearchTerm { get; set; }
    }
}
