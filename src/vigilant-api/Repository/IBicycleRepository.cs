using VigilantApi.Models;

public interface IBicycleRepository
{
    Task<IEnumerable<Bicycle>> GetAllAsync();
    Task<Bicycle?> GetByIdAsync(int id);
}
