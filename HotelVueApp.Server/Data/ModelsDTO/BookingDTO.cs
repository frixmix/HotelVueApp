using HotelVueApp.Server.Data.Models;

namespace HotelVueApp.Server.Data.ModelsDTO
{
    public class BookingDTO
    {
        public int ClientId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; }
    }
}
