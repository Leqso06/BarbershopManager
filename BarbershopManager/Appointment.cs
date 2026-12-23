namespace BarbershopManager;

public class Appointment
{
    public Appointment(Client client, Service service, DateTime start)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(service);
        
        Client = client;
        Service = service;
        StartTime = start;
    }
    
    public Client Client { get; }
    public Service  Service { get; } 
    public DateTime StartTime { get; }
    public DateTime EndTime => StartTime + Service.Duration;

    public bool OverlapsWith(Appointment otherAppointment) =>
        this.StartTime < otherAppointment.EndTime && this.EndTime > otherAppointment.StartTime;
}