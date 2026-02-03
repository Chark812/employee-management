using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Employee;
using api.Interface;
using api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDBContext _context;
        public EmployeeRepository(ApplicationDBContext context)
        {
            _context=context;
        }

        public async Task<Employee> CreateAsync(Employee local)
        {
            await _context.Employees.AddAsync(local);
            await _context.SaveChangesAsync();
            return local;
        }

        public async Task<Employee?> DeleteAsync(int id)
        {
            var local = await _context.Employees.FirstOrDefaultAsync(x => x.Id==id);
            if (local == null)
            {
                return null;
            }
            var temp = new DeletedEmployee
            {
                EmployeeId=local.Id,
                Name=local.Name,
                Designation=local.Designation,
                Gender=local.Gender,
                Salary=local.Salary,
                Location=local.Location
            };
            await _context.DeletedEmployees.AddAsync(temp);
            _context.Employees.Remove(local);
            await _context.SaveChangesAsync();
            return local;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee?> UpdateAsync(int id,UpdateEmployeeDto updateEmployeeDto)
        {
            var local = await _context.Employees.FirstOrDefaultAsync(x=>x.Id==id);
            if(local == null)
            {
                return null;
            }
            local.Name=updateEmployeeDto.Name;
            local.Designation=updateEmployeeDto.Designation;
            local.Gender=updateEmployeeDto.Gender;
            local.Salary=updateEmployeeDto.Salary;
            local.Location=updateEmployeeDto.Location;

            await _context.SaveChangesAsync();
            return local;
        }
    }
}