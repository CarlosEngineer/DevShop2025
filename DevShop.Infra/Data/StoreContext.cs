using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DevShop.Core.Models;
using DevShop.Infra.Config;
using Microsoft.EntityFrameworkCore;

namespace DevShop.Infra.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options)
        {


        }

        public DbSet<Product> Products { get; set; }

        override protected void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.ApplyConfigurationsFromAssembly(typeof(ProductConfig).Assembly);
        } 
    }
}