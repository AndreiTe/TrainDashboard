using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading;

[ApiController]
[Route("api/[controller]")]
public class SimulateController : ControllerBase
{
    private static readonly string SampleFilePath =
        Path.Combine(Directory.GetCurrentDirectory(), "Data", "task-m.json");

    private static List<NextEntry>? _entries;
    private static int _counter = 0;
    private static readonly object _lock = new object();

    // POCO classes matching your JSON structure
    public class NextEntry
    {
        public string Name { get; set; } = "";
        public ReturnValue? ReturnValue { get; set; }
    }

    public class ReturnValue
    {
        public string? Train { get; set; }
        public int ArrivingTime { get; set; }
        public NextStop? NextStopObj { get; set; }
    }

    public class NextStop
    {
        public string? Title { get; set; }
        public string? Departure { get; set; }
    }

    // Ensure JSON data is loaded
    private static void EnsureLoaded()
    {
        if (_entries != null) return;

        lock (_lock)
        {
            if (_entries != null) return;

            if (!System.IO.File.Exists(SampleFilePath))
            {
                _entries = new List<NextEntry>();
                return;
            }

            var txt = System.IO.File.ReadAllText(SampleFilePath);

            // Deserialize JSON directly into POCOs
            try
            {
                using var doc = JsonDocument.Parse(txt);
                var root = doc.RootElement;

                if (root.TryGetProperty("data", out var dataArr) && dataArr.ValueKind == JsonValueKind.Array)
                {
                    _entries = JsonSerializer.Deserialize<List<NextEntry>>(dataArr.GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                        ?? new List<NextEntry>();
                }
                else if (root.ValueKind == JsonValueKind.Array)
                {
                    _entries = JsonSerializer.Deserialize<List<NextEntry>>(root.GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                        ?? new List<NextEntry>();
                }
                else
                {
                    _entries = new List<NextEntry>();
                }
            }
            catch
            {
                _entries = new List<NextEntry>();
            }
        }
    }

    [HttpGet("next")]
    public IActionResult Next()
    {
        EnsureLoaded();
        if (_entries == null || _entries.Count == 0) return NotFound("No sample data loaded");

        var idx = Interlocked.Increment(ref _counter) - 1;
        var item = _entries[idx % _entries.Count];

        var payload = new
        {
            name = item.Name,
            trainNumber = item.ReturnValue?.Train ?? "",
            arrivingTime = item.ReturnValue?.ArrivingTime ?? 0,
            nextStop = new
            {
                title = item.ReturnValue?.NextStopObj?.Title,
                eta = item.ReturnValue?.NextStopObj?.Departure
            }
        };

        return Ok(payload);
    }

    [HttpGet("all")]
    public IActionResult All()
    {
        EnsureLoaded();
        if (_entries == null) return Ok(new object[0]);
        return Ok(_entries);
    }
}