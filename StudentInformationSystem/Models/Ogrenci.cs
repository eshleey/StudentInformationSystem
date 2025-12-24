namespace StudentInformationSystem.Models
{
    public class Ogrenci
    {
        public int OgrenciID { get; set; }
        public string Ad { get; set; } = null!;
        public string Soyad { get; set; } = null!;
        public int BolumID { get; set; }
        public Bolum? Bolum { get; set; } = null!;
        public ICollection<OgrenciDers> OgrenciDersler { get; set; } = new List<OgrenciDers>();
    }
}
