using InheritanceProject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceProject
{
	internal class MyCompanyDbContext : DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=.;Database=MyCompanyInhertiance;Trusted_Connection=True;TrustServerCertificate = true");

		}
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			//modelBuilder.Entity<Employee>().HasDiscriminator<int>("EmployeeType")
			//	.HasValue<Employee>(0)
			//	.HasValue<FullTimeEmployee>(1)
			//	.HasValue<PartTimeEmployee>(2);


			//modelBuilder.Entity<FullTimeEmployee>().ToTable("FullTimeEmployees");
			//modelBuilder.Entity<PartTimeEmployee>().ToTable("PartTimeEmployees");
		}

		//public DbSet<Models.Employee> Employees { get; set; }
	public DbSet<Models.FullTimeEmployee> FullTimeEmployees { get; set; }
		public DbSet<Models.PartTimeEmployee> PartTimeEmployees { get; set; }


	}
}
