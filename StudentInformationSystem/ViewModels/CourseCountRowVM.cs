namespace StudentInformationSystem.ViewModels;

public class CourseCountRowVM
{
    public int DersID { get; set; }
    public string DersAd { get; set; } = "";

    public string FakulteAd { get; set; } = "";
    public string BolumAd { get; set; } = "";

    public int OgrenciSayisi { get; set; }
}
