using System;
using Microsoft.EntityFrameworkCore;
using CRUDTemp.Models.Domein;

namespace CRUDTemp.Data
{
    public class MVCDemoDbContext : DbContext
    {
        public MVCDemoDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}

