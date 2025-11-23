using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;



namespace EF2.Data
{
    internal class AppDbContext: DbContext
    {
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<AirCraft> Aircrafts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Assigned> Assignens { get; set; } 

   

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=AirlineDB;Trusted_Connection=True;");
        }

        override
    }
}
