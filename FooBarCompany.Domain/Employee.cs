namespace FooBarCompany.Domain;

public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    
    public string Surname { get; set; } = null!;
    
    public string Phone { get; set; } = null!;

    public int CompanyId { get; set; }

    public Passport Passport { get; set; } = null!;
    
    public Department Department { get; set; } = null!;
}

public class Passport
{
    public string Type { get; set; } = null!;
    
    public string Number { get; set; } = null!;
}

public class Department
{
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
} 