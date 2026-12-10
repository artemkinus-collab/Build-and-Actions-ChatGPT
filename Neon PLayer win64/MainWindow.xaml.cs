using LibVLCSharp.Shared;
using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace NeonPlayer;

public partial class MainWindow : Window
{
    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _mediaPlayer;
    private readonly DispatcherTimer _timer;
    private bool _isSeeking;
    private bool _isFullscreen;
    private WindowStyle _oldWindowStyle;
    private WindowState _oldWindowState;
    private ResizeMode _oldResizeMode;

    public MainWindow()
    {
        InitializeComponent();

        _libVlc = new LibVLC();
        _mediaPlayer = new MediaPlayer(_libVlc);
        VideoSurface.MediaPlayer = _mediaPlayer;
        _mediaPlayer.Volume = 80;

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

        KeyDown += MainWindow_KeyDown;
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Открыть видео",
            Filter = "Видеофайлы|*.mp4;*.mkv;*.avi;*.mov;*.wmv;*.webm;*.m4v;*.mpeg;*.mpg|Все файлы|*.*"
        };

        if (dialog.ShowDialog() != true) return;

        try
        {
            using var media = new Media(_libVlc, new Uri(dialog.FileName));
            _mediaPlayer.Stop();
            _mediaPlayer.Play(media);
            FileNameText.Text = Path.GetFileName(dialog.FileName);
            EmptyState.Visibility = Visibility.Collapsed;
            PlayButton.Content = "Ⅱ";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось открыть файл:\n{ex.Message}",
                "NEON PLAYER", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (_mediaPlayer.Media == null) return;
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

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        _mediaPlayer.Stop();
        PlayButton.Content = "▶";
        SeekSlider.Value = 0;
        TimeText.Text = "00:00 / 00:00";
        EmptyState.Visibility = Visibility.Visible;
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
        else if (_mediaPlayer.Media != null) PlayButton.Content = "▶";
    }

    private static string FormatTime(long milliseconds)
    {
        var t = TimeSpan.FromMilliseconds(Math.Max(0, milliseconds));
        return t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss") : t.ToString(@"mm\:ss");
    }

    private void SeekSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_isSeeking && _mediaPlayer.Length > 0)
            TimeText.Text = $"{FormatTime((long)SeekSlider.Value)} / {FormatTime(_mediaPlayer.Length)}";
    }

    private void SeekSlider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) => _isSeeking = true;

    private void SeekSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_mediaPlayer.Length > 0) _mediaPlayer.Time = (long)SeekSlider.Value;
        _isSeeking = false;
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_mediaPlayer != null) _mediaPlayer.Volume = (int)VolumeSlider.Value;
    }

    private void Fullscreen_Click(object sender, RoutedEventArgs e) => ToggleFullscreen();

    private void ToggleFullscreen()
    {
        if (!_isFullscreen)
        {
            _oldWindowStyle = WindowStyle;
            _oldWindowState = WindowState;
            _oldResizeMode = ResizeMode;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowState = WindowState.Maximized;
            _isFullscreen = true;
        }
        else
        {
            WindowStyle = _oldWindowStyle;
            ResizeMode = _oldResizeMode;
            WindowState = _oldWindowState;
            _isFullscreen = false;
        }
    }

    private void MainWindow_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space) { PlayPause_Click(this, new RoutedEventArgs()); e.Handled = true; }
        else if (e.Key == Key.Escape && _isFullscreen) ToggleFullscreen();
        else if (e.Key == Key.O && Keyboard.Modifiers == ModifierKeys.Control)
            Open_Click(this, new RoutedEventArgs());
    }
}
