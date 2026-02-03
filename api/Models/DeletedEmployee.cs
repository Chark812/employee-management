using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class DeletedEmployee
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Designation { get; set; }
        public string? Gender { get; set; }
        public int Salary { get; set; }
        public string? Location { get; set; }
    }
}