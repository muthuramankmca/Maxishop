using AutoMapper;
using MaxiShop.Application.InputModel;
using MaxiShop.Application.Services.Interface;
using MaxiShop.Application.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.Services
{
    public class PaginationService <T,S>:IPaginationService<T,S> where T : class 
    {
       
        private readonly IMapper _mapperService;

        public PaginationService(IMapper mapperService)
        {
            _mapperService = mapperService;
        }
        public PaginationVM<T> GetPaginationData(List<S> source, PaginationInputModel pagination)
        {
            var currentpage =pagination.PageNumber;
            var pagesize = pagination.PageSize;
            var totalNoofRecords = source.Count;
            var totalpages = (int)Math.Ceiling(totalNoofRecords / (double)pagesize);
            var result = source.Skip((pagination.PageNumber - 1) * (pagination.PageSize)).Take(pagination.PageSize).ToList();

            var items=_mapperService.Map<List<T>>(result);

            PaginationVM<T>paginationVM=new PaginationVM<T>(currentpage,totalpages,pagesize,totalNoofRecords,items);

            return paginationVM;
        }
    }
}
