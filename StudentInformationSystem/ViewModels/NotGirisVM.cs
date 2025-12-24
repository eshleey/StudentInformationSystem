namespace StudentInformationSystem.ViewModels;

public class NotGirisVM
{
    public int DersID { get; set; }
    public string DersAd { get; set; } = "";
    public string FakulteAd { get; set; } = "";
    public string BolumAd { get; set; } = "";

    public short? Yil { get; set; }
    public byte? Yariyil { get; set; }

    public List<NotGirisRowVM> Rows { get; set; } = new();
}
