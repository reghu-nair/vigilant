using Microsoft.AspNetCore.Mvc;
using VigilantApi.Repository;  // for IBicycleRepository
using VigilantApi.Models;      // for Bicycle

namespace VigilantApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BicyclesController : ControllerBase
    {
        private readonly IBicycleRepository _repository;
        private readonly ILogger<BicyclesController> _logger;

        public BicyclesController(IBicycleRepository repository, ILogger<BicyclesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // GET: api/bicycles
        [HttpGet]
        public async Task<IActionResult> GetBicycles()
        {
            _logger.LogInformation("Fetching all bicycles from repository");
            var bikes = await _repository.GetAllAsync();
            return Ok(bikes);
        }

        // GET: api/bicycles/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBicycle(int id)
        {
            _logger.LogInformation("Fetching bicycle with Id {Id}", id);

            var bike = await _repository.GetByIdAsync(id);
            if (bike == null)
            {
                _logger.LogWarning("Bicycle with Id {Id} not found", id);
                return NotFound();
            }

            return Ok(bike);
        }
    }
}
