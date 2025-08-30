using EmployeeAdminPortal.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeAdminPortal.Models.Entities;
using EmployeeAdminPortal.Models;

namespace EmployeeAdminPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public EmployeeController(ApplicationDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        [HttpGet]

        public IActionResult GetAllEmployees()
        {
            var allemployees = _dbContext.Employees_api.ToList();
            return Ok(allemployees);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            var employeeentity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary
            };

            _dbContext.Add(employeeentity);
            _dbContext.SaveChanges();
            return Ok(employeeentity);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetemployeebyID(Guid id)
        {
            var employeeID = _dbContext.Employees_api.Find(id);
            if (employeeID == null) 
            { 
                return NotFound();
            }
            else 
            {

                return Ok(employeeID);
            }

        }
    }
}
