using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using LauncherDeck.Models;

namespace LauncherDeck
{
    public sealed partial class MainPage : Page
    {
        /// <summary>
        /// Holds the user's shortcuts.
        /// The UI updates automatically when items are added or removed.
        /// </summary>
        public ObservableCollection<Shortcut> Shortcuts { get; } = new();
        public MainPage()
        {
            InitializeComponent();
            //Some Examples
            Shortcuts.Add(new Shortcut { Name = "GitHub", Url = "https://github.com" });
            Shortcuts.Add(new Shortcut { Name = "LevNet", Url = "https://share.google/0ruQnEZUyl1YZ2OjI" });
        }
    }
}
