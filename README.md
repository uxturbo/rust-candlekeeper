# CandleKeeper

Prevents placed candle sets from burning down in Rust.

CandleKeeper automatically protects both small and large candle sets. Players can still freely turn candles on and off as usual.

## Features

- Supports Small Candle Set
- Supports Large Candle Set
- Prevents candles from burning out
- No permissions required
- No chat commands
- Fully compatible with manual player interaction
- Compatible with the Lights On plugin

## Compatibility

CandleKeeper is designed to work alongside the Lights On plugin.

Lights On handles automatic day/night switching while CandleKeeper ensures candles never burn down.

Lights On:
https://codefling.com/plugins/lights-on

## Installation

1. Upload `CandleKeeper.cs` to your plugins folder.
2. Reload the plugin.

### Oxide Commands

```text
o.reload CandleKeeper
```

### Carbon Commands

```text
c.reload CandleKeeper
```

## Recommended Setup

For automatic candle control based on the in-game time, install the Lights On plugin.

### Lights On Commands

Refresh all candle states immediately:

```text
/lights check candle
```

Refresh all supported light sources:

```text
/lo check
```

These commands are useful after changing Lights On settings or when testing day/night transitions.

## Notes

CandleKeeper intentionally focuses on a single responsibility:

- Keep candles alive forever.

Automatic scheduling, sunrise/sunset handling, and light management are delegated to Lights On, which is already widely used across the Rust server community.

## Author

**uxturbo**