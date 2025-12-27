using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using MaxiShop.Domain.Common;

namespace MaxiShop.Domain.Models
{
    public class Category : BaseModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;

    }

}
