using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LCManagement.Shared.Pagination
{
    public class AdditionalFilter
    {
        public object? FilterValue { get; set; }
        public string? FilterPropertyName { get; set; }
        public string Operator { get; set; } = "==";
    }
}
