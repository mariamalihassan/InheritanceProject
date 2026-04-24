using InheritanceProject.Models;

namespace InheritanceProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using MyCompanyDbContext dbContext = new MyCompanyDbContext();

            #region MyRegion
            // Employee employee = new Employee { Name = "mariam", Age = 30 };
            FullTimeEmployee fullTimeEmployee = new FullTimeEmployee { Name = "ahmed", Age = 35, Salary = 5000, StartDate = DateTime.Now };
            PartTimeEmployee partTimeEmployee = new PartTimeEmployee { Name = "sara", Age = 25, HourlyRate = 50, CountOfHoure = 20 };

            // dbContext.Add(employee);
            dbContext.Add(fullTimeEmployee);
            dbContext.Add(partTimeEmployee);
            dbContext.SaveChanges();

            //         var employee = dbContext.Employees.ToList();
            //         foreach (var emp in employee)
            //{
            //	Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Age: {emp.Age},");
            //}

            #endregion

        }
     
    }
}
