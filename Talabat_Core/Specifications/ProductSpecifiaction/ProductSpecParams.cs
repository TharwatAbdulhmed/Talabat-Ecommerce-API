using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat_Core.Specifications.ProductSpecifiaction
{
    public class ProductSpecParams
    {
        private const int MaxSize = 10;


        private int pageSize = 5 ;

        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = value > MaxSize ? MaxSize : value; }
        }

        public int PageIndex { get; set; } = 1;


        private string? search;

        public string? Search
        {
            get { return search; }
            set { search = value?.ToLower(); }
        }


        public string? sort {  get; set; }
        public int? brandId { get; set; }
        public int? CategoryId { get; set; }

       
    }
}
