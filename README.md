# Wallpaper-Engine-Steam-FREE v2.8.44 — C# .NET 8 Desktop Profile Suite

**Wallpaper-Engine-Steam-FREE** (`v2.8.44`) organizes multi-monitor 4K animated scene profiles, automatic fullscreen GPU pause rules, and RGB peripheral synchronization for Razer Chroma and Corsair iCUE.
<img width="800" height="250" alt="images1" src="https://github.com/user-attachments/assets/07da7eb9-24f6-472a-8cb7-d94d1bd909b3" />

## Multi-Monitor 4K Scenes and Fullscreen GPU Limiter

Keep animated wallpapers smooth on desktop while cutting background GPU usage during fullscreen games or battery power.

- **Per-Display Mapping**: Independent scene playlists and aspect scaling across mixed-DPI monitors.
- **Auto-Pause & FPS Cap**: Drops background rendering to `0` FPS when fullscreen apps hold focus.
- **Audio-Reactive RGB Sync**: Maps equalizer frequency bands cleanly to Chroma and iCUE lighting zones.

<img width="1280" height="720" alt="images2" src="https://github.com/user-attachments/assets/f86995ed-49c4-4d2e-8708-815a400133fd" />
<img width="736" height="414" alt="images3" src="https://github.com/user-attachments/assets/353a5fed-6aae-4df5-939f-bcb3d54fe3bb" />
<img width="1920" height="1080" alt="images4" src="https://github.com/user-attachments/assets/e83dfac4-6f2d-4bfa-8f54-d2618bb214c4" />

## C# .NET 8 Display Configuration Helper

Run the bundled .NET 8 utility (`files/`) to emit validated multi-monitor JSON presets.
<img width="1500" height="844" alt="images5" src="https://github.com/user-attachments/assets/b98b348a-fa0d-4f21-846b-127a941fe8c1" />
<img width="565" height="353" alt="images6" src="https://github.com/user-attachments/assets/c15a6bd4-f70c-4cd2-bdb1-695fbdb5e865" />
<img width="739" height="415" alt="images7" src="https://github.com/user-attachments/assets/0d784970-0372-4455-af6f-fe63b55cc3f0" />

### Build & Run

```bash
dotnet run --project WallpaperEngineKit.csproj -- --fps 30 --pause-fullscreen true
```

<img width="800" height="250" alt="images8" src="https://github.com/user-attachments/assets/1015bd38-9a99-4a27-a41f-0ef9254b7e76" />
