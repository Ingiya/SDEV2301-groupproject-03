using Group3ProjectSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Group3ProjectSystem.DAL
{
    public class EmployeeDataServices
    {
        private readonly IDbContextFactory<StarTEDContext> _dbContextFactory;
        public EmployeeDataServices(IDbContextFactory<StarTEDContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<Employee?> GetByIdAsync(int employeeId)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();

            return await context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();

            return await context.Employees
                .ToListAsync();
        }

        public async Task<Employee> AddAsync(Employee newEmployee)
        {
            if (newEmployee is null)
            {
                throw new ArgumentNullException(nameof(newEmployee), "Employee's data needed.");
            }
            try
            {
                await using var context = await _dbContextFactory.CreateDbContextAsync();

                await context.Employees.AddAsync(newEmployee);
                await context.SaveChangesAsync();

                return newEmployee;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Unable to add employee.", ex);
            }
        }

        public async Task<Employee> UpdateAsync(Employee employee)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();

            var exisitingEmployee = await context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeID == employee.EmployeeID);
            if (exisitingEmployee is null)
            {
                return null;
            }

            context.Entry(exisitingEmployee).CurrentValues.SetValues(employee);
            await context.SaveChangesAsync();

            return exisitingEmployee;
        }

        public async Task<bool> DeleteAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

            var employee = await context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeID == employeeId, cancellationToken);

            if (employee is null)
            {
                return false;

            }

            context.Employees.Remove(employee);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Employee>> SearchEmployeesAsync(
    string? name,
    int? positionId,
    int? programId,
    bool activeOnly,
    CancellationToken cancellationToken = default)
        {
            await using var context = await _dbContextFactory
                .CreateDbContextAsync(cancellationToken);

            var query = context.Employees
                .Include(e => e.Position)
                .Include(e => e.Program)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                var search = name.Trim();

                query = query.Where(e =>
                    e.FirstName.Contains(search) ||
                    e.LastName.Contains(search));
            }

            if (positionId.HasValue)
            {
                query = query.Where(e => e.PositionID == positionId.Value);
            }

            if (programId.HasValue)
            {
                query = query.Where(e => e.ProgramID == programId.Value);
            }

            if (activeOnly)
            {
                query = query.Where(e => e.ReleaseDate == null);
            }

            return await query
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .ToListAsync(cancellationToken);
        }
    }
}
