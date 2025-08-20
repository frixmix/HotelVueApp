namespace HotelVueApp.Server.Data.ModelsDTO 
{
    public class RoomTypeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public string? RoomSize { get; set; }
        public int BedCount { get; set; }
        public int? BedType { get; set; } 


        public string? Description { get; set; }
        public string? Image1 { get; set; }
        public string? Image2 { get; set; }
        public string? Image3 { get; set; }
        public string? Image4 { get; set; }
        public string? Image5 { get; set; }

        public bool? IsTV { get; set; }
        public bool? IsAirConditioning { get; set; }
        public bool? IsWifi { get; set; }
        public bool? IsMinibar { get; set; }
        public bool? IsBalcony { get; set; }
        public bool? IsSafe { get; set; }

    }
}