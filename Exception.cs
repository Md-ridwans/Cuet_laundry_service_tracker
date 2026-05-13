public class CustomerValidationException: Exception
{
    public CustomerValidationException(string message):base(message){}
}

public class InvalidClothTypeException : Exception
{
    public InvalidClothTypeException(string message): base(message){}
}

public class InvalidServiceException : Exception
{
    public InvalidServiceException(string message) : base(message){}
}

public class OrderNotFoundException: Exception
{
    public OrderNotFoundException(string message) : base(message){}
}

public class EmptyOrderException: Exception
{
    public EmptyOrderException(string message) : base(message){}
}

