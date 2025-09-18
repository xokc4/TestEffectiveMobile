using EffectiveMobileCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace EffectiveMobileCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlatformsController : ControllerBase
    {
        // In-memory storage for all platforms
        public static List<PlatformLocation> _platforms = new();

        /// <summary>
        /// Get all platforms, or search by name/location if query is provided.
        /// Example: GET /api/platforms?query=/ru/msk
        /// </summary>
        [HttpGet]
        public IActionResult Get([FromQuery] string? query = null)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Ok(_platforms);

            query = query.Trim();

            var filtered = _platforms
                .Where(p =>
                    p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || // search by name
                    p.Locations.Any(loc =>
                        loc.Equals(query, StringComparison.OrdinalIgnoreCase) || // exact match
                        query.StartsWith(loc + "/") // sub-location match
                    )
                )
                .ToList();

            return Ok(filtered);
        }

        /// <summary>
        /// Upload a .txt file containing platforms.
        /// This replaces all existing in-memory data.
        /// POST /api/platforms/upload
        /// </summary>
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file was uploaded.");

            var allowedExtensions = new[] { ".txt" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
                return BadRequest("Only .txt files are allowed.");

            try
            {
                var platforms = new List<PlatformLocation>();

                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = (await reader.ReadLineAsync())?.Trim();
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var parts = line.Split(':', 2);
                        if (parts.Length != 2) continue;

                        var name = parts[0].Trim();
                        var locations = parts[1]
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .ToList();

                        platforms.Add(new PlatformLocation { Name = name, Locations = locations });
                    }
                }

                _platforms = platforms;

                return Ok(new { status = "ok", totalPlatforms = _platforms.Count });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error processing the file: {ex.Message}");
            }
        }

        /// <summary>
        /// Load platforms from a local file.
        /// Useful for initializing in-memory data at startup.
        /// </summary>
        /// <param name="filePath">Path to the .txt file</param>
        public static void LoadFromFile(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
                return;

            var platforms = new List<PlatformLocation>();

            foreach (var line in System.IO.File.ReadAllLines(filePath))
            {
                var trimmed = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmed)) continue;

                var parts = trimmed.Split(':', 2);
                if (parts.Length != 2) continue;

                var name = parts[0].Trim();
                var locations = parts[1]
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                platforms.Add(new PlatformLocation { Name = name, Locations = locations });
            }

            _platforms = platforms;
        }
    }
}
