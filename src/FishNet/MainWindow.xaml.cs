using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage.Pickers;

namespace FishNet;

public sealed partial class MainWindow : Window
{
    private readonly MediaPlayer player = new() { AutoPlay = false };
    private MediaSource? source;
    private bool closed;
    private CornerLauncher? cornerLauncher;

    public MainWindow()
    {
        InitializeComponent();
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "FishNet.ico"));
        AppWindow.Resize(new Windows.Graphics.SizeInt32(1120, 780));
        AppWindow.Closing += (_, args) => { if (repairPublishing) { args.Cancel = true; ShowError("Wait for the reviewed folder repair to finish before closing FishNet."); } };
        AquariumWorkspace.Mark(this);
        Root.Loaded += InitializeHub;
        PlayerView.SetMediaPlayer(player);
        player.MediaOpened += MediaOpened;
        player.MediaFailed += MediaFailed;
        player.MediaEnded += MediaEnded;
        var watchTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
        watchTimer.Tick += (_, _) =>
        {
            if (watchedPath is not null && player.PlaybackSession.PlaybackState == MediaPlaybackState.Playing)
                SaveWatchPosition();
        };
        watchTimer.Start();
        slideshow.Tick += async (_, _) => await AdvanceVisual(1);
        Closed += (_, _) =>
        {
            closed = true; activityCancellation.Cancel();
            StopVisualWork(); visualPdf = null;
            watchTimer.Stop();
            SetSleepTimer(null);
            folderTimer?.Stop();
            artworkCancellation?.Cancel(); artworkCancellation?.Dispose();
            if (audioDevices is not null)
            {
                audioDevices.Removed -= AudioDeviceRemoved;
                if (audioDevices.Status is Windows.Devices.Enumeration.DeviceWatcherStatus.Started or Windows.Devices.Enumeration.DeviceWatcherStatus.EnumerationCompleted)
                    audioDevices.Stop();
            }
            SaveWatchPosition();
            cancelConversion = true; conversionCancellation?.Cancel(); podcastCancellation?.Cancel();
            player.MediaOpened -= MediaOpened;
            player.MediaFailed -= MediaFailed;
            player.MediaEnded -= MediaEnded;
            player.Pause();
            player.Source = null;
            PlayerView.SetMediaPlayer(null);
            source?.Dispose();
            player.Dispose();
        };
    }

    private async void OpenFile(object sender, RoutedEventArgs e)
    {
        OpenButton.IsEnabled = false;
        try
        {
            var picker = new FileOpenPicker();
            WinRT.Interop.InitializeWithWindow.Initialize(picker, WinRT.Interop.WindowNative.GetWindowHandle(this));
            foreach (var extension in VideoExtensions.Concat(MediaCatalog.AudioExtensions).Concat(VisualLibrary.ImageExtensions).Append(".pdf"))
                picker.FileTypeFilter.Add(extension);
            var file = await picker.PickSingleFileAsync();
            if (file is null || closed) return;
            if (VisualLibrary.Kind(file.Path) is not null) await OpenVisualFileAsync(file);
            else await PlayLocalAsync(file);
        }
        catch (Exception ex)
        {
            if (!closed) ShowError("Could not open media: " + ex.Message);
        }
        finally { if (!closed) OpenButton.IsEnabled = true; }
    }

    private void MediaOpened(MediaPlayer sender, object args) => DispatcherQueue.TryEnqueue(() =>
    {
        if (!closed && source is not null && pendingWatchPosition is TimeSpan position)
        {
            pendingWatchPosition = null;
            if (player.PlaybackSession.CanSeek && position < player.PlaybackSession.NaturalDuration)
                player.PlaybackSession.Position = position;
            player.Play();
        }
        if (!closed && source is not null) PlaybackStatus.Text = "Use the player controls for playback, seeking, and volume.";
    });

    private void MediaEnded(MediaPlayer sender, object args) => DispatcherQueue.TryEnqueue(async () =>
    {
        if (closed) return;
        ForgetFinishedPosition();
        if (playingQueue && playbackQueue.Count > 0) { await NextPlaylistTrack(); return; }
        if (!closed && source is not null) PlaybackStatus.Text = "Playback ended. Replay with the player controls or open another file.";
    });

    private void MediaFailed(MediaPlayer sender, MediaPlayerFailedEventArgs args) => DispatcherQueue.TryEnqueue(() =>
    {
        if (!closed && source is not null)
        {
            player.Pause();
            playingQueue = false;
            playbackDiagnostic = $"Windows media error: {args.Error}; HRESULT 0x{args.ExtendedErrorCode?.HResult ?? 0:X8}. Check the file in another Windows player to distinguish a damaged file from an unavailable decoder. FishNet uses Windows codecs; changing a filename extension does not convert the file.";
            ShowError("Playback failed. This file may be damaged or require a codec not installed in Windows. " + args.ErrorMessage);
            PlaybackStatus.Text = "Unable to play this file. Open another file to continue.";
        }
    });

    private void CloseMedia(object sender, RoutedEventArgs e)
    {
        SaveWatchPosition();
        SetSleepTimer(null);
        watchedPath = null;
        pendingWatchPosition = null;
        playingQueue = false;
        player.Pause();
        player.Source = null;
        playbackItem = null;
        source?.Dispose();
        source = null;
        PlayerView.Visibility = Visibility.Collapsed;
        EmptyState.Visibility = Visibility.Visible;
        CloseButton.IsEnabled = false;
        NowPlaying.Text = "Nothing playing";
        UpdatePlayerLayout();
        PlaybackStatus.Text = "LOCAL PLAYBACK";
        Notice.IsOpen = false;
    }

    private void ShowError(string message)
    {
        Notice.Severity = InfoBarSeverity.Error;
        Notice.Message = message;
        Notice.IsOpen = true;
        _ = localActivity.RecordAsync(LocalActivityKind.ErrorNotice, activityCancellation.Token);
    }
}
