using Microsoft.EntityFrameworkCore;
using IdojarasFigyelo.Models;
using IdojarasFigyelo.Services;
using IdojarasFigyelo.Data;

namespace IdojarasFigyelo.Tests
{
    [TestClass]
    public class MeasurementServiceTests
    {
        private MeasurementService _service;
        private WeatherDbContext _context;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<WeatherDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new WeatherDbContext();
            _context.Database.EnsureCreated();

            _service = new MeasurementService();
        }

        [TestMethod]
        public void GetIndoorMeasurements_ShouldReturnList()
        {
            var result = _service.GetIndoorMeasurements();
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(List<IndoorMeasurement>));
        }

        [TestMethod]
        public void GetOutdoorMeasurements_ShouldReturnList()
        {
            var result = _service.GetOutdoorMeasurements();
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(List<OutdoorMeasurement>));
        }

        [TestMethod]
        public void AddAndRetrieveIndoorMeasurement_ShouldWorkCorrectly()
        {
            var newMeasurement = new IndoorMeasurement
            {
                Timestamp = DateTime.Now,
                Temperature = 23.4f,
                Humidity = 55
            };

            _service.AddIndoorMeasurement(newMeasurement);
            var all = _service.GetIndoorMeasurements();

            Assert.IsTrue(all.Any(m => Math.Abs(m.Temperature - 23.4f) < 0.01));
        }

        [TestMethod]
        public void AddAndRetrieveOutdoorMeasurement_ShouldWorkCorrectly()
        {
            var newMeasurement = new OutdoorMeasurement
            {
                Timestamp = DateTime.Now,
                Temperature = 17.2f,
                Pressure = 1012,
                Precipitation = 2.3f
            };

            _service.AddOutdoorMeasurement(newMeasurement);
            var all = _service.GetOutdoorMeasurements();

            Assert.IsTrue(all.Any(m => Math.Abs(m.Temperature - 17.2f) < 0.01));
        }

        [TestMethod]
        public void GetAverageHumidity_ShouldCalculateCorrectly()
        {
            _context.IndoorMeasurements.AddRange(new[]
            {
                new IndoorMeasurement { Timestamp = DateTime.Today, Temperature = 22, Humidity = 50 },
                new IndoorMeasurement { Timestamp = DateTime.Today, Temperature = 24, Humidity = 60 }
            });
            _context.SaveChanges();

            var result = _service.GetDailyHumidityAverage(DateTime.Today, DateTime.Today);

            Assert.IsTrue(result.Count >= 1);
            Assert.IsTrue(result.First().Value >= 50);
        }

        [TestMethod]
        public void GetWeeklyTemperatureDeviation_ShouldReturnValues()
        {
            _context.OutdoorMeasurements.AddRange(new[]
            {
                new OutdoorMeasurement { Timestamp = DateTime.Today.AddDays(-2), Temperature = 15f },
                new OutdoorMeasurement { Timestamp = DateTime.Today.AddDays(-1), Temperature = 20f },
                new OutdoorMeasurement { Timestamp = DateTime.Today, Temperature = 25f }
            });
            _context.SaveChanges();

            var result = _service.GetWeeklyTemperatureDeviation(DateTime.Today.AddDays(-7), DateTime.Today);

            Assert.IsTrue(result.Count >= 1);
            Assert.IsTrue(result.First().Spread >= 0);
        }
    }
}