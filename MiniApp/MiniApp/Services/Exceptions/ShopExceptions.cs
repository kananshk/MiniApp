namespace MiniApp.Services.Exceptions;

public class ShopException : Exception
{
	public ShopException(string message) : base(message)
	{
	}
}

public sealed class ValidationException : ShopException
{
	public ValidationException(string message) : base(message)
	{
	}
}

public sealed class NotFoundException : ShopException
{
	public NotFoundException(string message) : base(message)
	{
	}
}

public sealed class ConflictException : ShopException
{
	public ConflictException(string message) : base(message)
	{
	}
}
