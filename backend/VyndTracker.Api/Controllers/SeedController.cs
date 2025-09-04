using Microsoft.AspNetCore.Mvc;
using VyndTracker.Api.SeedData;

namespace VyndTracker.Api.Controllers
{
    /// <summary>
    /// Controller for database seeding operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly FirestoreSeeder _seeder;
        private readonly ILogger<SeedController> _logger;

        public SeedController(FirestoreSeeder seeder, ILogger<SeedController> logger)
        {
            _seeder = seeder;
            _logger = logger;
        }

        /// <summary>
        /// Seeds the Firestore database with sample tracker data
        /// </summary>
        /// <returns>Result of seeding operation</returns>
        [HttpPost("trackers")]
        public async Task<ActionResult> SeedTrackers()
        {
            try
            {
                _logger.LogInformation("Seed trackers endpoint called");

                // Check if data already exists
                var hasData = await _seeder.HasSeedDataAsync();
                if (hasData)
                {
                    return Ok(new { message = "Database already contains seed data. No action taken." });
                }

                // Seed the database
                await _seeder.SeedAsync();

                return Ok(new 
                { 
                    message = "Successfully seeded tracker data",
                    trackers = new[]
                    {
                        "123456789012345 - Available for linking",
                        "222222222222222 - Already linked to shipment SH001",  
                        "111111111111111 - Has container TGHU9876543, no shipment",
                        "333333333333333 - Available for linking"
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding tracker data");
                return StatusCode(500, new { message = "Error seeding database", error = ex.Message });
            }
        }

        /// <summary>
        /// Checks if seed data exists in the database
        /// </summary>
        /// <returns>Status of seed data</returns>
        [HttpGet("status")]
        public async Task<ActionResult> GetSeedStatus()
        {
            try
            {
                var hasData = await _seeder.HasSeedDataAsync();
                return Ok(new 
                { 
                    hasSeedData = hasData,
                    message = hasData ? "Database contains seed data" : "Database does not contain seed data"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking seed status");
                return StatusCode(500, new { message = "Error checking seed status", error = ex.Message });
            }
        }
    }
}