using FooBarCompany.Domain;

namespace FooBarCompany.Application.Dtos
{
    /// <summary>
    /// ДТО для добавления работника. В рамках этой задачи Passport, Department оставил доменными сущностями, а не делал отдельными ДТО
    /// Так как просто незачем
    /// </summary>
    public class EmployeeAddDto
    {
        public string Name { get; set; } = null!;
    
        public string Surname { get; set; } = null!;
    
        public string Phone { get; set; } = null!;

        public int CompanyId { get; set; }

        public Passport Passport { get; set; } = null!;
    
        public Department Department { get; set; } = null!;
    }
}