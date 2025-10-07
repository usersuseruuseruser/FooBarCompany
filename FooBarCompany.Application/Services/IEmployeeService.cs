using FooBarCompany.Application.Dtos;
using FooBarCompany.Domain;
using Microsoft.AspNetCore.JsonPatch;

namespace FooBarCompany.Application.Services
{
    /// <summary>
    /// Сервис для работы с сотрудниками
    /// </summary>
    public interface IEmployeeService
    {
        /// <summary>
        /// Добавление нового сотрудника
        /// В реальном мире здесь бы передавалась ДТО с фронта, но в рамках этого тз позволю себе доменную сущность использовать
        /// </summary>
        /// <returns>Получилось или нет</returns>
        public Task<int> AddEmployee(EmployeeAddDto employee);
        
        /// <summary>
        /// Удаление сотрудника по Id
        /// </summary>
        /// <returns>Получилось или нет</returns>
        public Task<bool> DeleteEmployee(int employeeId);
        
        /// <summary>
        /// Получение сотрудников по id компании
        /// </summary>
        public Task<List<Employee>> GetEmployeesByCompanyId(int companyId);
        
        /// <summary>
        /// Получение сотрудников по названию департамента
        /// </summary>
        public Task<List<Employee>> GetEmployeesByDepartmentName(string departmentName);
        
        /// <summary>
        /// Обновление информации по сотруднику
        /// </summary>
        /// <returns>Получилось или нет</returns>

        public Task<bool> UpdateEmployee(int employeeId, JsonPatchDocument<Employee> employee);
    }
}