namespace MiniShop.OrderService.Business.Exceptions;

public class ExternalServiceException : Exception
{
    public ExternalServiceException(string message) : base(message)
    {
    }
}