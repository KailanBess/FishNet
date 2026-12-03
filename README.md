# FishNet

Corner launcher: [optional desktop corner launcher](docs/CORNER-LAUNCHER.md).

FishNet **0.7.0** is a native .NET 10 LTS / WinUI 3 Windows media player, local library and app-link collection in the Aquarium family. This release adds an optional desktop corner launcher under Customize. It restores the existing player with its own app icon and keeps profile settings local. It retains Windows App SDK path-only save pickers for photo, playlist and conversion exports. Selecting a destination does not create or truncate it before validation. Conversion uses read-only source streams and publishes completed output from a same-folder temporary file, preserving prior destinations when preparation/cancellation fails. Export dialogs supply explicit format extensions and an extension-free photo-copy name. It retains the local photo/PDF library, export-copy editing and portable Aquarium.Core settings dependency. Audio/video playback, internet radio and existing records remain available.

The broader development scope comes from the [shared ecosystem specification](https://chatgpt.com/share/6b08a8dd-e4a8-83e9-ab79-0f2360b34a3e), whose full text is tracked in Aquarium. This release implements one part of that roadmap; Tailscale and private networking remain excluded.

## Download

Download `FishNet-windows-x64.zip` from [Releases](../../releases), extract the complete folder and run `FishNet.exe`. Keep all runtime files together. Aquarium can install and update the approved public package. FishNet has no separate updater or built-in browser.

`BUILD-INFO.json` reports whether the package was publisher-signed. Signing remains unavailable until the maintainer supplies genuine credentials. SHA256SUMS verifies package integrity against release metadata; it is not independent publisher authentication.

## Media

- **Home, Music and Videos:** open local files or import folders; browse artwork and search the local catalog. Import supports up to 10,000 records. Supported extensions do not guarantee that Windows can decode a file.
- **Photos and PDF documents:** import folders, browse photos, create albums, filter imported screenshots, relink missing files and read PDFs with page navigation and zoom. Photo information reports decoded dimensions and available recorded metadata; missing metadata stays unknown. A five-second slideshow advances photos only while that view is open. Crop, rotate and brightness export a new PNG/JPEG with source metadata omitted; the source remains unchanged. Native Windows decoders determine format support. Limits: 10,000 records, 200 albums, 64 MB per photo, 100 megapixels for viewing, 16 megapixels for editing, 512 MB and 10,000 pages per PDF. Protected PDF passwords are used for that open operation and are never saved. PDF annotations, text search/OCR, Office documents and RAW development are future work.
- **Player:** native playback, seek and volume controls. Continue watching records video positions; Play queue remembers tracks, order and the selected item. Resume playback is explicit.
- **Playlists:** saved MP3 playlists, ordering, smart rules and M3U exchange.
- **Playback tools:** SRT/VTT subtitles, playback speed, sleep timer and output selection. Choose Windows default or an available device. The preferred device is remembered; an unavailable or disconnected output falls back to Windows default. Refresh the list after connecting devices.
- **Diagnostics:** playback failures report the Windows media error and HRESULT, with guidance distinguishing unavailable decoders from damaged files. FishNet does not automatically download codecs or alter system playback settings.
- **Converter:** compatible Windows audio/video formats, batch queue, cancellation and resumable job records. Available encoders depend on Windows. Completed output is separate from source media.
- **Tags:** edit MP3 tags and cover art while retaining the original backup.
- **Podcasts:** explicit user-added HTTPS RSS feeds, downloaded episodes and subscriptions. Service availability remains the provider's responsibility.
- **Internet radio:** save up to 200 named direct HTTPS audio streams, search stations, play and remove saved entries. Adding a station never connects; Play explicitly uses the Windows media engine. Pause/volume and Close media retain their normal behavior. Station lists load without network access and damaged records are preserved with edits disabled. Codecs, connectivity and regional access depend on Windows and the provider. Radio streams remain separate from local media, queues and video resume records. Public stream addresses are saved in `radio-stations.json`; do not put private tokens in them. No station directory, subscription access, recording or automatic reconnection is provided.
- **Watch media folder:** checks selected folders while FishNet is open and adds new files. Stopping a watch does not remove existing media or files.

## Review duplicate photos

On Photos, narrow the album/search/screenshot filters, then choose **Compare matching photos for duplicate file contents**. FishNet compares file lengths and SHA-256 hashes without changing files or catalog records. Different visual encodings of the same picture do not match. Separate hard links may share storage. Results describe the files at scan time and can become stale.

Each scan supports up to 10,000 matching paths, 64 MiB per file and 2 GiB total reads. Missing, unreadable, linked, oversized and budget-skipped paths remain explicit in the report; partial scans do not establish that the library has no duplicates. Cancel stops without publishing a report. The preview limits displayed groups/paths; an explicit JSON export contains the full results and local paths. Save it outside the active profile folder. No report is uploaded and no automatic deletion is offered.

## Repair a moved folder

Close playback and wait for imports, conversion and podcast downloads to finish. Choose **Repair moved media folder**, enter the previous absolute folder path and choose its replacement. FishNet previews missing files that exist at the same relative paths in the new folder. Existing files are kept; duplicate destinations require individual review.

After confirmation, the repair updates matching photo/PDF catalog, audio/video catalog, playlist and queue references, saved video positions and the selected watched-folder root. Files are never moved or renamed. Previous record contents and the reviewed path map are saved under `%LOCALAPPDATA%\FishNet\repair-backups`. Writes are staged together and already published records are rolled back if another destination fails. Keep a separate backup for power-loss recovery; review recovery records before manually replacing any files. Smart playlist folder rules outside the selected root may need their own edit.

Aquarium **Recovery → Encrypted app records** can back up and restore FishNet catalogs, playlists, queue, app links, preferences, podcast subscriptions and video positions. It does not include media files or downloaded podcast audio. Close FishNet before restoring. Photo/PDF records require Aquarium 0.7.0 or later; earlier backups omit them.

## Services and apps

Add an existing desktop executable, a browser executable or an HTTPS website in a named collection. Links open externally; FishNet does not import third-party accounts or streaming libraries, embed apps, install browsers or disable vendor updaters. Browsers cannot be removed while website links reference them. Missing executables are reported. Only add software you intend to run.

Microsoft Store app identities, arbitrary URI schemes, saved command-line flags and automatic app discovery are not supported. Provider links do not grant a license, subscription or DRM access.

## Local activity history

Customize → **Review local activity** shows up to 500 app-start and error-notice events, with UTC times, fixed codes, IDs, levels and app versions. Notice text, media names/paths, URLs, accounts and exception details are omitted. Records remain in the active profile under `Activity/history.json`; nothing uploads automatically. This is separate from playback history, crash collection, notification history and Aquarium record backups. Up to 16 writes may be pending; failures, cancellation or queue limits latch an explicit incomplete-session warning. Unsupported/corrupt history is preserved, while unrelated media features remain available.

Export saves the immutable snapshot just reviewed through a path-only JSON picker and an atomic write. Choose a destination outside the active profile and program folders; linked paths are refused and cancellation preserves previous destination bytes. Unknown storage fields remain on disk but are excluded from the typed review/export. These logs can still disclose app-use timing; export only when you intend to share that information.

## Appearance and storage

Customize colors, background, border and compact library spacing. Aquarium can optionally review and apply a common Ocean/Midnight/Slate and Mint/Blue/Coral palette to closed, initialized profiles. Local records live under `%LOCALAPPDATA%\FishNet`; unreadable files are preserved with affected edits disabled. Profile files are not included in releases. A second FishNet editor cannot open the same profile concurrently; Windows releases its lease after a crash.

### Separate profiles

The default remains %LOCALAPPDATA%\FishNet. For an isolated profile, set FISHNET_DATA_ROOT to an absolute directory on a local drive, or place FishNet.profile.json beside the executable containing {"DataDirectory":"C:\\Profiles\\FishNet"}. The environment variable takes precedence. Invalid or linked paths stop startup. Close all instances before changing a selector; this chooses a different profile and does not move or merge records. Back up that directory separately: Aquarium's appearance and encrypted-record tools target the default profile. Managed installation removal refuses a custom profile selector so records stored in an installation cannot be silently discarded. Release archives never include a profile selector.

## Build and checks

Requires Windows 10 build 19041+ x64 and .NET 10 LTS. Use Visual Studio's Developer PowerShell or the repository's Windows build workflow.

```powershell
./scripts/Restore-Core.ps1
msbuild src/FishNet/FishNet.csproj /restore /p:Configuration=Release /p:Platform=x64
dotnet run --project tests/FishNet.MediaTests -c Release
dotnet run --project tests/FishNet.ConversionTests -c Release
```

The restore script obtains the published Aquarium.Core 0.4.0 package and verifies its pinned SHA-256 before NuGet uses the local `.core-feed`; no credentials or binary dependencies are committed.

Release packaging reruns both regression suites and checks the source/tag version. Optional signing uses GitHub secrets `WINDOWS_SIGNING_PFX_BASE64` and `WINDOWS_SIGNING_PASSWORD`, plus variable `WINDOWS_TIMESTAMP_URL` with the provider's HTTPS RFC 3161 endpoint. Credentials are available only to main/tag release packaging. Partial configuration, failed trust verification or missing timestamps fail packaging. No signing credentials are committed.

Tests cover record persistence, corrupt-file preservation, folder boundaries, metadata preservation, duplicate repair targets, interrupted repair rollback, playlists and conversion queue state. Physical audio-output removal, actual codec/playback behavior, screen readers and display scaling remain live Windows acceptance checks. See Microsoft's [MediaPlayer documentation](https://learn.microsoft.com/en-us/windows/apps/develop/media-playback/play-audio-and-video-with-mediaplayer).

## License

KailanBess-owned source code is available under the [MIT License](LICENSE). See [licensing scope](LICENSING.md) for ownership limits and third-party components, dependencies and assets that retain their own terms.
