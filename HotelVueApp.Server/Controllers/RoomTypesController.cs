using HotelVueApp.Server.Data.Models;
using HotelVueApp.Server.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelVueApp.Server.Data.ModelsDTO;

namespace HotelVueApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public RoomTypesController(HotelDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomTypeDTO>>> GetRoomTypes()
        {
            var result = await _context.RoomTypes
                .Select(rt => new RoomTypeDTO
                {
                    Id = rt.Id,
                    Name = rt.Name,
                    PricePerDay = rt.PricePerDay,
                    RoomSize = rt.RoomSize,
                    BedCount = rt.BedCount,
                    BedType = rt.BedType != null ? (int)rt.BedType : (int?)null,
                    Description = rt.Description,
                    IsTV = rt.IsTV,
                    IsAirConditioning = rt.IsAirConditioning,
                    IsWifi = rt.IsWifi,
                    IsMinibar = rt.IsMinibar,
                    IsBalcony = rt.IsBalcony,
                    IsSafe = rt.IsSafe,
                    Image1 = rt.Image1,
                    Image2 = rt.Image2,
                    Image3 = rt.Image3,
                    Image4 = rt.Image4,
                    Image5 = rt.Image5
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateRoomType([FromBody] RoomTypeDTO dto)
        {
            var type = new RoomType
            {
                Name = dto.Name,
                PricePerDay = dto.PricePerDay,
                RoomSize = dto.RoomSize,
                BedCount = dto.BedCount,
                BedType = dto.BedType.HasValue ? (BedType)dto.BedType.Value : null,
                Description = dto.Description,
                IsTV = dto.IsTV,
                IsAirConditioning = dto.IsAirConditioning,
                IsWifi = dto.IsWifi,
                IsMinibar = dto.IsMinibar,
                IsBalcony = dto.IsBalcony,
                IsSafe = dto.IsSafe,
                Image1 = dto.Image1,
                Image2 = dto.Image2,
                Image3 = dto.Image3,
                Image4 = dto.Image4,
                Image5 = dto.Image5
            };

            _context.RoomTypes.Add(type);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomType(int id, [FromBody] RoomTypeDTO dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var existing = await _context.RoomTypes.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = dto.Name;
            existing.PricePerDay = dto.PricePerDay;
            existing.RoomSize = dto.RoomSize;
            existing.BedCount = dto.BedCount;
            existing.BedType = dto.BedType.HasValue ? (BedType)dto.BedType.Value : null;
            existing.Description = dto.Description;
            existing.IsTV = dto.IsTV;
            existing.IsAirConditioning = dto.IsAirConditioning;
            existing.IsWifi = dto.IsWifi;
            existing.IsMinibar = dto.IsMinibar;
            existing.IsBalcony = dto.IsBalcony;
            existing.IsSafe = dto.IsSafe;
            existing.Image1 = dto.Image1;
            existing.Image2 = dto.Image2;
            existing.Image3 = dto.Image3;
            existing.Image4 = dto.Image4;
            existing.Image5 = dto.Image5;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            var type = await _context.RoomTypes.FindAsync(id);
            if (type == null) return NotFound();

            _context.RoomTypes.Remove(type);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
