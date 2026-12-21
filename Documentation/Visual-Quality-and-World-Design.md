# Visual Quality, Open-World Design and Mobile HUD Requirements

## Product intent

NEON FRONTIER should feel like a premium vehicle-driving game on Android: detailed, sharp vehicles, convincing road materials and a spacious connected world. The aim is high-definition presentation without visible blur, while maintaining stable performance across a range of supported devices.

**All phone gameplay is landscape-only.** The UI, camera framing, touch layout and safe areas must be designed for landscape left/right; portrait gameplay is not a supported mode. The driving experience should prioritize direct vehicle control and believable physics over decorative animation.

These are product requirements and acceptance criteria, not claims that the current greybox prototype already meets them.

## 1. High-definition vehicle presentation

### Hero vehicle standard
The player-controlled vehicle is the most visually important asset. It should have:
- Production-quality original geometry with clean silhouette and correct proportions.
- Detailed exterior and interior, glass, headlights, tail lights, wheels, tires, brakes, mirrors and trim.
- PBR material response with appropriate base-color, normal and metallic/roughness maps.
- UVs and texel density designed to avoid visible stretching or softness at chase-camera distance.
- Texture resolution selected by asset importance and target device memory, with higher budgets reserved for hero vehicles.
- Mipmaps, anisotropic filtering where useful, and Android texture compression settings validated visually.
- LODs for distant views, while keeping the near-camera hero model detailed.
- Reflection probes and controlled lighting to reveal shape without excessive realtime reflection cost.

### Anti-blur principles
- Do not use low-resolution source textures and expect upscaling to restore detail.
- Avoid globally lowering render scale as the default performance solution.
- Inspect mip selection and anisotropic filtering on long road surfaces.
- Compare supported compression formats on actual Android hardware.
- Tune anti-aliasing and render scale per quality tier.
- Use depth of field and motion blur sparingly; they must not make the vehicle or road unreadable.
- Evaluate screenshots and moving gameplay at the device's native resolution.

## 2. Open-world map and wide roads

The long-term map should be a large connected driving world, not a sequence of tiny isolated arenas. The first release should grow from a polished vertical slice through modular expansion.

### Road network
- Wide multi-lane highways with clearly marked lanes, shoulders and safe medians.
- Long scenic routes that support sustained high-speed driving.
- Interchanges, junctions, bridges, tunnels and overpasses where appropriate.
- Secondary roads connecting regional areas and settlements.
- Dirt roads and off-road tracks for off-road vehicle archetypes.
- Convincing road camber, elevation, curves, barriers, signs, lights and surface wear.

### Landscape
- Open plains, countryside, hills, valleys, roadside settlements and industrial/service areas.
- Distant landmarks and atmospheric perspective to communicate scale.
- Vegetation, rocks, buildings and roadside details placed with performance-aware density.
- Natural transitions between road, shoulder and terrain; avoid obvious floating props or abrupt terrain seams.

### Technical approach
- Build the first playable district as a quality benchmark.
- Expand using modular terrain/world tiles and additive scene streaming.
- Use LODs, culling, instancing and baked lighting strategically.
- Keep physics colliders simpler than visible meshes.
- Design streaming boundaries and fallback visibility to prevent missing terrain or sudden pop-in.
- Do not promise a specific map size until memory, streaming and performance budgets are proven.

## 3. Top-bar FPS meter

Provide a small FPS readout in the top information bar:
- Sample frame time over a rolling interval instead of showing a noisy per-frame value.
- Display a rounded FPS number, with optional frame-time details in a diagnostics panel.
- Allow the FPS display to be toggled in settings.
- Show it by default in development builds.
- Avoid expensive allocations or per-frame UI rebuilds.
- Do not treat average FPS as the only performance metric; record frame-time stability, 1% lows, memory and thermals during QA.

## 4. Adjustable and movable touch controls

The mobile HUD must support player customization:
- Dedicated **Edit Controls** mode, separate from driving mode.
- Drag buttons to reposition them.
- Resize buttons using an explicit size control or resize handles.
- Adjust button opacity.
- Reset to default layout.
- Save/load layout locally, with independent layouts per supported landscape aspect ratio if necessary.
- Keep landscape safe-area margins and minimum touch target sizes.
- Prevent controls from overlapping essential HUD information.
- Provide a visible exit/save action in edit mode.
- Keep all control customization available offline.

Initial configurable controls: left/right steering, throttle/drive, brake, reverse and handbrake. Future steering wheel, slider or analog joystick options may be evaluated after the button layout is stable.

## 5. Graphics options

Offer validated device quality profiles, for example Performance, Balanced and High. Settings can cover render scale, shadows, anti-aliasing, texture quality, terrain detail, effects and reflection quality. The high preset should prioritize visual fidelity; the performance preset should preserve readability and stable controls.

## 6. Acceptance criteria

A milestone is not complete until:
- Hero vehicle details remain clear in close-up and normal chase-camera gameplay.
- Road markings and surface textures remain readable at speed.
- No unintended blur is introduced by texture import, compression, filtering or render-scale settings.
- The world streams without unacceptable missing geometry or severe hitches on target devices.
- FPS meter reports a smoothed value and can be toggled.
- Players can enter control edit mode, move and resize buttons, adjust opacity, save, relaunch and recover the layout.
- Reset-to-default works.
- Controls remain usable across supported landscape aspect ratios and safe areas.
- Portrait orientation is excluded from the supported phone gameplay layouts.
- Performance is measured on actual Android devices; visual quality is not declared complete based only on Editor screenshots.

## Current prototype gap

The current scene builder creates primitive chassis/wheels and six fixed-position touch buttons. It does not yet contain production HD vehicle art, a large open world, an FPS top bar or draggable/resizable control editing. Landscape-only orientation and full driving-feel validation also remain to be implemented and tested.
