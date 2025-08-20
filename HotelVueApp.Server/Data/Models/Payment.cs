namespace HotelVueApp.Server.Data.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int PaymentMethodId { get; set; }

        public Booking Booking { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }

    public enum PaymentMethod
    {
        Karta,
        Przelew,
        Gotówka,
        Blik,
        Inne
    }
}
