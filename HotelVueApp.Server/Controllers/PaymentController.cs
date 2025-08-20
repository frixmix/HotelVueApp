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
    public class PaymentController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public PaymentController(HotelDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentListDTO>>> GetPayments()
        {
            var payments = await _context.Payments
                .Include(p => p.Booking)
                    .ThenInclude(b => b.Client)
                .Select(p => new PaymentListDTO
                {
                    Id = p.Id,
                    BookingId = p.BookingId,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethodName = p.PaymentMethod.ToString(),

                    ClientFullName = p.Booking.Client.FirstName + " " + p.Booking.Client.LastName,
                    Pesel = p.Booking.Client.PESEL,

                    RoomTypeName = p.Booking.Room.RoomType.Name
                })
                .ToListAsync();

            return Ok(payments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Payment>> GetPayment(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Booking)
                .Include(p => p.PaymentMethod)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        [HttpPost]
        public async Task<ActionResult<Payment>> CreatePayment([FromBody] PaymentDTO dto)
        {
            var payment = new Payment
            {
                BookingId = dto.BookingId,
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
                PaymentMethodId = dto.PaymentMethodId
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CreatePayment), new { id = payment.Id }, payment);
        }
    }
}
