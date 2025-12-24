namespace StudentInformationSystem.ViewModels;

public class RaporIndexVM
{
    // Filtreler
    public int? OgrenciID { get; set; }
    public short? Yil { get; set; }
    public byte? Yariyil { get; set; }

    // Sonuçlar
    public List<StudentCoursesRowVM> OgrenciDersleri { get; set; } = new();
    public List<CourseCountRowVM> DonemDersSayilari { get; set; } = new();
}
