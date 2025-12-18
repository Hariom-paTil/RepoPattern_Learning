using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RepoPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repository; // here we create obj of interface because in program.cs we mapping the interface with class

        public EmployeeController(IEmployeeRepository repository)
        {
            _repository = repository; 
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(Employee employee)
        {
            await _repository.AddEmployeeAsync(employee); // here we call the method of interface that is implemented in repository class
            return Ok("Employee added successfully");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _repository.GetAllAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetId(int id)
        {

            var emp = await _repository.GetEmpByIdAsync(id);  

            if (emp == null)
            {
                BadRequest("Not Found");
            }

            return Ok(emp);
        }

      

    }
}
