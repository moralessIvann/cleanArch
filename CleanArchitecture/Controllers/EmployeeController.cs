using Application.DTO;
using Application.EmployeeRepository;
using Domain.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var employees = await _repository.GetAllEmployeesAsync();

            var result = employees.Select(e => new EmployeeDTO
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                CategoryId = e.CategoryId,
                CategoryName = e.Category.Name
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _repository.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            var result = new EmployeeDTO
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                CategoryId = employee.CategoryId,
                CategoryName = employee.Category.Name
            };

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Post(CreateEmployeeDTO employeeDTO)
        {
                var employee = new Employee
                {
                    FullName = employeeDTO.FullName,
                    Email = employeeDTO.Email,
                    CategoryId = employeeDTO.CategoryId
                };

                await _repository.AddAsync(employee);

                return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Put(UpdateEmployeeDTO employeeDTO)
        {
                var employee = await _repository.GetEmployeeByIdAsync(employeeDTO.Id);

                if (employee == null)
                    return NotFound();

                employee.FullName = employeeDTO.FullName;
                employee.Email = employeeDTO.Email;
                employee.CategoryId = employeeDTO.CategoryId;

                await _repository.UpdateAsync(employee);

                return Ok();
            }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return Ok();
        }
    }
}
