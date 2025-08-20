using HotelVueApp.Server.Data.Models;
using HotelVueApp.Server.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelVueApp.Server.Data.ModelsDTO;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly HotelDbContext _context;

    public RoomController(HotelDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDTO>>> GetRooms()
    {
        var rooms = await _context.Rooms
            .Include(r => r.RoomType)
            .ToListAsync();

        var result = rooms.Select(r => new RoomDTO
        {
            Id = r.Id,
            Number = r.Number,
            Floor = r.Floor,
            RoomTypeId = r.RoomTypeId,
            Status = r.RoomStatus,
            RoomTypeName = r.RoomType?.Name ?? "Brak",
            PricePerDay = r.RoomType?.PricePerDay ?? 0,
            Image1 = r.RoomType?.Image1,
            Image2 = r.RoomType?.Image2,
            Image3 = r.RoomType?.Image3
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Room>> GetRoom(int id)
    {
        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == id);

        return room == null ? NotFound() : Ok(room);
    }

    [HttpPost]
    public async Task<ActionResult<RoomDTO>> CreateRoom([FromBody] RoomDTO dto)
    {
        var room = new Room
        {
            Number = dto.Number,
            Floor = dto.Floor,
            RoomTypeId = dto.RoomTypeId,
            RoomStatus = dto.Status
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        var roomWithType = await _context.Rooms
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == room.Id);

        var result = new RoomDTO
        {
            Id = roomWithType.Id,
            Number = roomWithType.Number,
            Floor = roomWithType.Floor,
            Status = roomWithType.RoomStatus,
            RoomTypeId = roomWithType.RoomTypeId,
            RoomTypeName = roomWithType.RoomType?.Name,
            PricePerDay = roomWithType.RoomType?.PricePerDay
        };

        return CreatedAtAction(nameof(GetRoom), new { id = result.Id }, result);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoom(int id, [FromBody] RoomDTO dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
            return NotFound();

        room.Number = dto.Number;
        room.Floor = dto.Floor;
        room.RoomTypeId = dto.RoomTypeId;
        room.RoomStatus = dto.Status; 

        await _context.SaveChangesAsync();
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("available")]
    public async Task<ActionResult<IEnumerable<RoomDTO>>> GetAvailableRooms([FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] int guests)
    {
        if (from.Date >= to.Date)
            return BadRequest("Data odjazdu musi być późniejsza niż data przybycia.");

        if (guests < 1 || guests > 4)
            return BadRequest("Obsługiwane są pokoje dla 1-4 osób.");

        var overlappingRoomIds = await _context.Bookings
            .Where(b =>
                (from < b.CheckOutDate && to > b.CheckInDate) &&
                b.Status != BookingStatus.Anulowany &&
                b.Status != BookingStatus.Zakończony)
            .Select(b => b.RoomId)
            .ToListAsync();

        var availableRooms = await _context.Rooms
            .Include(r => r.RoomType)
            .Where(r => r.RoomType.BedCount == guests && !overlappingRoomIds.Contains(r.Id))
            .ToListAsync();

        var result = availableRooms.Select(r => new RoomDTO
        {
            Id = r.Id,
            Number = r.Number,
            Floor = r.Floor,
            Status = r.RoomStatus,
            RoomTypeId = r.RoomTypeId,
            RoomTypeName = r.RoomType?.Name ?? "",
            PricePerDay = r.RoomType?.PricePerDay ?? 0,
            Image1 = r.RoomType?.Image1,
            Image2 = r.RoomType?.Image2,
            Image3 = r.RoomType?.Image3
        });

        return Ok(result);
    }


    [HttpGet("available-status")]
    public async Task<ActionResult<IEnumerable<RoomDTO>>> GetAvailableRoomsByStatus()
    {
        var rooms = await _context.Rooms
            .Include(r => r.RoomType)
            .Where(r => r.RoomStatus == RoomStatus.Dostępny)
            .ToListAsync();

        var result = rooms.Select(r => new RoomDTO
        {
            Id = r.Id,
            Number = r.Number,
            Floor = r.Floor,
            Status = r.RoomStatus,
            RoomTypeId = r.RoomTypeId,
            RoomTypeName = r.RoomType?.Name ?? "",
            PricePerDay = r.RoomType?.PricePerDay ?? 0,
            Image1 = r.RoomType?.Image1,
            Image2 = r.RoomType?.Image2,
            Image3 = r.RoomType?.Image3
        });

        return Ok(result);
    }

    [HttpPut("status/{id}")]
    public async Task<IActionResult> UpdateStatusRoom(int id, [FromBody] StatusUpdateDTO dto)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        room.RoomStatus = (RoomStatus)dto.Status;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("available/today")]
    public async Task<ActionResult<int>> GetAvailableRoomsToday()
    {
        var today = DateTime.Today;

        var bookedRoomIds = await _context.Bookings
            .Where(b =>
                b.Status != BookingStatus.Anulowany &&
                b.CheckInDate <= today &&
                b.CheckOutDate > today)
            .Select(b => b.RoomId)
            .ToListAsync();

        var availableCount = await _context.Rooms
            .CountAsync(r => !bookedRoomIds.Contains(r.Id));

        return Ok(availableCount);
    }

}