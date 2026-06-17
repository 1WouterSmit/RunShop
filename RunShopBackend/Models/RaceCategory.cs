
public class RaceCategory
{
    public long Id { get; set; }
    public long EventId { get; set; }
    public required virtual Event Event { get; set; }
    public DateTime Start { get; set; }
    public DateTime? End { get; set; }
    public RaceType Type { get; set; }
    public int MaxParticipants { get; set; }
}