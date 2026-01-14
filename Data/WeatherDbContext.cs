using Microsoft.EntityFrameworkCore;
using IdojarasFigyelo.Models;

namespace IdojarasFigyelo.Data
{
    public class WeatherDbContext : DbContext
    {
        public DbSet<IndoorMeasurement> IndoorMeasurements { get; set; }
        public DbSet<OutdoorMeasurement> OutdoorMeasurements { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=weather.db");
        }
    }
}
