using AutoMapper;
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

        private readonly IMapper _mapper;


        public EmployeesController(EmployeeService employeeService, IMapper mapper)
        {

            _employeeService = employeeService;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<ActionResult<List<EmployeeResponseDto>>> GetEmployees()
        {
            var employees = await _employeeService.GetAll();

            var employeeDtos = _mapper.Map<List<EmployeeResponseDto>>(employees);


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
            var employeeDto = _mapper.Map<EmployeeResponseDto>(employee);

            return employeeDto;

        }





        [HttpPost]

        public async Task<ActionResult> AddEmployee([FromBody] EmployeeCreateDto employeeDto)
        {


            var employee = _mapper.Map<Employee>(employeeDto);

            await _employeeService.Add(employee);

            var employeeResponseDto = _mapper.Map<EmployeeResponseDto>(employee);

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
            var employee = _mapper.Map<Employee>(updatedEmployeeDto);

            var success = await _employeeService.Update(id, employee);

            if (!success)
            {

                return NotFound();
            }

            return NoContent();
        }



    }
}
