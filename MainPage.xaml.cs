using CustomTeamRacingLauncher.Models;
using CustomTeamRacingLauncher.Services;

namespace CustomTeamRacingLauncher;

public partial class MainPage : ContentPage
{
	private readonly CtrApiService _apiService;
	private List<TrackEntry> _allTracks = [];

	public MainPage(CtrApiService apiService)
	{
		InitializeComponent();
		_apiService = apiService;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		// Only load once
		if (TrackList.IsVisible || ErrorLabel.IsVisible) return;

		try
		{
			_allTracks = await _apiService.GetAllTracksAsync();
			TrackList.ItemsSource = _allTracks;
			LoadingIndicator.IsVisible = false;
			TrackList.IsVisible = true;
			SearchBar.IsVisible = true;
		}
		catch (Exception ex)
		{
			LoadingIndicator.IsVisible = false;
			ErrorLabel.Text = $"Failed to load tracks.\n{ex.Message}";
			ErrorLabel.IsVisible = true;
		}
	}

	private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
	{
		var query = e.NewTextValue?.Trim() ?? string.Empty;
		TrackList.ItemsSource = string.IsNullOrEmpty(query)
			? _allTracks
			: [.. _allTracks.Where(t => t.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase))];
	}

	private async void OnTrackSelected(object? sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection.FirstOrDefault() is not TrackEntry entry) return;

		// Clear selection so the same item can be clicked again
		((CollectionView)sender!).SelectedItem = null;

		if (Uri.TryCreate(entry.DownloadUrl, UriKind.Absolute, out var uri))
			await Launcher.OpenAsync(uri);
	}
}
