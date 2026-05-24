using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using musicClient.ViewModels;
using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

namespace musicClient.Views;

public partial class MainWindow : Window
{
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
        // var ViewModel = DataContext as MainWindowViewModel;
        // await foreach (var result in youtube.Search.GetVideosAsync(input))
        // {
        //     ViewModel?.AddItem($"Author:  {result.Author}, Title:  {result.Title}, Duration:  {result.Duration}");
        // }

        var streamManifest = await youtube.Videos.Streams.GetManifestAsync(videoUrl);

        var streamInfo = streamManifest.GetAudioOnlyStreams().GetWithHighestBitrate();
        await youtube.Videos.Streams.DownloadAsync(streamInfo, $"video.{streamInfo.Container}");
        Console.WriteLine(streamInfo);
    }
}