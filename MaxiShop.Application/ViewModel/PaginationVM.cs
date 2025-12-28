using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.ViewModel
{
    public class PaginationVM<T>
    {

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int Pagesize { get; set; }
        public int totalNoOfRecords { get; set; }
        public List<T> Items { get; set; }

        public bool Hasprevious => CurrentPage > 1; //previous page is is available or not

        public bool HasNext => CurrentPage < TotalPages; //next page is available or not

     

        public PaginationVM(int currentpage, int totalpages, int pagesize, int TotalNoofRecords, List<T> items)
        {
            CurrentPage = currentpage;
            TotalPages = totalpages;
            Pagesize = pagesize;
            totalNoOfRecords = TotalNoofRecords;
            Items = items;
        }

      
    }
}
