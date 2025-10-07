namespace FooBarCompany.Application.Exceptions
{
    /// <summary>
    /// Под исключение для ошибок валидации. Такое уже есть в дотнете, просто как пример что можно свои исключения придумывать
    /// </summary>
    public class ValidationException: Exception
    {
        public ValidationException(string? message = "Ошибка в валидации данных") : base(message)
        {
        }
    }
}