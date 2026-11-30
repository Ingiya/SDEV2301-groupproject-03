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
        /* public Task<Employee> UpdateEmployee(Employee employee)
        {
            var context = _dbContextFactory.CreateDbContext();

            var outdated = context.Employees.Find()
        }
        */
    };

