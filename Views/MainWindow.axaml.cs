using System.Threading.Tasks;
using Avalonia.Controls;
using musicClient.ViewModels;
using YoutubeExplode;

namespace musicClient.Views;

public partial class MainWindow : Window
{
    YoutubeClient youtube = new YoutubeClient();
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var input = input_field.Text;
        if (input != "" && input != null)
        {
            _ = QueryHandler(input);
        }
    }

    public async Task QueryHandler(string input)
    {
        var ViewModel = DataContext as MainWindowViewModel;
        await foreach (var result in youtube.Search.GetVideosAsync(input))
        {
            ViewModel?.AddItem($"Author:  {result.Author}, Title:  {result.Title}, Duration:  {result.Duration}");
        }

    }
}