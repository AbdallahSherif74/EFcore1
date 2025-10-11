using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFcore1.Models;
using Microsoft.EntityFrameworkCore;

namespace EFcore1.Contexts
{
    internal class iti:DbContext
    {
        public iti() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-BSKCT3\\MSSQLSERVER01; Database=iti; Trusted_Connection=True; TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }

        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; } 
        public DbSet<Department> departments {  get; set; }
        public DbSet<Instructor> instructors { get; set; }
        
        public DbSet<Topic> topics {  get; set; }
        


    }
}
