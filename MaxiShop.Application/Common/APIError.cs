using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.Common
{
    public  class APIError
    {
        public string description { get; set; } = string.Empty;

        public APIError(string description)
        {
            this.description = description;
        }
    }
}
