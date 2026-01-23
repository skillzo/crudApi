using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CrudApi.Data;
using CrudApi.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CrudApi.Controller
{
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {

        public readonly ApplicationDbContext dbContext;

        public EmployeeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = dbContext.Employees.ToList();
            Console.WriteLine("get all employees", employees);
            return Ok(employees);
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody] CreateEmployeeDto dto)
        {

            if (dbContext.Employees.Any(e => e.Email == dto.Email))
            {
                return Conflict(new { error = "Email Already Exist" });
            }

            var payload = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Salary = dto.Salary
            };
            dbContext.Employees.Add(payload);
            dbContext.SaveChanges();

            return CreatedAtAction(
                nameof(GetAllEmployees),
                new { id = payload.Id },
                payload
            );
        } 



        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = dbContext.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(Guid id, [FromBody] CreateEmployeeDto dto)
        {
            var employee = dbContext.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;
            employee.Salary = dto.Salary;
            dbContext.SaveChanges();
            return Ok(employee);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var employee = dbContext.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();
            return NoContent();
        }
    }
}