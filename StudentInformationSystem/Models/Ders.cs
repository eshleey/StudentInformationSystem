namespace StudentInformationSystem.Models
{
    public class Ders
    {
        public int DersID { get; set; }
        public string DersAd { get; set; } = null!;
        public int BolumID { get; set; }
        public Bolum? Bolum { get; set; }
        public ICollection<OgrenciDers> OgrenciDersler { get; set; } = new List<OgrenciDers>();
    }
}
