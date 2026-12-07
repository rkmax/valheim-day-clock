# DayClock

A small day/night clock above the minimap, with how much real time is left until night (during the day) or until morning (at night). Know when to head home before the dark.

## Settings

`BepInEx/config/rkmax.DayClock.cfg`:

- `Show` (true): show the clock.
- `ShowCountdown` (true): show the time left until night or morning.
- `OffsetX`, `OffsetY` (0): move the clock if another mod covers it.

## Install

Only you need it, nothing on the server. Needs [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `DayClock-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/DayClock.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

## Build

```sh
dotnet build src/DayClock -c Release -p:Deploy=true   # close the game first
```

Valheim installed somewhere else: add `-p:ValheimDir=<path to Valheim>`. `scripts/package.sh` needs bash (Linux, macOS or WSL).

## More mods

Part of [NO fun mods](https://rkmax.github.io/valheim-no-fun-mods/), the index of my Valheim mods: each one removes something the game makes you suffer.

## Credits

Original mod: made from scratch, not based on or inspired by any other mod.
