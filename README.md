# CTR Custom Tracks Launcher

A .NET MAUI app that lists custom track mods from [ctrcustomtracks.com](https://ctrcustomtracks.com).

## Functionality

- Fetches all posts from the CTR Custom Tracks WordPress API
- Parses each post's content for download buttons. Posts with multiple versions (e.g. v1 and v1.2) produce a separate list entry per version
- Displays all tracks alphabetically in a scrollable list with their download URL
- Clicking/tapping a track opens its download link in the system browser

## Supported Platforms

| Platform | Target Framework |
|---|---|
| Windows | net10.0-windows10.0.19041.0 |
| Android | net10.0-android (API 21+) |
| iOS | net10.0-ios (15.0+) |
| macOS | net10.0-maccatalyst (15.0+) |

## Running

```
dotnet run -f net10.0-windows10.0.19041.0
```

Or use `dotnet watch run` for hot reload during development.

## Project structure

```
Models/
  RenderedText.cs   - DTO for nested WordPress title/content objects
  WpPost.cs         - DTO for a single WordPress post
  TrackEntry.cs     - Display model
Services/
  CtrApiService.cs  - Paginates the API and parses download buttons via regex
MainPage.xaml       - Search bar + CollectionView UI
MainPage.xaml.cs    - Loads data on page appear, handles search filtering and tap-to-open
```
