using FooBarCompany.Domain;

namespace FooBarCompany.Application.Repositories
{
    public interface IEmployeeRepository
    {
        public Task<Employee?> GetEmployeeById(int employeeId);
        public Task<int> AddEmployee(Employee employee);
        public Task<int> DeleteEmployee(int employeeId);
        public Task<List<Employee>> GetEmployeesByCompanyId(int companyId);
        public Task<List<Employee>> GetEmployeesByDepartmentName(string departmentName);
        public Task<bool> UpdateEmployee(Employee employee);
    }
}