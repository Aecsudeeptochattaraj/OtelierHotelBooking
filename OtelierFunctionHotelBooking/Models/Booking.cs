using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelierFunctionHotelBooking.Models
{
    [Table("bookings")] // Map to the table
    public class Bookings
    {
        [Column("id")]
        public int BookingId { get; set; }   // maps to 'id' in DB

        [Column("hotelid")]
        public int HotelId { get; set; }

        [Column("customername")]
        public string GuestName { get; set; } = null!;

        [Column("checkindate")]
        public DateTime CheckInDate { get; set; }

        [Column("checkoutdate")]
        public DateTime CheckOutDate { get; set; }
        [Column("createdby")]
        public string CreatedBy { get; set; } = null!;
    }
}
