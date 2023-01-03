using System;
using Microsoft.EntityFrameworkCore;
using CRUDTemp.Models.Domein;

namespace CRUDTemp.Data
{
    public class CrudDemoDbContext : DbContext
    {
        public CrudDemoDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}

