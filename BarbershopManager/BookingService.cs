namespace BarbershopManager;

public class BookingService
{
    public BookingService(TimeProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        
        _timeProvider = provider;
    }
    
    public void BookAppointment(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        
        ValidateAppointment(appointment);
        _appointments.Add(appointment);
    }

    public IReadOnlyList<Appointment> ListAppointments()
    {
        IReadOnlyList<Appointment> list = _appointments.Where(appointment => appointment.StartTime >= _timeProvider.GetLocalNow().DateTime).OrderBy(appointment => appointment.StartTime).ToList();
        
        return list;
    }

    public bool CancelAppointment(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);

        return _appointments.Remove(appointment);
    }
    
    private void ValidateAppointment(Appointment appointment)
    {   
        if (TimeOnly.FromDateTime(appointment.StartTime) < OpeningTime || TimeOnly.FromDateTime(appointment.EndTime) > ClosingTime)
            throw new BookingException("You can only book in open hours.");

        if (DateOnly.FromDateTime(appointment.StartTime) != DateOnly.FromDateTime(appointment.EndTime))
            throw new BookingException("An appointment must start and end at the same day.");

        if (appointment.StartTime < _timeProvider.GetLocalNow().DateTime)
            throw new BookingException("You can't book in past.");

        if (_appointments.Any(a => appointment.OverlapsWith(a)))
            throw new BookingException("Appointments overlaps with another appointment.");
    }

    private readonly TimeProvider _timeProvider;
    private static readonly TimeOnly OpeningTime = new TimeOnly(9, 0);
    private static readonly TimeOnly ClosingTime = new TimeOnly(18, 0);
    private readonly List<Appointment> _appointments = [];
}