# CarDrop Desktop — Selected Code Samples

This repository showcases a few hand-picked source files from **CarDrop Desktop**, my personal .NET 8 / WPF application for transferring audio files from a Windows PC to a car head-unit over local Wi-Fi (using QR code pairing and on-the-fly ZIP streaming).

Rather than publishing the entire codebase, I put together these excerpts to show how I structure WPF localization and UI helpers.

### Included in this showcase
- **Dynamic Bilingual Support (`PL` / `EN`):** XAML `ResourceDictionary` files and the helper logic responsible for switching languages at runtime without restarting the app.
- **MVVM Utilities:** A clean, reusable `ICommand` helper for WPF bindings.

### Intentionally omitted
- Embedded Kestrel HTTP server & local network discovery
- PIN verification and session handling
- In-memory streaming ZIP transfer and main ViewModels
- Compiled `.exe` releases

*Note: Because these files are extracted directly from a larger desktop project, this repository is for code-reading purposes only and will not build as a standalone solution.*
