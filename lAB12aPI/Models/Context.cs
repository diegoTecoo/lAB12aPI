using lAB12aPI.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace MVCEFCC.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Invoice> Invoice { get; set; }
        public DbSet<Saleswoman> Saleswoman { get; set; }



    }
}