namespace HotelVueApp.Server.Data.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; } 

        public Client Client { get; set; }
        public Room Room { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }

    public enum BookingStatus
    {
        Oczekujący,
        Potwierdzony,
        Anulowany,
        Zakończony
    }
}
