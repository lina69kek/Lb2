namespace Lab1.Models
{
    public class CalcRequest
    {
        public double A { get; set; }
        public double B { get; set; }
    }
    public class Calculation
    {
        public int Id { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public double Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

