
public class Reservation
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long EventId { get; set; }
    public long RaceCategoryId { get; set; }
    public DateTime ReservationDate { get; set; }
}