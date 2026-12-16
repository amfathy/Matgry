using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Service.DTOs
{
    
        public class PaginationDto<T>
        {
            public int PageIndex { get; set; }
            public int PageSize { get; set; }
            public int TotalCount { get; set; }

            public IReadOnlyList<T> Data { get; set; } = [];
        }
    
}
