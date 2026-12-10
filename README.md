# NEON PLAYER

A neon-themed desktop video player built with Avalonia UI and LibVLCSharp.

## Platforms

- Windows x64 — self-contained single-file publish.
- Ubuntu/Linux x64 — self-contained .NET publish, with LibVLC supplied by the system.

## Ubuntu requirements

The Debian package declares these runtime dependencies:

- `libvlc5`
- `vlc-plugin-base`
- `vlc-plugin-video-output`

Install the `.deb` package using Ubuntu's package installer. The portable `.tar.gz` archive requires the same LibVLC runtime packages to be installed separately.

## Controls

- Open file: button or Ctrl+O
- Play/Pause: Space
- Stop: ■
- Fullscreen: ⛶ or Escape to leave fullscreen

Build artifacts are uploaded to GitHub Actions and are not committed to the source repository.
