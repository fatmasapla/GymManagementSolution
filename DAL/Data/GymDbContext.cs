using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    internal class GymDbContext:DbContext
    {

        public GymDbContext():base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var DeafultConnection =" Server= DESKTOP-4M2VPDA\\MSSQLSERVER02 ;Database = GymDB ;Trus"
            optionsBuilder.UseSqlServer(DeafultConnection);
        }

        protected override void OnModelCreating (ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);


        }

        public DbSet<Member> Members { get; set; }
        public DbSet<HealthRecord> HealthRecord { get; set; }
        public DbSet<Trainer> Trainer { get; set; }
        public DbSet<Plan> Plan { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Membership> Membership { get; set; }
        public DbSet<MemberSession> MemberSession { get; set; }
    }
}
