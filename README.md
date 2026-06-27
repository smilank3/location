# HeatMapApp — .NET MAUI Location Heat Map

Simple app that tracks your GPS location, saves each point to a local
SQLite database, and draws a heat map by overlaying translucent red circles
on the .NET MAUI Maps control. Where points cluster, the colour intensifies.

## Aplication Screenshots
![Heat map screen](screenshots/1.png)
![Heat map screen](screenshots/2.png)
![Heat map screen](screenshots/4.png)


## Prerequisites
- .NET 8 SDK with the MAUI workload:  `dotnet workload install maui`
- Visual Studio 2022 (Windows) with the **.NET MAUI** workload,
  or VS Code + .NET MAUI extension (Mac).
- An Android emulator/device, or iOS simulator/device (iOS build needs a Mac).

## REQUIRED: Google Maps API key (Android only)
1. Go to https://console.cloud.google.com/
2. Create a project, enable **Maps SDK for Android**.
3. Create an API key.
4. Open `Platforms/Android/AndroidManifest.xml` and replace
   `GOOGLE_MAPS_API_KEY` with your key.
   (iOS uses Apple Maps — no key needed.)

## Run
    dotnet build
    dotnet build -t:Run -f net8.0-android      # deploy to Android
Or just press Run in Visual Studio after selecting a device.

## How to use
- Tap **Start Tracking** → grant location permission.
- A point is captured every 5 seconds, saved to SQLite, and drawn as a heat dot.
- Tap **Stop Tracking** to pause. **Clear** wipes the database and the map.
- Points reload from the database the next time you open the app.

## Where to look
- `MainPage.xaml` / `.cs`  — the single screen + tracking/heat-map logic
- `Models/LocationRecord.cs` — the SQLite row
- `Data/LocationDatabase.cs` — the SQLite read/write wrapper
- `MauiProgram.cs` — `.UseMauiMaps()` enables the map

## Note on the heat map
.NET MAUI Maps has no native heat layer. This "extends" the control by
stacking semi-transparent `Circle` map elements (FillColor alpha 0.25).
Overlapping circles add up visually into hot zones. To make it graded by
density (green→red), bucket points by proximity and pick the colour from
the count in `AddHeatPoint`.
