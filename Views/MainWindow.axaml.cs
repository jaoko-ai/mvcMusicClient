using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using LibVLCSharp.Shared;
using musicClient.ViewModels;
using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Videos;
using YoutubeExplode.Videos.Streams;
namespace musicClient.Views;


public partial class MainWindow : Window
{
    static string mediaPath = Path.Combine($"{Path.GetDirectoryName(Environment.ProcessPath)}", "video.webm");
    private static readonly LibVLC libvlc = new LibVLC(enableDebugLogs: true);
    private readonly string videoUrl = @"https://youtu.be/dQw4w9WgXcQ";
    private readonly YoutubeClient youtube = new();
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
        var videos = youtube.Search.GetVideosAsync(input).Take(10);
        await foreach (var result in videos)
        {
            ViewModel?.AddItem($"{result.Author}", result.Title, $"{result.Duration}", $"{result.Url}");

        }
        var streamManifest = await youtube.Videos.Streams.GetManifestAsync(videoUrl);
        var streamInfo = streamManifest.GetAudioOnlyStreams().GetWithHighestBitrate();
        // await youtube.Videos.Streams.DownloadAsync(streamInfo, $"video.{streamInfo.Container}");
        Media media = new Media(libvlc, new Uri($"{streamInfo}"));

        Console.WriteLine(streamInfo);

    }
}
