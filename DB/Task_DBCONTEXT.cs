using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task.Models;

namespace Task.DB
{
    public class Task_DBCONTEXT:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Stud_Course> Stud_Course { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Topic> Topic { get; set; }
        public DbSet<Instructor> Instructor { get; set; }
        public DbSet<Course_Inst> Course_Inst { get; set; }

        // Configure the database connection
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Data Source = .;initial Catalog = Task;integraded Security = true");

            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Task;Trusted_Connection=True;TrustServerCertificate=True;");

        }

    }



}
