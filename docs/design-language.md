# Valkyrie Design Language

Valkyrie uses a **single structural design system** with **game-aware theme skins** so both **Mansions of Madness 2e** and **Descent: Journeys in the Dark 2e** share identical ergonomics, spacing, and visual grammar while immediately belonging to their respective tabletop worlds.

---

## 1. Core Principles
1. **Shared Geometry & Grammar**: Both games use the exact same 9-sliced `12px` rounded corners, subtle top-lit vertical gradient, drop shadows (`rgba(0,0,0,0.35)`), pill scrollbars (`0.42u`), and `18.8u` inspector grid.
2. **Only Interactive or Grouped Elements Get Boxes**: Static field labels and section titles use `Color.clear` (never wrap plain text labels in bordered rectangles).
3. **Atmospheric Backdrops**: Full-screen menus (`Options`, `Advanced Options`, `Content Select`, `Scenario Browser`) render over a game-tinted radial vignette backdrop (`UIThemeSprites.AddScreenBackdrop()`), never a flat `#000000` void.
4. **No Raw Primary Colors**: Outside High-Contrast accessibility mode, never use pure `#FF0000`, `#00FF00`, or `#FFFFFF` fills for UI chrome.

---

## 2. Game-Specific Skins (`UITheme`)

| Token | Neutral (`NoGameType`) | Mansions of Madness (`MoMGameType`) — *Arkham Brass & Obsidian* | Descent (`D2EGameType`) — *Terrinoth Iron & Ember* |
| :--- | :--- | :--- | :--- |
| **Backdrop Glow** | `#06070B` → `#131621` | `#090705` → `#241B13` *(1920s banker's-lamp walnut)* | `#050B14` → `#102845` *(carved arcane cobalt)* |
| **Surface (Panel)** | `rgba(14,17,25, 0.94)` | `rgba(21,16,12, 0.95)` *(dark walnut / bakelite)* | `rgba(12,26,43, 0.95)` *(deep runestone)* |
| **Elevated Control** | `rgba(20,24,35, 0.94)` | `rgba(30,23,18, 0.95)` | `rgba(19,38,62, 0.95)` |
| **Primary Ink** | `#EDE3CC` | `#EFE4CA` *(index-card ivory)* | `#EDF2F7` *(crisp runic ivory)* |
| **Muted Ink** | `#C4C8D4` | `#C9BDA6` *(aged sepia)* | `#B0C9E0` |
| **Accent (Headers)** | `#D4BD7E` | `#D4AE60` *(tarnished brass plaque)* | `#F29F35` *(molten rune-amber)* |
| **Border Hairline** | `rgba(165,176,196, 0.42)` | `rgba(196,158,88, 0.50)` *(double-line Art-Deco brass)* | `rgba(56,139,206, 0.52)` *(45° chamfered cobalt stone)* |
| **Positive / Active** | `#1A4233` / `#80E0A8` | `#1E3B2C` / `#8AD4A6` *(banker's-glass green)* | `#133D5E` / `#66D4FF` *(arcane cerulean)* |
| **Destructive / Back** | `#38141A` / `#F27570` | `#3D1716` / `#E88274` *(wax-seal crimson)* | `#3D161A` / `#F57B6E` *(ember crimson)* |

---

## 3. Component & Layout Standards
- **Inspector Grid (`EditorComponent`)**:
  - Left dock width: `21.0u` (`0..21`), collapsible to `2.2u` via `«` / `»` or `Tab`.
  - Inner content columns: `0.6u` left margin, `18.8u` usable width (`0.6..19.4`), `0.3–0.6u` row spacing.
  - Section headers: uppercase `<b>TITLE</b>` in `UITheme.Current.Accent` + `0.06u` divider hairline.
- **Top Editor Dock (`ToolsButton`)**:
  - Anchored right of `21.2u`, `2.65u` tall dark-glass header housing global actions (`?`, `Save`, `Save & Test`, `Quick Test`, `Graph`, `Tools`, `Components`) and 1-click category quick-jump pills (`Quest`, `Tile`, `Token`, `Event`, `Spawn`, `Puzzle`/`Door`, `Item`).
- **Accessibility**:
  - `UIScaler.highContrast` overrides dark surfaces to near-black and borders to high-visibility gold/yellow (`#FFEB3B`).
  - `UIScaler.textScale` (`COMPACT`, `DEFAULT`, `LARGE`) scales UI typography cleanly without clipping.
