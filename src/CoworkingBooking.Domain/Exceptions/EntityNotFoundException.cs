namespace CoworkingBooking.Domain.Exceptions;

public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, object key)
        : base($"{entityName} с идентификатором '{key}' не найден(а).")
    {
    }
}
