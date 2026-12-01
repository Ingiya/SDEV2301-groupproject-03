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
        private readonly EmployeeDataServices _employeeDataServices;
        public EmployeeServices(EmployeeDataServices employeeDataServices)
        {
            _employeeDataServices = employeeDataServices;
        }

        public async Task<Employee> AddEmployeeAsync(Employee newEmployee)
        {
            if (newEmployee is null)
            {
                throw new ArgumentNullException(nameof(newEmployee), "Employee's data needed.");
            }
            try
            {
                return await _employeeDataServices.AddAsync(newEmployee);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Unable to add employee.", ex);
            }
        }
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _employeeDataServices.GetEmployeesAsync();
        }
        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            ArgumentNullException.ThrowIfNull(employee);

            return await _employeeDataServices.UpdateAsync(employee);
        }
        public async Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _employeeDataServices.DeleteAsync(id, cancellationToken);
        }

        public async Task<List<Employee>> SearchEmployeesAsync(
            string? name,
            int? positionId,
            int? programId,
            bool activeOnly,
            CancellationToken cancellationToken = default)
        {
            string? searchName = string.IsNullOrWhiteSpace(name)
                ? null
                : name.Trim();

            return await _employeeDataServices.SearchEmployeesAsync(
                searchName,
                positionId,
                programId,
                activeOnly,
                cancellationToken);
        }

    }
}

