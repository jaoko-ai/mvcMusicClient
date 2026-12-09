using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.Converters;
using LibVLCSharp.Shared;
using Microsoft.VisualBasic;
using musicClient.ViewModels;
using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Videos;
using YoutubeExplode.Videos.Streams;
namespace musicClient.Views;


public partial class MainWindow : Window
{
    // private readonly string videoUrl = @"https://youtu.be/dQw4w9WgXcQ";
    static string mediaPath = Path.Combine($"{Path.GetDirectoryName(Environment.ProcessPath)}", "video.webm");
    private static readonly LibVLC libvlc = new(enableDebugLogs: false);
    private readonly YoutubeClient youtube = new();

    public (string Id, String Title, TimeSpan? Duration, string Url) VideoData;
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
            // VideoData = (result.Id, result.Title, result.Duration, result.Url);
            ViewModel?.AddItem($"{result.Author}", result.Title, $"{result.Duration}", $"{result.Url}");
        }

        var streamManifest = await youtube.Videos.Streams.GetManifestAsync(VideoData.Url);
        var streamInfo = streamManifest.GetAudioOnlyStreams().GetWithHighestBitrate();
        await youtube.Videos.Streams.DownloadAsync(streamInfo, $"video.{streamInfo.Container}");
        Media media = new Media(libvlc, new Uri($"{streamInfo}"));
        var mediaPlayer = new MediaPlayer(media);
        mediaPlayer.Play();
        Console.WriteLine(streamInfo);
    }

    private void Titles_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Console.WriteLine("Selection changed");
        var ViewModel = DataContext as MainWindowViewModel;
        var selectedItem = titles.SelectedItem as MainWindowViewModel.ItemsTable?;

        ViewModel?.LoadingStatus = $"Selected: {selectedItem?.Title} is loading...";
        if (selectedItem != null)
        {
            Console.WriteLine($"Selected item: {selectedItem.Value.Title}");
            var videoUrl = selectedItem.Value.Url;
            var streamManifest = youtube.Videos.Streams.GetManifestAsync(videoUrl).Result;
            var streamInfo = streamManifest.GetAudioOnlyStreams().GetWithHighestBitrate();
            Console.WriteLine("About to play: " + streamInfo);
            ViewModel?.LoadingStatus = $"Playing: {selectedItem?.Title}";
            Media media = new Media(libvlc, new Uri($"{streamInfo.Url}"));
            var mediaPlayer = new MediaPlayer(media);
            mediaPlayer.Play();
        }
    }

    private void titles_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        Console.WriteLine("Hello world");
        Console.WriteLine();
    }
}
