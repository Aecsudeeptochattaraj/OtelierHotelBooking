namespace OtelierFunctionHotelBooking.Models
{
    public class Hotel
    {
        public int HotelId { get; set; }
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public ICollection<Bookings>? Bookings { get; set; }
    }
}
