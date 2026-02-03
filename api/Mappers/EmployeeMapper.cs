using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Employee;
using api.Models;

namespace api.Mappers
{
    public static class EmployeeMapper
    {
        public static EmployeeDto ToEmployeeDto(this Employee employeeModel)
        {
            return new EmployeeDto
            {
              Id = employeeModel.Id,
              Name = employeeModel.Name,
              Designation = employeeModel.Designation,
              Gender = employeeModel.Gender,
              Salary = employeeModel.Salary,
              Location = employeeModel.Location   
            };
        }
        public static Employee ToEmployeeCreateDto (this CreateEmployeeDto createEmployeeDto)
        {
            return new Employee
            {
             Name = createEmployeeDto.Name,
             Designation = createEmployeeDto.Designation,
             Gender = createEmployeeDto.Gender,
             Salary = createEmployeeDto.Salary,
             Location = createEmployeeDto.Location   
            };
        }
    }
}