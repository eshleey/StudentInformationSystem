namespace StudentInformationSystem.Models
{
    public class Bolum
    {
        public int BolumID { get; set; }
        public string BolumAd { get; set; } = null!;
        public int FakulteID { get; set; }
        public Fakulte? Fakulte { get; set; } = null!;
        public ICollection<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
        public ICollection<Ders> Dersler { get; set; } = new List<Ders>();
    }
}
