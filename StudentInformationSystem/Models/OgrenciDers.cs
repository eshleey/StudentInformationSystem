namespace StudentInformationSystem.Models
{
    public class OgrenciDers
    {
        public int OgrenciID { get; set; }
        public Ogrenci Ogrenci { get; set; } = null!;
        public int DersID { get; set; }
        public Ders Ders { get; set; } = null!;
        public short Yil { get; set; }
        public byte Yariyil { get; set; }
        public byte? Vize { get; set; }
        public byte? Final { get; set; }
    }
}
