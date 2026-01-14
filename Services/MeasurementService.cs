using Microsoft.EntityFrameworkCore;
using IdojarasFigyelo.Data;
using IdojarasFigyelo.Models;
using System.Globalization;

namespace IdojarasFigyelo.Services {
    public class MeasurementService {
        private readonly WeatherDbContext _context;

        public MeasurementService() {
            _context = new WeatherDbContext();
        }

        public List<IndoorMeasurement> GetIndoorMeasurements() {
            return _context.IndoorMeasurements.OrderBy(m => m.Timestamp).ToList();
        }

        public void AddIndoorMeasurement(IndoorMeasurement measurement) {
            _context.IndoorMeasurements.Add(measurement);
            _context.SaveChanges();
        }

        public void UpdateIndoorMeasurement(IndoorMeasurement measurement) {
            var existingEntity = _context.ChangeTracker.Entries<IndoorMeasurement>()
                                .FirstOrDefault(e => e.Entity.Id == measurement.Id);
            if (existingEntity != null)
            {
                _context.Entry(existingEntity.Entity).State = EntityState.Detached;
            }
            _context.Entry(measurement).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteIndoorMeasurement(int id) {
            var item = _context.IndoorMeasurements.Find(id);
            if (item != null) {
                _context.IndoorMeasurements.Remove(item);
                _context.SaveChanges();
            }
        }
        public List<OutdoorMeasurement> GetOutdoorMeasurements() {
            return _context.OutdoorMeasurements.OrderBy(m => m.Timestamp).ToList();
        }

        public void AddOutdoorMeasurement(OutdoorMeasurement measurement) {
            _context.OutdoorMeasurements.Add(measurement);
            _context.SaveChanges();
        }

        public void UpdateOutdoorMeasurement(OutdoorMeasurement measurement) {
            var existingEntity = _context.ChangeTracker.Entries<OutdoorMeasurement>()
                                .FirstOrDefault(e => e.Entity.Id == measurement.Id);
            if (existingEntity != null)
            {
                _context.Entry(existingEntity.Entity).State = EntityState.Detached;
            }
            _context.Entry(measurement).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteOutdoorMeasurement(int id) {
            var item = _context.OutdoorMeasurements.Find(id);
            if (item != null) {
                _context.OutdoorMeasurements.Remove(item);
                _context.SaveChanges();
            }
        }

        public List<IndoorMeasurement> GetIndoorMeasurements(DateTime from, DateTime to)
        {
            return _context.IndoorMeasurements
                .Where(m => m.Timestamp >= from && m.Timestamp <= to)
                .OrderBy(m => m.Timestamp)
                .ToList();
        }

        public List<OutdoorMeasurement> GetOutdoorMeasurements(DateTime from, DateTime to)
        {
            return _context.OutdoorMeasurements
                .Where(m => m.Timestamp >= from && m.Timestamp <= to)
                .OrderBy(m => m.Timestamp)
                .ToList();
        }

        public double GetIndoorAverageTemperature(DateTime from, DateTime to)
        {
            var list = _context.IndoorMeasurements.Where(m => m.Timestamp >= from && m.Timestamp <= to).ToList();
            return list.Any() ? list.Average(m => m.Temperature) : 0;
        }

        public double GetOutdoorAverageTemperature(DateTime from, DateTime to)
        {
            var list = _context.OutdoorMeasurements.Where(m => m.Timestamp >= from && m.Timestamp <= to).ToList();
            return list.Any() ? list.Average(m => m.Temperature) : 0;
        }

        public List<ComparisonResult> GetDailyMaxComparisonWithTimestamps(DateTime from, DateTime to)
        {
            var indoor = _context.IndoorMeasurements
                .Where(m => m.Timestamp >= from && m.Timestamp <= to)
                .GroupBy(m => m.Timestamp.Date)
                .Select(g => g.OrderByDescending(m => m.Temperature).FirstOrDefault())
                .ToList();

            var outdoor = _context.OutdoorMeasurements
                .Where(m => m.Timestamp >= from && m.Timestamp <= to)
                .GroupBy(m => m.Timestamp.Date)
                .Select(g => g.OrderByDescending(m => m.Temperature).FirstOrDefault())
                .ToList();

            var commonDates = indoor.Select(i => i.Timestamp.Date)
                .Intersect(outdoor.Select(o => o.Timestamp.Date))
                .OrderBy(d => d);

            var result = new List<ComparisonResult>();

            foreach (var date in commonDates)
            {
                var i = indoor.First(x => x.Timestamp.Date == date);
                var o = outdoor.First(x => x.Timestamp.Date == date);

                result.Add(new ComparisonResult
                {
                    Date = date,
                    IndoorMax = i.Temperature,
                    IndoorTime = i.Timestamp,
                    OutdoorMax = o.Temperature,
                    OutdoorTime = o.Timestamp
                });
            }

            return result;
        }

        public double GetAveragePrecipitation(DateTime from, DateTime to)
        {
            var list = _context.OutdoorMeasurements
                .Where(m => m.Timestamp >= from && m.Timestamp <= to)
                .ToList();

            return list.Any() ? list.Average(m => m.Precipitation) : 0;
        }

        public List<double> GetAllOutdoorPressureValues()
        {
            return _context.OutdoorMeasurements
                .Select(m => (double)m.Pressure)
                .ToList();
        }

        public List<(DateTime Date, double Value)> GetDailyHumidityAverage(DateTime from, DateTime to)
        {
            return _context.IndoorMeasurements
                .Where(m => m.Timestamp >= from && m.Timestamp <= to)
                .GroupBy(m => m.Timestamp.Date)
                .Select(g => new { Date = g.Key, Avg = (double)g.Average(x => x.Humidity) })
                .ToList()
                .Select(x => (x.Date, x.Avg))
                .ToList();
        }

        public List<(string WeekLabel, double Spread)> GetWeeklyTemperatureDeviation(DateTime from, DateTime to)
        {
            var list = _context.OutdoorMeasurements
                .Where(m => m.Timestamp >= from && m.Timestamp <= to)
                .ToList();

            var grouped = list
                .GroupBy(m => ISOWeek.GetWeekOfYear(m.Timestamp))
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var temps = g.Select(m => m.Temperature).ToList();
                    var avg = temps.Average();
                    var variance = temps.Sum(t => Math.Pow(t - avg, 2)) / temps.Count;
                    var stddev = Math.Sqrt(variance);
                    var year = g.First().Timestamp.Year;
                    return ($"{year}. {g.Key}. hét", stddev);
                })
                .ToList();

            return grouped;
        }
    }
}
