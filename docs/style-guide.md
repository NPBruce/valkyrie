# Valkyrie 4 Style Guide

**Valkyrie 4** is built on a single structural design system with game-aware theme skins. Whether the user launches **Mansions of Madness 2e** (*1920s Miskatonic Archive*), **Descent: Journeys in the Dark 2e** (*Arcane Cobalt & Molten Rune*), or the pre-selection **Neutral** hub, every screen shares identical layout geometry, spacing, and widget ergonomics while feeling native to its tabletop world.

---

## 1. Visual Identity & Dual-Theme Philosophy

| Dimension | Neutral (`NoGameType`) | Mansions of Madness (`MoMGameType`) | Descent 2e (`D2EGameType`) |
| :--- | :--- | :--- | :--- |
| **Theme Name** | *Arkham Slate* | *1920s Miskatonic Archive* | *Arcane Cobalt & Molten Rune* |
| **Materials** | Matte slate & brushed brass | Dark walnut, bakelite, aged parchment, tarnished brass | Carved cobalt runestone, forged iron, molten ember |
| **Corner Geometry** | `Rounded` | `ArtDecoStepped` (stepped brass corners) | `Chamfered` (45° beveled stone + corner runes) |
| **Lighting & Mood** | Cool neutral vignette | Warm banker's-lamp library glow | Deep dungeon twilight with glowing ember cracks |
| **Signature Motifs** | Clean hairlines | Corner rivets, brass brackets, scale ticks, amber indicator lamps | Molten-amber energy bars, diamond rune knobs, cyan crystal toggles |

**Golden Rule**: Layout, widget dimensions, and control order **never** diverge between MoM and Descent. Only materials, color tokens, typography, and ornamental sprite frames change.

---

## 2. Color System (`UITheme`)

Defined in [UITheme.cs](file:///C:/Users/plbog/.gemini/antigravity/scratch/valkyrie-unity6/unity/Assets/Scripts/UI/UITheme.cs):

### Semantic Palette Tokens

| Token | Neutral | MoM | Descent | Usage |
| :--- | :--- | :--- | :--- | :--- |
| `BackdropEdge` | `#05060A` | `#090705` | `#050B14` | Outer vignette edge |
| `BackdropCenter` | `#131621` | `#241B13` | `#102845` | Radial glow behind panels |
| `Surface` | `rgba(14,17,25, 0.94)` | `rgba(21,16,12, 0.95)` | `rgba(12,26,43, 0.95)` | Recessed wells, disabled slots |
| `Elevated` | `rgba(20,24,35, 0.94)` | `rgba(30,23,18, 0.95)` | `rgba(19,38,62, 0.95)` | Fallback panel fill |
| `PrimaryInk` | `#EDE3CC` | `#EFE4CA` | `#EDF2F7` | Primary labels, button text, values |
| `MutedInk` | `#C4C8D4` | `#C9BDA6` | `#B0C9E0` | Field labels, secondary metadata |
| `Accent` | `#D4BD7E` | `#D4AE60` | `#F29F35` | Section headers, active tabs, highlights |
| `BorderDefault` | `rgba(165,176,196, 0.42)` | `rgba(196,158,88, 0.50)` | `rgba(56,139,206, 0.52)` | Inactive frames & swatches |
| `BorderActive` | `rgba(115,184,242, 0.85)` | `rgba(226,190,116, 0.90)` | `rgba(242,159,53, 0.90)` | Primary CTA, selected cards/swatches |
| `PositiveBg` / `PositiveInk` | `#1A4233` / `#80E0A8` | `#1E3B2C` / `#8AD4A6` | `#133D5E` / `#66D4FF` | Positive status, Quick Test, ON state |
| `DestructiveBg` / `DestructiveInk` | `#38141A` / `#F27570` | `#3D1716` / `#E88274` | `#3D161A` / `#F57B6E` | Back, Exit, restart warnings |

### Color Do / Don't
- **Do** tint bespoke 9-slice sprites (`panel_mom`, `panel_descent`, `btn_mom`, `btn_descent`) with `Color.white` (or a bright highlight like `MomPrimaryTint`).
- **Don't** tint bespoke 9-slice sprites with `UITheme.Current.Surface` or `Elevated` — multiplying painted dark textures by dark colors crushes border art to black.
- **Don't** use raw `Color.red`, `Color.green`, or `#FFFFFF` fills for UI chrome outside `UIScaler.highContrast`.

---

## 3. Typography & Hierarchy

### Font Families & Sizing (`UIScaler`)
- **Header Font**: `game.gameType.GetHeaderFont()` — used for banners, section headers, field labels, buttons, toggles, and sliders.
- **Body Font**: `game.gameType.GetFont()` — used for helper notes, dense descriptions, and scenario prose.
- **Scale Tokens**:
  - `UIScaler.GetLargeFont()` — Screen titles (`Valkyrie`)
  - `UIScaler.GetMediumFont()` — Main panel banners (`OPTIONS`, `ADVANCED OPTIONS`)
  - `UIScaler.GetSmallFont()` — Section headers, buttons, toggles, field labels, slider labels
  - `UIScaler.GetSmallerFont()` — Version tags, compact badges
- **Text Scale Presets**: `COMPACT`, `DEFAULT`, `LARGE` (controlled via the `Text Scale` slider in `AdvancedOptionsScreen`).

### Casing & Font Rules
- **Uppercase**: Panel banners, section headers, field labels, and toggle labels (`label.ToUpperInvariant()`).
- **Title / Sentence Case**: Button values (`English`, `1280 x 720`, `{None}`), ledger card titles, and helper notes (`Takes effect on restart`).
- **Descent Display Font Baseline**: Descent's header font sits high in its bounding box. `UIWidgets.ApplyHeaderFont()` applies a `-3.5f` px vertical nudge on main banners and `-2.5f` px on standard controls so text centers vertically inside stone frames.
- **Avoid `&` in Descent Display Font**: Descent's header font renders `&` as a ligature resembling `Ę`. Always use `/` instead (e.g., `Music / Effects`, `System / Accessibility`).

---

## 4. 9-Slice Sprites & Procedural Widget Assets

### Canvas PPU Rule (`m_ReferencePixelsPerUnit = 1`)
`Game.unity` sets `CanvasScaler.m_ReferencePixelsPerUnit = 1`. Every `Sprite.Create(...)` call for UI 9-slice and procedural widget sprites **must pass `pixelsPerUnit = 1f`**. Passing `100f` shrinks 9-slice borders by 100× and erases corner ornaments.

### Bespoke 9-Slice Assets (`unity/Assets/Resources/sprites/theme/`)
| Asset | Resolution | Border `(L, B, R, T)` | `pixelsPerUnitMultiplier` | Role |
| :--- | :--- | :--- | :--- | :--- |
| `bg_mom.jpg` / `bg_descent.jpg` | Fullscreen | — | — | Atmospheric menu backdrop (`AddScreenBackdrop()`) |
| `panel_mom.png` | `256×256` | `(46, 46, 46, 46)` | `0.90f` | MoM walnut + Art-Deco brass frame |
| `panel_descent.png` | `256×256` | `(56, 56, 56, 56)` | `0.90f` | Descent carved slate + molten rune frame |
| `btn_mom.png` | `256×96` | `(48, 28, 48, 28)` | `1.60f` | MoM walnut + brass button/well frame |
| `btn_descent.png` | `256×96` | `(52, 28, 52, 28)` | `1.60f` | Descent beveled stone button/well frame |

### Procedural Widget Assets (`UIWidgetSprites.cs`)
- **Slider Track** (`256×48`, border `(18, 0, 18, 0)`): MoM recessed walnut groove with brass tick marks; Descent chamfered stone groove.
- **Slider Fill** (`64×24`, border `(4, 4, 4, 4)`): MoM brushed-brass bar; Descent glowing molten-amber energy bar.
- **Slider Knob** (`96×96`): MoM round brushed-brass metallic knob; Descent diamond runic crystal with molten halo.
- **Toggle Indicator** (`72×72`): MoM brass-ringed warm amber lamp; Descent hexagonal cyan crystal.
- **Parchment Plaques** (`256×72`, border `(24, 24, 24, 24)`, `ppuMult = 1.40f`): Aged parchment with 4 brass rivets (`withRivets: true`) or L-shaped brass corner brackets (`withRivets: false`).

---

## 5. Component Library (`UIWidgets`)

Implemented in [UIWidgets.cs](file:///C:/Users/plbog/.gemini/antigravity/scratch/valkyrie-unity6/unity/Assets/Scripts/UI/Widgets/UIWidgets.cs) and showcased in [WidgetGalleryScreen.cs](file:///C:/Users/plbog/.gemini/antigravity/scratch/valkyrie-unity6/unity/Assets/Scripts/UI/Screens/WidgetGalleryScreen.cs):

| Widget | Signature | Anatomy & States |
| :--- | :--- | :--- |
| **Panel** | `UIWidgets.Panel(x, y, w, h, title)` | Ornate 9-slice frame (`0.90f` PPU mult). Optional `title` straddles the top border line at `y - 0.55f` (`h = 2.0u`). |
| **SectionHeader** | `UIWidgets.SectionHeader(x, y, w, h, text, isMainBanner)` | MoM: riveted parchment plaque with dark ink. Descent: carved slate banner with `Accent` ink (`PrimaryInk` on main banners). |
| **Button** | `UIWidgets.Button(x, y, w, h, text, onClick, style)` | `Primary` (active border glow), `Secondary` (default plaque), `Destructive` (crimson tint + `DestructiveInk`), `ActiveTab` (selected toggle/tab). |
| **Slider** | `UIWidgets.Slider(x, y, w, label, min, max, val, onChanged)` | `1.25u` uppercase label + `2.0u` framed `btn_*` box containing a `1.35u` track, fill bar, and `30×30` knob. Supports `wholeNumbers` for stepped presets (e.g. `Text Scale`). |
| **Toggle** | `UIWidgets.Toggle(x, y, w, label, isOn, onChanged)` | `1.9u` framed row, `MiddleLeft` uppercase label with `-44f` right clearance + best-fit scaling, clickable to flip `UIWidgetToggle.IsOn` and swap indicator sprite. Keep labels concise for single-line fit. |
| **LedgerCard** | `UIWidgets.LedgerCard(x, y, w, h, title, selected, onClick)` | Selectable scenario/item card. MoM: parchment with brass corner brackets + `✓`. Descent: carved stone + `BorderActive` frame. |
| **Stepper** | `UIWidgets.Stepper(x, y, w, h, label, value, onPrev, onNext)` | `1.25u` label above `◀` button, framed value well, and `▶` button. |

---

## 6. Layout System & Screen Archetypes

### Coordinate & Grid System (`UIWidgetGrid`)
Defined in [UIWidgetGrid.cs](file:///C:/Users/plbog/.gemini/antigravity/scratch/valkyrie-unity6/unity/Assets/Scripts/UI/Widgets/UIWidgetGrid.cs):
- **Screen Canvas**: `28.0u` height (`49.78u` width at 16:9 `1280×720`).
- **Safe Inner Frame**: `padX = 2.6u`, `frameTop = 1.65u`, `frameBottom = 1.55u` keeps all child widgets clear of corner ornaments.
- **Vertical Centering**: `grid.CenterContentAndFooter(contentHeight, footerHeight, footerGap)` centers the entire inner content + footer block mathematically between the top banner and bottom frame.
- **Footer Rule**: Place footer buttons **inside** the panel frame at `footerY`, with **equal widths** (e.g., `11.2u` each with `1.2u` gap on `OptionsScreen`; `9.2u` each with `2.4u` gap on `AdvancedOptionsScreen`).

### Screen Archetypes
1. **Centered Settings / Modal Panel** (`OptionsScreen`, `AdvancedOptionsScreen`, `WidgetGalleryScreen`):
   - `41.0u × 23.8u` centered panel over `AddScreenBackdrop()`, 2-column `UIWidgetGrid`, equal-width footer buttons.
2. **Sidebar Menu** (`MainMenuScreen`):
   - Full-bleed `GameBackground{TypeName}` + top `"Valkyrie"` title, left `17.2u` `UIWidgets.Panel` housing `Primary` CTA (`New game`), `Secondary` navigation buttons, and `Destructive` `Exit` button.
3. **Quest Editor Workspace** (`ToolsButton`, `EditorComponent`):
   - Left `21.0u` collapsible inspector dock (`«`/`»` or `Tab` to `2.2u`), `18.8u` inner column width, top `2.65u` action/quick-jump dock, blueprint grid table mat.

---

## 7. Interaction, Audio & Accessibility

- **Hover Feedback**: `UIElementHover` dims/brightens the active frame smoothly on pointer enter/exit (`SetBaseColor` must be kept in sync when applying `Color.white` frames).
- **Audio Feedback**: Volume sliders update config live; `Effects` slider triggers `PlayTestSound()` on `PointerUp`.
- **Auto-TTS**: Toggling `Auto-TTS` off immediately calls `TextToSpeech.Stop()`.
- **High Contrast (`UIScaler.highContrast`)**: Forces near-black surfaces and high-visibility yellow/gold borders for low-vision accessibility.

---

## 8. Migration Status & Visual Regression Gate

- **Migrated to `UIWidgets` / `UIWidgetGrid`**:
  - `WidgetGalleryScreen` (living component catalog)
  - `OptionsScreen` & `AdvancedOptionsScreen`
  - `MainMenuScreen` & `GameSelectionScreen`
  - `SaveSelectScreen`, `ContentSelectScreen`, & `QuestSelectionScreen`
  - `QuestEditSelection`, `EditorTools`, `EditorGraphWindow`, & `UIWindowSelectionList` modals
- **Verification Gate**:
  - EditMode unit tests: `unity/Assets/UnitTests/Editor/UIWidgetsTests.cs` (`939/939` passing).
  - Visual diff suite: `tools/visual_diff/visual_diff.py` (`27/27` baselines including `28_mom_widget_gallery.png` and `29_descent_widget_gallery.png`).
