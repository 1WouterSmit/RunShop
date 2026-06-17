
public class Event
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public string? Location { get; set; }
    public RaceType Type { get; set; }
}