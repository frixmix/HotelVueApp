namespace HotelVueApp.Server.Data.ModelsDTO
{
    public class BookingDetailsDTO
    {
        public int Id { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = string.Empty;

        public ClientDTO Client { get; set; }
        public RoomDTO Room { get; set; }
        public PaymentDTO? Payment { get; set; }
    }

}
