using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementApi.Services;
using EmployeeManagementApi.Models;

namespace EmployeeManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(EmployeeService.GetAll());
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            EmployeeService.Add(employee);
            return Ok(employee);
        }
    }
}
