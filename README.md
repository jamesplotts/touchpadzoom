# Touchpad Zoom

[![License: MITNC-1.0](https://img.shields.io/badge/License-MITNC--1.0-red.svg)](https://github.com/the-shop/mitnc/blob/main/LICENSE)

**Download:** [railroadermods.com/mod/touchpadzoom](https://railroadermods.com/mod/touchpadzoom) (virus-scanned releases), or install and keep it updated with the [Switchyard mod manager](https://github.com/jamesplotts/switchyard).

Hold **Ctrl+Shift** and move the mouse up or down to zoom in Railroader — made for laptops, touchpads, and remote-streaming setups without a scroll wheel.

![Touchpad Zoom settings under Preferences > Input](docs/preferences.jpg)

## What it does

- Hold **Ctrl+Shift** and move the mouse **up** to zoom in, **down** to zoom out (without Alt, so remote-streaming combos like Moonlight's Ctrl+Alt+Shift aren't affected).
- Works everywhere zoom is used in Railroader:
  - Tracking (strategy) camera distance
  - First-person and dispatcher camera FOV
  - Fly camera FOV
  - Map window (anchored to the point under the cursor when you press Ctrl+Shift)
- Configure or disable it anytime under **Preferences > Input** (both from the main menu and in game):
  - **Ctrl+Shift Mouse Zoom** (on/off)
  - **Zoom Speed** (`0.2x` – `3.0x`)
  - **Invert Zoom** (on/off)
- Settings are stored in `TouchpadZoom.json` inside the mod folder.

## Install

1. In Railroader, turn on **Preferences > Features > Experimental > Allow DLL Mods**, then restart the game.
2. Install `TouchpadZoom_<version>.zip` with [Switchyard](https://github.com/jamesplotts/switchyard) or unzip it into `Documents\Railroader\Mods\`.
3. On the main menu, open **Mods** and enable **Touchpad Zoom**.

## Build

```sh
cp Paths.user.example Paths.user   # set GameDir for your machine
dotnet build TouchpadZoom/TouchpadZoom.csproj -c Release
```

The release zip is written to `bin/TouchpadZoom_<version>.zip`.

## Changelog

### 0.1.0 (2026-12-28)
- Initial release: Ctrl+Shift + mouse vertical axis zooms all cameras and the map, with Enable, Speed, and Invert controls under **Preferences > Input**.

## License

MIT + NO CLAUDE License (MITNC-1.0); see `LICENSE`.
