using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Services
{
    public class EmployeeService
    {


        private readonly ApplicationDbContext _context;



        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;

        }

        public async Task<List<Employee>> GetAll()
        {
            return await _context.Employees.ToListAsync();
        }
        public async Task<Employee?> GetById(int id)
        {

            return await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
        }


        public async Task Add(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }


        public async Task<bool> Update(int id, Employee updatedEmployee)
        {

            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (employee != null)
            {

                employee.Name = updatedEmployee.Name;
                employee.Department = updatedEmployee.Department;
                employee.Salary = updatedEmployee.Salary;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;


        }

        public async Task<bool> Delete(int id)
        {


            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (employee != null)
            {

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return true;

            }

            return false;

        }
    }
}
