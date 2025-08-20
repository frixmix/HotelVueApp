namespace HotelVueApp.Server.Data.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public string Picture { get; set; }
        public string PasswordHash { get; set; }
    }

}
