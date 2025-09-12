using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;

namespace IfenLauncher;

public class GameItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Version { get; set; } = "";

    // ms-appx URI to an image packaged with the app (e.g., Assets/mycover.png)
    public string CoverPath { get; set; } = "ms-appx:///Assets/logo.png";

    // Strongly-typed image source for x:Bind
    public ImageSource CoverImage => new BitmapImage(new Uri(CoverPath));
}