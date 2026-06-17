
public class Registration
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long EventId { get; set; }
    public long RaceCategoryId { get; set; }
    public DateTime RegistrationDate { get; set; }
    public TimeSpan PredictedTime { get; set; }
    public bool IsPaid { get; set; }

    public Registration()
    {
        
    }
}