namespace BarbershopManager;

public class Client
{
    public Client(string name, string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        
        string cleaned = phoneNumber.Replace(" ", "");
        
        ArgumentOutOfRangeException.ThrowIfLessThan(cleaned.Length, 9, "phoneNumber.Length");
        
        if (!PhoneNumberIsValid(cleaned))
            throw new ArgumentException("Invalid phone number", nameof(phoneNumber));
        
        Name = name.Trim();
        PhoneNumber = cleaned;
    }
    
    public string Name { get; }
    public string PhoneNumber { get; }

    private static bool PhoneNumberIsValid(string phoneNumber)
    {
        for (int i = 0; i < phoneNumber.Length; i++)
        {
            if (i == 0 && phoneNumber[i] == '+')
                continue;
            
            if (!char.IsAsciiDigit(phoneNumber[i]))
                return false;
        }

        return true;
    }
}