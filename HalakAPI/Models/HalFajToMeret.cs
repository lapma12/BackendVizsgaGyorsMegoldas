namespace HalakAPI.Models
{
    public class HalFajToMeret
    {
        public string Faj { get; set; } = null!;
        public decimal MeretCm { get; set; }
        public Halak? ToId { get; set; }
    }
}
