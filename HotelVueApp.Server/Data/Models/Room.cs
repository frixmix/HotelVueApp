namespace HotelVueApp.Server.Data.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int RoomTypeId { get; set; }
        public int Floor { get; set; }
        public int RoomStatusId { get; set; }
        public RoomStatus RoomStatus { get; set; }

        public RoomType RoomType { get; set; }
    }

    public enum RoomStatus
    {
        Dostępny,
        Zajęty,
        Sprzątanie
    }
}
