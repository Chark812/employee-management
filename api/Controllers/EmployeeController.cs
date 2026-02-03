using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using api.Data;
using api.Mappers;
using api.Dtos.Employee;
using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore;
using api.Interface;


namespace api.Controllers
{
    [Route("api/employee")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IEmployeeRepository _empRepo;
        public EmployeeController(ApplicationDBContext context, IEmployeeRepository empoRepo)
        {
            _context= context;
            _empRepo= empoRepo;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var local = await _empRepo.GetAllAsync();
            var Anotherlocal = local.Select(s=>s.ToEmployeeDto());
            return Ok(local);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var local = await _empRepo.GetByIdAsync(id);
            
            if (local == null)
            {
                return NotFound();
            }
            return Ok(local.ToEmployeeDto());
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto createEmployeeDto)
        {
            var local = createEmployeeDto.ToEmployeeCreateDto();
            await _empRepo.CreateAsync(local);
            return CreatedAtAction(nameof(GetById), new {id=local.Id}, local.ToEmployeeDto());
        }
        
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id,[FromBody] UpdateEmployeeDto updateEmployeeDto)
        {
            var local = await _empRepo.UpdateAsync(id,updateEmployeeDto);

            if (local == null)
            {
                return NotFound("id does not matches");
            }
            return Ok(local.ToEmployeeDto());
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Remove([FromRoute] int id)
        {    
          var local = await _empRepo.DeleteAsync(id);
          if(local == null)
          {
          return NotFound("id != existing Id ");
          }

          return NoContent();
        }   
        
        [HttpGet("DeletedEmployee")]
        public async Task<IActionResult> GetDeletedEmployee()
        {
            var local = await _context.DeletedEmployees.ToListAsync();

            if (local==null)
            {
                return NotFound("DeletedEmployee is emty now ");
            }
            await _context.SaveChangesAsync();
            return Ok(local.ToList());
        }
    }
    
}