namespace StudentInformationSystem.ViewModels;

public class NotGirisRowVM
{
    public int OgrenciID { get; set; }
    public string OgrenciAdSoyad { get; set; } = "";
    public string FakulteAd { get; set; } = "";
    public string BolumAd { get; set; } = "";

    public short Yil { get; set; }
    public byte Yariyil { get; set; }

    public byte? Vize { get; set; }
    public byte? Final { get; set; }
}
