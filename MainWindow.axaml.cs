using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using LibVLCSharp.Shared;
using System;
using System.IO;
using System.Linq;

namespace NeonPlayer;

public partial class MainWindow : Window
{
    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _mediaPlayer;
    private readonly DispatcherTimer _timer;
    private bool _isSeeking;
    private WindowState _previousWindowState = WindowState.Normal;

    public MainWindow()
    {
        InitializeComponent();

        Core.Initialize();
        _libVlc = new LibVLC();
        _mediaPlayer = new MediaPlayer(_libVlc);
        VideoSurface.MediaPlayer = _mediaPlayer;
        _mediaPlayer.Volume = 80;

        VolumeSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == RangeBase.ValueProperty)
                _mediaPlayer.Volume = (int)VolumeSlider.Value;
        };

        SeekSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == RangeBase.ValueProperty && _isSeeking && _mediaPlayer.Length > 0)
                TimeText.Text = $"{FormatTime((long)SeekSlider.Value)} / {FormatTime(_mediaPlayer.Length)}";
        };

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += (_, _) => UpdatePlaybackUi();
        _timer.Start();

        Closed += (_, _) =>
        {
            _timer.Stop();
            _mediaPlayer.Stop();
            VideoSurface.MediaPlayer = null;
            _mediaPlayer.Dispose();
            _libVlc.Dispose();
        };
    }

    private async void Open_Click(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Открыть видео",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Видеофайлы")
                {
                    Patterns = ["*.mp4", "*.mkv", "*.avi", "*.mov", "*.wmv", "*.webm", "*.m4v", "*.mpeg", "*.mpg"]
                },
                new FilePickerFileType("Все файлы") { Patterns = ["*"] }
            ]
        });

        var file = files.FirstOrDefault();
        if (file is null) return;

        try
        {
            var path = file.Path.LocalPath;
            using var media = new Media(_libVlc, new Uri(path));
            _mediaPlayer.Stop();
            _mediaPlayer.Play(media);
            FileNameText.Text = Path.GetFileName(path);
            EmptyState.IsVisible = false;
            PlayButton.Content = "Ⅱ";
        }
        catch (Exception ex)
        {
            await MessageBoxAsync($"Не удалось открыть файл:\n{ex.Message}");
        }
    }

    private async System.Threading.Tasks.Task MessageBoxAsync(string message)
    {
        var dialog = new Window
        {
            Title = "NEON PLAYER",
            Width = 440,
            SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Background = Avalonia.Media.Brushes.Black,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 16,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    new Button { Content = "Закрыть", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right }
                }
            }
        };
        if (dialog.Content is StackPanel panel && panel.Children[1] is Button close)
            close.Click += (_, _) => dialog.Close();
        await dialog.ShowDialog(this);
    }

    private void PlayPause_Click(object? sender, RoutedEventArgs e)
    {
        if (_mediaPlayer.Media is null) return;
        if (_mediaPlayer.IsPlaying)
        {
            _mediaPlayer.Pause();
            PlayButton.Content = "▶";
        }
        else
        {
            _mediaPlayer.Play();
            PlayButton.Content = "Ⅱ";
        }
    }

    private void Stop_Click(object? sender, RoutedEventArgs e)
    {
        _mediaPlayer.Stop();
        PlayButton.Content = "▶";
        SeekSlider.Value = 0;
        TimeText.Text = "00:00 / 00:00";
        EmptyState.IsVisible = true;
    }

    private void UpdatePlaybackUi()
    {
        if (_mediaPlayer.Length > 0)
        {
            if (!_isSeeking)
            {
                SeekSlider.Maximum = _mediaPlayer.Length;
                SeekSlider.Value = Math.Clamp(_mediaPlayer.Time, 0, _mediaPlayer.Length);
            }
            TimeText.Text = $"{FormatTime(_mediaPlayer.Time)} / {FormatTime(_mediaPlayer.Length)}";
        }

        if (_mediaPlayer.IsPlaying) PlayButton.Content = "Ⅱ";
        else if (_mediaPlayer.Media is not null) PlayButton.Content = "▶";
    }

    private static string FormatTime(long milliseconds)
    {
        var t = TimeSpan.FromMilliseconds(Math.Max(0, milliseconds));
        return t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss") : t.ToString(@"mm\:ss");
    }

    private void SeekSlider_PointerPressed(object? sender, PointerPressedEventArgs e) =>
        _isSeeking = true;

    private void SeekSlider_PointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_mediaPlayer.Length > 0)
            _mediaPlayer.Time = (long)SeekSlider.Value;
        _isSeeking = false;
    }

    private void Fullscreen_Click(object? sender, RoutedEventArgs e)
    {
        if (WindowState != WindowState.FullScreen)
        {
            _previousWindowState = WindowState;
            WindowState = WindowState.FullScreen;
        }
        else
        {
            WindowState = _previousWindowState;
        }
    }

    private void MainWindow_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space)
        {
            PlayPause_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && WindowState == WindowState.FullScreen)
        {
            WindowState = _previousWindowState;
        }
        else if (e.Key == Key.O && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            Open_Click(this, new RoutedEventArgs());
        }
    }
}
