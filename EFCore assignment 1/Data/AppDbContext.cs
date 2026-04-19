using EFCore_assignment_1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_assignment_1.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseSqlServer("Server=.;Database=EFCoreAssignment1Db;Trusted_Connection=True;");
            optionsBuilder.UseSqlServer(@"Server=localhost;Database=EFCoreAssignment1Db;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
