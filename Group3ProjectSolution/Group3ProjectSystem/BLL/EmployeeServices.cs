using Group3ProjectSystem.DAL;
using Group3ProjectSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Group3ProjectSystem.BLL
{
    public class EmployeeServices
    {
        private readonly IDbContextFactory<StarTEDContext> _dbContextFactory;
        public EmployeeServices(IDbContextFactory<StarTEDContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<Employee> AddEmployeeAsync(Employee newEmployee)
        {
            if (newEmployee is null)
            {
                throw new ArgumentNullException(nameof(newEmployee), "Employee's data needed.");
            }
            try
            {
                await using var context = await _dbContextFactory.CreateDbContextAsync();

                // ValidateEmployee(newEmployee); // create method to validate

                await context.Employees.AddAsync(newEmployee);
                await context.SaveChangesAsync();

                return newEmployee;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Unable to add employee.", ex);
            }
        }
        public async Task<List<Employee>> GetAllEmployeesAsync(CancellationToken cancellationToken = default)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Employees.ToListAsync(cancellationToken);
        }
        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            ArgumentNullException.ThrowIfNull(employee);

            await using var context = await _dbContextFactory.CreateDbContextAsync();

            var existingEmployee = await context.Employees.FirstOrDefaultAsync(e => e.EmployeeID == employee.EmployeeID);

            if(existingEmployee is null)
            {
                return null;
            }

            context.Entry(existingEmployee).CurrentValues.SetValues(employee);

            await context.SaveChangesAsync();

            return existingEmployee;
        }
        public async Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

            var employee = await context.Employees.FindAsync(new object[] { id }, cancellationToken);

            if (employee is null)
            {
                return false;

            }

            context.Employees.Remove(employee);
            await context.SaveChangesAsync();

            return true;
        }
    }
}

