using HotelVueApp.Server.Data.Models;

namespace HotelVueApp.Server.Data.ModelsDTO
{
    public class RoomDTO
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int Floor { get; set; }
        public int RoomTypeId { get; set; }
        public string? RoomTypeName { get; set; }
        public RoomStatus Status { get; set; }
        public decimal? PricePerDay { get; set; }

        public string? Image1 { get; set; }
        public string? Image2 { get; set; }
        public string? Image3 { get; set; }
    }
}