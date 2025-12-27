using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxiShop.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace MaxiShop.Infrastructure.DbContexts;

public class MaxiShopDBContext : DbContext
{
    public MaxiShopDBContext(DbContextOptions<MaxiShopDBContext> options) : base(options)
    {
    }
    public DbSet<Category> tblcategories { get; set; }
    public DbSet<Brand> tblBrand { get; set; }
    public DbSet<Product> tblProduct { get; set; }
   
}
