using VigilantApi.Models;

namespace VigilantApi.Data
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (!db.Bicycles.Any())
            {
                db.Bicycles.AddRange(
                    new Bicycle { Name = "Roadster", Features = "Lightweight, Fast, 21 Gears" },
                    new Bicycle { Name = "Mountain Bike", Features = "Shock Absorbers, Durable, 18 Gears" },
                    new Bicycle { Name = "Hybrid Bike", Features = "Comfortable, Multi-purpose, 24 Gears" },
                    new Bicycle { Name = "BMX", Features = "Stunt-ready, Single gear, Reinforced frame" }
                );

                db.SaveChanges();
            }
        }
    }
}
