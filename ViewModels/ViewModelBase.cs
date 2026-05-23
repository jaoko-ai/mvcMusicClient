using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using YoutubeExplode;
using System.Threading.Tasks;
using System.ComponentModel;

namespace musicClient.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    public YoutubeClient youtube = new YoutubeClient();
    public ObservableCollection<string> Items { get; set; } = [];

    public async Task AddItem(string input) => Items.Add(input);
}
