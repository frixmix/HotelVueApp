using HotelVueApp.Server.Data;
using HotelVueApp.Server.Data.Models;
using HotelVueApp.Server.Data.ModelsDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelVueApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public BookingController(HotelDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingListDTO>>> GetBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.Room)
                .Select(b => new BookingListDTO
                {
                    Id = b.Id,
                    ClientFullName = b.Client.FirstName + " " + b.Client.LastName,
                    ClientId = b.ClientId,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room.Number,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    Status = b.Status.ToString()
                })
                .ToListAsync();

            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBooking(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound();

            return Ok(booking);
        }

        [HttpPost]
        public async Task<ActionResult<Booking>> CreateBooking([FromBody] BookingDTO dto)
        {
            if (dto.CheckOutDate <= dto.CheckInDate)
                return BadRequest("Data odjazdu musi być późniejsza niż data przybycia.");

            var booking = new Booking
            {
                ClientId = dto.ClientId,
                RoomId = dto.RoomId,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                Status = dto.Status
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CreateBooking), new { id = booking.Id }, booking);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBooking(int id, [FromBody] BookingDTO dto)
        {
            if (dto.CheckOutDate <= dto.CheckInDate)
                return BadRequest("Data odjazdu musi być późniejsza niż data przybycia.");

            var existing = await _context.Bookings.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.ClientId = dto.ClientId;
            existing.RoomId = dto.RoomId;
            existing.CheckInDate = dto.CheckInDate;
            existing.CheckOutDate = dto.CheckOutDate;
            existing.Status = dto.Status;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
                return NotFound();

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("bookingdetails/{id}")]
        public async Task<ActionResult<BookingDetailsDTO>> GetBookingDetails(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound();

            var payment = await _context.Payments
                .Where(p => p.BookingId == id)
                .FirstOrDefaultAsync(); // może być null

            var result = new BookingDetailsDTO
            {
                Id = booking.Id,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                Status = booking.Status.ToString(),

                Client = new ClientDTO
                {
                    FirstName = booking.Client.FirstName,
                    LastName = booking.Client.LastName,
                    Email = booking.Client.Email,
                    Phone = booking.Client.Phone,
                    PESEL = booking.Client.PESEL
                },

                Room = new RoomDTO
                {
                    Number = booking.Room.Number,
                    Floor = booking.Room.Floor,
                    RoomTypeName = booking.Room.RoomType.Name,
                    Image1 = booking.Room.RoomType.Image1,
                    Image2 = booking.Room.RoomType.Image2,
                    Image3 = booking.Room.RoomType.Image3,
                    PricePerDay = booking.Room.RoomType.PricePerDay
                },

                Payment = payment != null ? new PaymentDTO
                {
                    BookingId = payment.BookingId,
                    Amount = payment.Amount,
                    PaymentDate = payment.PaymentDate,
                    PaymentMethodId = payment.PaymentMethodId,
                    PaymentMethodName = payment.PaymentMethod.ToString()
                } : null
            };

            return Ok(result);
        }


    }
}
