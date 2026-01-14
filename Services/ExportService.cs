//using System.Xml.Linq;
//using IdojarasFigyelo.Data;

//namespace IdojarasFigyelo.Services {
//    public class ExportService {
//        private readonly WeatherDbContext _context;

//        public ExportService() {
//            _context = new WeatherDbContext();
//        }

//        public void ExportWeeklyPressureModeToXml(int year, int weekNumber, string filePath) {
//            var data = _context.OutdoorMeasurements
//                .Where(m => GetIso8601WeekOfYear(m.Timestamp) == weekNumber && m.Timestamp.Year == year)
//                .GroupBy(m => m.Pressure)
//                .Select(g => new { Pressure = g.Key, Count = g.Count() })
//                .OrderByDescending(x => x.Count)
//                .ToList();

//            if (data.Count == 0) return;

//            float mode = data.First().Pressure;

//            var xml = new XElement("WeeklyPressureMode",
//                new XAttribute("Year", year),
//                new XAttribute("Week", weekNumber),
//                new XElement("ModePressure", mode)
//            );

//            xml.Save(filePath);
//        }

//        private int GetIso8601WeekOfYear(DateTime time) {
//            var day = System.Globalization.CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
//            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
//                time = time.AddDays(3);
//            return System.Globalization.CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time,
//                System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
//        }

//    }
//}
