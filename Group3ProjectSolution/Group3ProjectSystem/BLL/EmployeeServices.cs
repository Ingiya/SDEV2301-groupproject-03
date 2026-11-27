using Group3ProjectSystem.DAL;
using Group3ProjectSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Group3ProjectSystem.BLL
{
    public class EmployeeServices
    {
        //create instance of DBContext to connect with Database
        private readonly IDbContextFactory<StarTEDContext> _dbContextFactory;
        //write methods to implement business logic (functionality) by using instance of DBContext
        public EmployeeServices(IDbContextFactory<StarTEDContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<Employee> AddEmployeeAsync(Employee newEmployee)
        {
            if (newEmployee is null)
            {
                throw new ArgumentNullException(nameof(newEmployee)), "Employee's data needed.");
            }
            try
            {
                await using var context = await _dbContextFactory.CreateDbContextAsync();

                ValidateEmployee(newEmployee); // create method to validate

                await context.Employees.AddAsync(newEmployee);
                await context.SaveChangesAsync();

                return newEmployee;
            }
            catch (Exception er) when (er in)
            {

            }
        }
    }
}
