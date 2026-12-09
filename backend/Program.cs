using System.ComponentModel;
using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

using var youtube = new YoutubeClient();

var videoUrl = "https://youtu.be/dQw4w9WgXcQ?si=XjocFqP-Jmux9Rfm";

var streamManifest = await youtube.Videos.Streams.GetManifestAsync(videoUrl);

var streamInfo = streamManifest.GetAudioOnlyStreams().GetWithHighestBitrate();

using var stream = await youtube.Videos.Streams.GetAsync(streamInfo);

await youtube.Videos.Streams.DownloadAsync(streamInfo, $"video.{streamInfo.Container}");
