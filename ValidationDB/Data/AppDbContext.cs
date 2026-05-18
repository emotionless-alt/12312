using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ValidationDB.Models;

namespace ValidationDB.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBilder)
        {
            optionsBilder.UseSqlite("Data Source=app.db");
        }
    }
}
