using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Employee;
using api.Models;

namespace api.Interface
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> CreateAsync(Employee local);
        Task<Employee?> UpdateAsync(int id,UpdateEmployeeDto updateEmployeeDto);
        Task<Employee?> DeleteAsync(int id); 
    }
}