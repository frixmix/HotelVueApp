namespace HotelVueApp.Server.Data.ModelsDTO 
{
    public class UpdateEmployeeProfileDTO
    {
        public string Email { get; set; } = string.Empty;
        public string? NewPassword { get; set; }
        public string? Picture { get; set; }
    }
}