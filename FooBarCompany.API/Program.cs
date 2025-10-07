using System.Data;
using Dapper;
using FooBarCompany.Application.Repositories;
using FooBarCompany.Application.Services;
using FooBarCompany.AppLogic;
using FooBarCompany.DataAccess.Repositories;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.EnableAnnotations();
});
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepositoryDapperImpl>();
builder.Services.AddScoped<IEmployeeService, EmployeeServiceBasicImpl>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddScoped<IDbConnection>(sp =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new NpgsqlConnection(connectionString);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Типа накатываем миграции
await using (var scope = app.Services.CreateAsyncScope())
{
    var connection = scope.ServiceProvider.GetRequiredService<IDbConnection>();
    
    var createTableQuery = @"
        CREATE TABLE IF NOT EXISTS Employees (
            id SERIAL PRIMARY KEY,
            name VARCHAR(100) NOT NULL,
            surname VARCHAR(100) NOT NULL,
            phone VARCHAR(20) NOT NULL,
            company_id INT NOT NULL,
            passport_type VARCHAR(50) NOT NULL,
            passport_number VARCHAR(50) NOT NULL,
            department_name VARCHAR(100) NOT NULL,
            department_phone VARCHAR(20) NOT NULL
        );
    ";
    await connection.ExecuteAsync(createTableQuery);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();