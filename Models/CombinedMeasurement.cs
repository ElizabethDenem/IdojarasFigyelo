namespace IdojarasFigyelo.Models
{
    public class CombinedMeasurement
    {
        public string Source { get; set; }
        public DateTime Timestamp { get; set; }
        public float? Temperature { get; set; }
        public float? Humidity { get; set; }
        public float? Pressure { get; set; }
        public float? Precipitation { get; set; }
    }
}
