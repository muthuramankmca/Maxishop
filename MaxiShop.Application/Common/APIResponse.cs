using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.Common
{
    public class APIResponse
    {
        public HttpStatusCode StatusCode { get; set; }

        public Boolean IsSuccess { get; set; } = false;

        public object Result { get; set; }

        public string displayMessage { get; set; } = string.Empty;

        public List<APIError> Errors { get; set; } = new();
        public List<APIWarning> Warnings {get;set ;}=new();

        public void AddError(string Errormsg)
        {
            APIError error = new APIError(description: Errormsg);
            Errors.Add(error);
        }
        public void AddWarning(string Warningmsg)
        {
            APIWarning error = new APIWarning(description: Warningmsg);
            Warnings.Add(error);
        }



    }
}
