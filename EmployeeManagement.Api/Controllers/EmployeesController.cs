using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _employeeService;


        public EmployeesController(EmployeeService employeeService)
        {

            _employeeService = employeeService;
        }

        //   [HttpGet]
        // public async Task<ActionResult<List<Employee>>> GetEmployees()
        //{

        //            return await _employeeService.GetAll();
        //      }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeResponseDto>>> GetEmployees()
        {
            var employees = await _employeeService.GetAll();

            var employeeDtos = employees.Select(employee => MapToResponseDto(employee)

            ).ToList();


            return employeeDtos;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeById(int id)
        {

            var employee = await _employeeService.GetById(id);

            if (employee == null)
            {
                return NotFound();
            }
            var employeeDto = MapToResponseDto(employee);

            return employeeDto;

        }





        [HttpPost]

        public async Task<ActionResult> AddEmployee([FromBody] EmployeeCreateDto employeeDto)
        {


            var employee = new Employee
            {
                Name = employeeDto.Name,
                Department = employeeDto.Department,
                Salary = employeeDto.Salary

            };
            await _employeeService.Add(employee);

            var employeeResponseDto = MapToResponseDto(employee);

            return CreatedAtAction(nameof(GetEmployeeById),
                new { id = employee.Id }, employeeResponseDto);


        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var success = await _employeeService.Delete(id);

            if (!success)
            {

                return NotFound();
            }

            return NoContent();



        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeUpdateDto updatedEmployeeDto)
        {
            var employee = new Employee
            {
                Name = updatedEmployeeDto.Name,
                Department = updatedEmployeeDto.Department,
                Salary = updatedEmployeeDto.Salary
            };
            var success = await _employeeService.Update(id, employee);

            if (!success)
            {

                return NotFound();
            }

            return NoContent();
        }


        private EmployeeResponseDto MapToResponseDto(Employee employee)
        {
            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Department = employee.Department,
                Salary = employee.Salary
            };


        }
    }
}
