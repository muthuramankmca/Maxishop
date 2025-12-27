using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.DTO.Category
{
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public int CategoryID { get; set; }


        public int BrandID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Specification { get; set; } = string.Empty;
        public double ProductPrice { get; set; }

    }
}
