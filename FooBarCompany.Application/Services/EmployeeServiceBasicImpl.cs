using FooBarCompany.Application.Dtos;
using FooBarCompany.Application.Exceptions;
using FooBarCompany.Application.Repositories;
using FooBarCompany.Domain;
using Microsoft.AspNetCore.JsonPatch;

namespace FooBarCompany.Application.Services
{
    public class EmployeeServiceBasicImpl(
        IEmployeeRepository employeeRepository
        ): IEmployeeService
    {
        public async Task<int> AddEmployee(EmployeeAddDto employeeDto)
        {
            // Можно подключить fluent validation но ограничусь простым:
            if (employeeDto.Name == "John")
            {
                throw new ValidationException("Имя John запрещено политикой компании");
            }
            
            // Маппинг Automapper, Mapperly, вручную - зависит от кодстайла команды.
            // Я бы использовал Mapperly, но тут ограничусь ручным
            var employee = new Employee
            {
                Name = employeeDto.Name,
                Surname = employeeDto.Surname,
                Phone = employeeDto.Phone,
                CompanyId = employeeDto.CompanyId,
                Passport = employeeDto.Passport,
                Department = employeeDto.Department
            };
            
            return await employeeRepository.AddEmployee(employee);
        }

        public async Task<bool> DeleteEmployee(int employeeId)
        {
            return await employeeRepository.DeleteEmployee(employeeId) == 1;
        }

        public async Task<List<Employee>> GetEmployeesByCompanyId(int companyId)
        {
            return await employeeRepository.GetEmployeesByCompanyId(companyId);
        }

        public async Task<List<Employee>> GetEmployeesByDepartmentName(string departmentName)
        {
            return await employeeRepository.GetEmployeesByDepartmentName(departmentName);
        }

        public async Task<bool> UpdateEmployee(int employeeId, JsonPatchDocument<Employee> employeePatch)
        {
            var employee = await employeeRepository.GetEmployeeById(employeeId);

            if (employee is null)
            {
                return false;
            }
            
            employeePatch.ApplyTo(employee);
            
            return await employeeRepository.UpdateEmployee(employee);
        }
    }
}