namespace StudentInformationSystem.Models
{
    public class Fakulte
    {
        public int FakulteID { get; set; }
        public string FakulteAd { get; set; } = null!;
        public ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
    }
}
