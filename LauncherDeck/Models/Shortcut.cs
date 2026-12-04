using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace LauncherDeck.Models
{
    public class Shortcut
    {
        public string Name {get; set;} = "";
        public string Url { get; set; } = "";
        public ImageSource? Icon =>
        Uri.TryCreate(Url, UriKind.Absolute, out var uri) && uri.Scheme.StartsWith("http")
        ? new BitmapImage(new Uri($"https://www.google.com/s2/favicons?domain={uri.Host}&sz=64"))
        : null;
    }
}
