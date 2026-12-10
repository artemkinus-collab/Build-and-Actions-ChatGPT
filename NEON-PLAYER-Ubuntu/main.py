#!/usr/bin/env python3
import sys
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk, Gio, Gdk


class NeonPlayer(Gtk.Application):
    def __init__(self):
        super().__init__(
            application_id="io.neonplayer.Ubuntu",
            flags=Gio.ApplicationFlags.HANDLES_OPEN,
        )
        self.window = None
        self.video = None

    def do_activate(self):
        if self.window:
            self.window.present()
            return

        self.window = Gtk.ApplicationWindow(application=self)
        self.window.set_title("NEON PLAYER")
        self.window.set_default_size(1120, 700)
        self.window.set_size_request(720, 480)

        css = Gtk.CssProvider()
        css.load_from_data(b"""
            window { background: #090b12; color: #eef2ff; }
            .topbar { background: #111522; padding: 14px 18px; border-bottom: 1px solid #29334b; }
            .brand { color: #f3f5ff; font-size: 19px; font-weight: 800; letter-spacing: 2px; }
            .accent { color: #a78bfa; }
            button { background: #20283a; color: #eef2ff; border: 1px solid #39445e; border-radius: 10px; padding: 9px 16px; }
            button:hover { background: #303c56; border-color: #9b8cff; }
            .open-button { background: #6d4aff; border-color: #8d75ff; color: white; font-weight: 700; }
            .open-button:hover { background: #8065ff; }
            .video-area { background: #030409; }
            .footer { background: #111522; padding: 10px 16px; border-top: 1px solid #29334b; }
            .hint { color: #818ba5; font-size: 11px; }
            video { background: #030409; }
        """)
        display = Gdk.Display.get_default()
        if display:
            Gtk.StyleContext.add_provider_for_display(
                display, css, Gtk.STYLE_PROVIDER_PRIORITY_APPLICATION
            )

        root = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=0)
        self.window.set_child(root)

        topbar = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=12)
        topbar.add_css_class("topbar")
        brand = Gtk.Label(label="NEON <span class='accent'>PLAYER</span>")
        brand.set_use_markup(True)
        brand.add_css_class("brand")
        brand.set_xalign(0)
        topbar.append(brand)

        spacer = Gtk.Box()
        spacer.set_hexpand(True)
        topbar.append(spacer)

        open_button = Gtk.Button(label="Открыть видео")
        open_button.add_css_class("open-button")
        open_button.connect("clicked", self.open_file)
        topbar.append(open_button)

        fullscreen_button = Gtk.Button(label="Полный экран")
        fullscreen_button.connect("clicked", self.toggle_fullscreen)
        topbar.append(fullscreen_button)
        root.append(topbar)

        video_area = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=0)
        video_area.add_css_class("video-area")
        video_area.set_hexpand(True)
        video_area.set_vexpand(True)

        self.video = Gtk.Video.new()
        self.video.set_hexpand(True)
        self.video.set_vexpand(True)
        self.video.set_autoplay(False)
        video_area.append(self.video)
        root.append(video_area)

        controls = Gtk.MediaControls.new(self.video)
        controls.set_margin_start(18)
        controls.set_margin_end(18)
        controls.set_margin_top(8)
        controls.set_margin_bottom(8)
        root.append(controls)

        footer = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=8)
        footer.add_css_class("footer")
        status = Gtk.Label(label="Готов к воспроизведению")
        status.add_css_class("hint")
        status.set_xalign(0)
        footer.append(status)
        root.append(footer)

        self.window.present()

    def do_open(self, files, n_files, hint):
        """Open files passed by the desktop environment through the MIME handler."""
        self.activate()
        if not self.video or not files:
            return
        self.video.set_file(files[0])
        self.video.set_autoplay(True)

    def open_file(self, _button):
        chooser = Gtk.FileChooserNative.new(
            "Открыть видео", self.window, Gtk.FileChooserAction.OPEN, "Открыть", "Отмена"
        )
        video_filter = Gtk.FileFilter()
        video_filter.set_name("Видеофайлы")
        for pattern in ("*.mp4", "*.mkv", "*.avi", "*.mov", "*.webm", "*.mpeg", "*.mpg", "*.m4v"):
            video_filter.add_pattern(pattern)
        chooser.add_filter(video_filter)
        chooser.connect("response", self.on_file_chosen)
        chooser.show()

    def on_file_chosen(self, chooser, response):
        if response == Gtk.ResponseType.ACCEPT:
            file = chooser.get_file()
            if file:
                self.video.set_file(file)
                self.video.set_autoplay(True)
        chooser.destroy()

    def toggle_fullscreen(self, _button):
        if self.window.is_fullscreen():
            self.window.unfullscreen()
        else:
            self.window.fullscreen()


if __name__ == "__main__":
    app = NeonPlayer()
    raise SystemExit(app.run(sys.argv))
