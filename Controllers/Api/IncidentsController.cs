using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public IncidentsController(ApplicationDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Incident incident)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        incident.CreatedAt = DateTime.UtcNow;
        _db.Incidents.Add(incident);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = incident.Id }, incident);
    }

    [HttpGet("byTrain/{trainNumber}")]
    public async Task<IActionResult> GetByTrain(string trainNumber)
    {
        var list = await _db.Incidents
            .Where(i => i.TrainNumber == trainNumber)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Incidents.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpGet("counts")]
    public async Task<IActionResult> GetCounts()
    {
        var counts = await _db.Incidents
            .GroupBy(i => i.TrainNumber)
            .Select(g => new { TrainNumber = g.Key, Count = g.Count() })
            .ToListAsync();

        // return as dictionary { "1234": 5, "5678": 2 }
        var dict = counts.ToDictionary(x => x.TrainNumber, x => x.Count);

        return Ok(dict);
    }
}
