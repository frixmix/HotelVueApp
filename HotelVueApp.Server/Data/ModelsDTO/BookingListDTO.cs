namespace HotelVueApp.Server.Data.ModelsDTO
{
    public class BookingListDTO
    {
        public int Id { get; set; }
        public string ClientFullName { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

}
