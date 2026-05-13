public class Customer
{
    public int ID { get; private set; }
    public string Name { get; private set; }
    public string PhoneNumber { get; private set; }

    public Customer(int id, string name, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
    // throw new ArgumentException("Name cannot be empty");
    throw new CustomerValidationException("Name cannot be empty");

        if (name.Any(char.IsDigit))
    // throw new ArgumentException("Name cannot contain numbers");
    throw new CustomerValidationException("Name cannot have numbers");
        
        if (string.IsNullOrWhiteSpace(phoneNumber))
            // throw new ArgumentException("Phone number cannot be empty");
            throw new CustomerValidationException("PHone number cannot be empty");

        if (!phoneNumber.All(char.IsDigit))
            // throw new ArgumentException("Phone number must contain only numbers");
            throw new CustomerValidationException("Phone must contain only numbers");
        ID = id;
        Name = name;
        PhoneNumber = phoneNumber;
    }
}