using Microsoft.EntityFrameworkCore;
using VigilantApi.Data;
using VigilantApi.Models;

namespace VigilantApi.Repository   // optional but recommended
{
    public class BicycleRepository : IBicycleRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<BicycleRepository> _logger;

        public BicycleRepository(AppDbContext context, ILogger<BicycleRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Bicycle>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all bicycles from DB");
            return await _context.Bicycles.ToListAsync();
        }

        public async Task<Bicycle?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Fetching bicycle with Id {Id}", id);
            return await _context.Bicycles.FindAsync(id);
        }
    }
}
