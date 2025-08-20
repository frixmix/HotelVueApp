namespace HotelVueApp.Server.Data.ModelsDTO
{
    public class PaymentListDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;

        public string ClientFullName { get; set; } = string.Empty;
        public string Pesel { get; set; } = string.Empty;


        public string RoomTypeName { get; set; } = string.Empty;
    }
}
