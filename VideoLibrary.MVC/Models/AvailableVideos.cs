namespace VideoLibrary.MVC.Models;
public class AvailableVideos
{
    public int VideoID { get; set; }

    public string VideoName { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
}