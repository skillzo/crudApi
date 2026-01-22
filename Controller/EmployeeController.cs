using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CrudApi.Data;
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
        public IActionResult GetAllEmployees ()
        {
            var employees = dbContext.Employees.ToList();
            return Ok(employees);
        }
    }
}