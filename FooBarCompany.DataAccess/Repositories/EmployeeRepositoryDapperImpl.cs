using System.Data;
using Dapper;
using FooBarCompany.Application.Repositories;
using FooBarCompany.Domain;

namespace FooBarCompany.DataAccess.Repositories
{
    public class EmployeeRepositoryDapperImpl(
        IDbConnection db
        ): IEmployeeRepository
    {
        public async Task<Employee?> GetEmployeeById(int employeeId)
        {
            const string sql = @"
                SELECT
                  e.id AS Id,
                  e.name AS Name,
                  e.surname AS Surname,
                  e.phone AS Phone,
                  e.company_id AS CompanyId,

                  e.passport_type AS Type,
                  e.passport_number AS Number,

                  e.department_name AS Name,
                  e.department_phone AS Phone
                FROM employees e
                WHERE e.id = @employeeId;";

            var rows = await db.QueryAsync<Employee, Passport, Department, Employee>(
                sql,
                (emp, pass, dept) =>
                {
                    emp.Passport = pass;
                    emp.Department = dept;
                    return emp;
                },
                new { EmployeeId = employeeId },
                splitOn: "Type,Name"
            );

            return rows.FirstOrDefault();
        }

        public async Task<int> AddEmployee(Employee employee)
        {
            const string insertEmpSql = @"
                    insert into employees
                      (name, surname, phone, company_id,
                       passport_type, passport_number,
                       department_name, department_phone)
                    values
                      (@Name, @Surname, @Phone, @CompanyId,
                       @PassportType, @PassportNumber,
                       @DepartmentName, @DepartmentPhone)
                    returning id;";

            var newId = await db.ExecuteScalarAsync<int>(
                insertEmpSql,
                new
                {
                    employee.Name,
                    employee.Surname,
                    employee.Phone,
                    employee.CompanyId,
                    PassportType = employee.Passport.Type,
                    PassportNumber = employee.Passport.Number,
                    DepartmentName = employee.Department.Name,
                    DepartmentPhone = employee.Department.Phone
                }
            );

            return newId;
        }

        public async Task<int> DeleteEmployee(int employeeId)
        {
            const string sql = @"DELETE FROM employees WHERE id = @Id;";
            return await db.ExecuteAsync(sql, new { Id = employeeId });
        }

        public async Task<List<Employee>> GetEmployeesByCompanyId(int companyId)
        {
            const string sql = @"
                SELECT
                  e.id AS Id,
                  e.name AS Name,
                  e.surname AS Surname,
                  e.phone AS Phone,
                  e.company_id AS CompanyId,

                  e.passport_type AS Type,
                  e.passport_number AS Number,

                  e.department_name AS Name,
                  e.department_phone AS Phone
                FROM employees e
                WHERE e.company_id = @CompanyId;";

            var rows = await db.QueryAsync<Employee, Passport, Department, Employee>(
                sql,
                (emp, pass, dept) =>
                {
                    emp.Passport = pass;
                    emp.Department = dept;
                    return emp;
                },
                new { CompanyId = companyId },
                splitOn: "Type,Name"
            );

            return new List<Employee>(rows);
        }

        public async Task<List<Employee>> GetEmployeesByDepartmentName(string departmentName)
        {
            const string sql = @"
                SELECT
                  e.id AS Id,
                  e.name AS Name,
                  e.surname AS Surname,
                  e.phone AS Phone,
                  e.company_id AS CompanyId,

                  e.passport_type AS Type,
                  e.passport_number AS Number,

                  e.department_name AS Name,
                  e.department_phone AS Phone
                FROM employees e
                WHERE e.department_name = @DepartmentName;";

            var rows = await db.QueryAsync<Employee, Passport, Department, Employee>(
                sql,
                (emp, pass, dept) =>
                {
                    emp.Passport = pass;
                    emp.Department = dept;
                    return emp;
                },
                new { DepartmentName = departmentName },
                splitOn: "Type,Name"
            );

            return new List<Employee>(rows);
        }

        public async Task<bool> UpdateEmployee(Employee employee)
        {
            const string sql = @"
                UPDATE employees
                SET
                  name = @Name,
                  surname = @Surname,
                  phone  = @Phone,
                  company_id  = @CompanyId,
                  passport_type = @PassportType,
                  passport_number = @PassportNumber,
                  department_name = @DepartmentName,
                  department_phone = @DepartmentPhone
                WHERE id = @Id;";

            var affected = await db.ExecuteAsync(
                sql,
                new
                {
                    employee.Name,
                    employee.Surname,
                    employee.Phone,
                    employee.CompanyId,
                    PassportType = employee.Passport.Type,
                    PassportNumber = employee.Passport.Number,
                    DepartmentName = employee.Department.Name,
                    DepartmentPhone = employee.Department.Phone,
                    employee.Id
                });

            return affected > 0;
        }
    }
}