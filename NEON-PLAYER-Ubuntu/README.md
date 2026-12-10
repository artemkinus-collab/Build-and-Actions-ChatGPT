# NEON PLAYER — Ubuntu Edition

A dedicated Ubuntu desktop video player built with native GTK 4 widgets and GStreamer's playback backend. This is a separate Linux application; it does not reuse the Windows WPF interface.

## Supported system

- Ubuntu 22.04 LTS or newer, 64-bit (amd64)
- GTK 4 and GStreamer runtime dependencies are installed automatically by the DEB package.

## Build

The GitHub Actions workflow **Build NEON PLAYER Ubuntu** creates a Debian package and a source archive. Download them from the workflow run's **Artifacts** section.

## Install

```bash
sudo apt install ./neon-player_1.0.0_amd64.deb
```

Launch **NEON PLAYER** from the applications menu or run:

```bash
neon-player
```

The player uses Ubuntu's GTK 4 video widget and GStreamer plugins. Available codecs depend on the installed GStreamer plugin packages.
