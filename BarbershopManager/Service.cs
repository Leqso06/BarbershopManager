namespace BarbershopManager;

public class Service
{
    public Service(string name, decimal price, TimeSpan duration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);
        
        Name = name.Trim();
        Price = price;
        Duration = duration;
    }
    public string Name { get; }
    public decimal Price  { get; }
    public TimeSpan Duration { get; }
}