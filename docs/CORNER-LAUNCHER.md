# Corner launcher (unreleased)

Under **Customize**, enable **Corner launcher** to show a small FishNet icon above the taskbar. It is off by default. One click restores the existing player window. The icon remains available while minimized and closes with FishNet. Playback behavior and startup preferences are unchanged.

The icon is 40 logical pixels, uses FishNet's own artwork and occupies its own corner slot alongside the other Aquarium-family apps. Preferences live in the selected FishNet profile as `corner-launcher.json`, using Aquarium.Core's versioned atomic settings store. Unreadable, conflicting and unsupported preferences are preserved. The launcher requires neither a running Aquarium hub nor an account.

Native DPI, display-removal, accessibility and minimize/restore checks remain required before release. This implementation is for Windows.
