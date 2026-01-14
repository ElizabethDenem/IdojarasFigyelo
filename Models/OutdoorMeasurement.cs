namespace IdojarasFigyelo.Models {
    public class OutdoorMeasurement {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public float Temperature { get; set; }
        public float Pressure { get; set; }
        public float Precipitation { get; set; }
    }
}
