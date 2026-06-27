using HeatMapApp.Data;
using HeatMapApp.Models;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace HeatMapApp;

public partial class MainPage : ContentPage
{
    private readonly LocationDatabase _db = new();
    private IDispatcherTimer? _timer;
    private bool _tracking;

    public MainPage()
    {
        InitializeComponent();
        Loaded += async (s, e) => await LoadHeatMap();
    }

    private async void OnTrackClicked(object sender, EventArgs e)
    {
        if (_tracking)
        {
            StopTracking();
            return;
        }

        var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
        {
            statusLabel.Text = "Location permission denied";
            return;
        }

        _tracking = true;
        trackBtn.Text = "Stop Tracking";
        statusLabel.Text = "Tracking...";

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(5);   // capture a point every 5 seconds
        _timer.Tick += async (s, a) => await CaptureLocation();
        _timer.Start();

        await CaptureLocation();   // capture one immediately
    }

    private void StopTracking()
    {
        _tracking = false;
        _timer?.Stop();
        trackBtn.Text = "Start Tracking";
        statusLabel.Text = "Stopped";
    }

    private async Task CaptureLocation()
    {
        try
        {
            var loc = await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10)));

            if (loc is null) return;

            await _db.SaveAsync(new LocationRecord
            {
                Latitude = loc.Latitude,
                Longitude = loc.Longitude,
                Timestamp = DateTime.Now
            });

            AddHeatPoint(loc.Latitude, loc.Longitude);

            map.MoveToRegion(MapSpan.FromCenterAndRadius(
                new Location(loc.Latitude, loc.Longitude), Distance.FromMeters(500)));

            statusLabel.Text = $"Tracking... ({DateTime.Now:HH:mm:ss})";
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Error: " + ex.Message;
        }
    }

    // Heat map effect: overlapping translucent red circles.
    // Where points cluster, the alpha stacks and the area looks "hot".
    private void AddHeatPoint(double lat, double lng)
    {
        map.MapElements.Add(new Circle
        {
            Center = new Location(lat, lng),
            Radius = Distance.FromMeters(40),
            StrokeColor = Colors.Transparent,
            FillColor = Color.FromRgba(1f, 0f, 0f, 0.25f)
        });
    }

    private async Task LoadHeatMap()
    {
        var all = await _db.GetAllAsync();
        foreach (var r in all)
            AddHeatPoint(r.Latitude, r.Longitude);

        if (all.Count > 0)
        {
            var last = all[^1];
            map.MoveToRegion(MapSpan.FromCenterAndRadius(
                new Location(last.Latitude, last.Longitude), Distance.FromMeters(500)));
        }
    }

    private async void OnClearClicked(object sender, EventArgs e)
    {
        await _db.ClearAsync();
        map.MapElements.Clear();
        statusLabel.Text = "Cleared";
    }
}
