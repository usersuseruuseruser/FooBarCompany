using FooBarCompany.Application.Dtos;
using FooBarCompany.Application.Services;
using FooBarCompany.Domain;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FooBarCompany.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmployeeController(IEmployeeService employeeService) : ControllerBase
    {
        // POST: api/employee
        [HttpPost]
        [SwaggerOperation(
            Summary = "Добавить нового сотрудника",
            Description = "Создаёт сотрудника по переданной модели. Возвращает 200, если создано успешно."
        )]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeAddDto employee)
        {
            var res = await employeeService.AddEmployee(employee);
            return Ok(res);
        }

        // DELETE: api/employee/{id}
        [HttpDelete("{employeeId:int}")]
        [SwaggerOperation(
            Summary = "Удалить сотрудника",
            Description = "Удаляет сотрудника по идентификатору. Возвращает 204 при успехе или 404, если не найден."
        )]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEmployee([FromRoute] int employeeId)
        {
            var ok = await employeeService.DeleteEmployee(employeeId);
            return ok
                ? NoContent()
                : NotFound(new ProblemDetails
                {
                    Title = "Сотрудник не найден",
                    Status = StatusCodes.Status404NotFound
                });
        }

        // GET: api/employee/company/{companyId}
        [HttpGet("company/{companyId:int}")]
        [SwaggerOperation(
            Summary = "Получить сотрудников по ID компании",
            Description = "Возвращает список сотрудников, относящихся к указанной компании."
        )]
        [ProducesResponseType(typeof(List<Employee>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCompany([FromRoute] int companyId)
        {
            var list = await employeeService.GetEmployeesByCompanyId(companyId);
            return Ok(list);
        }

        // GET: api/employee/department/{departmentName}
        [HttpGet("department/{departmentName}")]
        [SwaggerOperation(
            Summary = "Получить сотрудников по названию департамента",
            Description = "Возвращает список сотрудников, относящихся к указанному департаменту."
        )]
        [ProducesResponseType(typeof(List<Employee>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByDepartment([FromRoute] string departmentName)
        {
            var list = await employeeService.GetEmployeesByDepartmentName(departmentName);
            return Ok(list);
        }

        // PATCH: api/employee/{id}
        [HttpPatch("{employeeId:int}")]
        [Consumes("application/json-patch+json")]
        [SwaggerOperation(
            Summary = "Обновить данные сотрудника (JSON Patch)",
            Description = "Применяет изменения к сотруднику. Возвращает 204 при успехе или 404, если не найден."
        )]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PatchEmployee(
            [FromRoute] int employeeId,
            [FromBody] JsonPatchDocument<Employee> patch)
        {
            var ok = await employeeService.UpdateEmployee(employeeId, patch);
            return ok
                ? NoContent()
                : NotFound(new ProblemDetails
                {
                    Title = "Сотрудник не найден",
                    Status = StatusCodes.Status404NotFound
                });
        }
    }
}