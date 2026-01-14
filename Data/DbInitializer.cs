using IdojarasFigyelo.Models;

namespace IdojarasFigyelo.Data {
    public static class DbInitializer {
        public static void Initialize(WeatherDbContext context) {
            context.Database.EnsureCreated();

            if (context.IndoorMeasurements.Any() || context.OutdoorMeasurements.Any())
                return;

            var indoorData = new[]
            {
                new IndoorMeasurement { Timestamp = DateTime.Now.AddHours(-3), Temperature = 21.5f, Humidity = 45.0f },
                new IndoorMeasurement { Timestamp = DateTime.Now.AddHours(-2), Temperature = 22.0f, Humidity = 50.0f },
                new IndoorMeasurement { Timestamp = DateTime.Now.AddHours(-1), Temperature = 22.3f, Humidity = 48.0f }
            };

            var outdoorData = new[]
            {
                new OutdoorMeasurement { Timestamp = DateTime.Now.AddHours(-3), Temperature = 18.4f, Pressure = 1012.3f, Precipitation = 0.0f },
                new OutdoorMeasurement { Timestamp = DateTime.Now.AddHours(-2), Temperature = 19.0f, Pressure = 1011.8f, Precipitation = 0.5f },
                new OutdoorMeasurement { Timestamp = DateTime.Now.AddHours(-1), Temperature = 20.1f, Pressure = 1010.5f, Precipitation = 0.2f }
            };

            context.IndoorMeasurements.AddRange(indoorData);
            context.OutdoorMeasurements.AddRange(outdoorData);
            context.SaveChanges();
        }
    }
}
