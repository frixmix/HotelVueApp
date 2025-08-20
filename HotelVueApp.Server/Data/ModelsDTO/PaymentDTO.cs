namespace HotelVueApp.Server.Data.ModelsDTO
{
    public class PaymentDTO
    {
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int PaymentMethodId { get; set; }

        public string PaymentMethodName { get; set; } = string.Empty;
    }
}
