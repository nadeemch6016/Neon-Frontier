# Art Pipeline — High-Definition Vehicles and Open-World Environment

## Visual direction
NEON FRONTIER targets a realistic, high-definition driving presentation on Android. The target is crisp, detailed imagery rather than deliberately low-resolution or blurry visuals. Final quality must be balanced against device GPU, memory, thermal and battery limits using selectable quality profiles.

## Vehicle art pipeline
The repository includes an original Blender Python generator at `Tools/Blender/build_vehicle_blockouts.py`. It creates four distinct, deliberately simple original mesh blockouts and exports FBX files:
- Titan 4x4 — tall off-road SUV proportions and protective trim.
- Vex GT — low sports coupe proportions.
- Phantom Buggy — compact open roll-cage off-roader.
- Solaris X — low, wide supercar proportions.

These are greybox/proportion assets only. They are not HD production vehicles. Each final vehicle should receive:
- A clean, optimized production mesh with correct silhouette, wheelbase, proportions and separate wheel assemblies.
- Detailed original PBR materials: base color, normal, metallic and roughness/smoothness maps as appropriate.
- High-quality, platform-appropriate texture sets. Keep texture texel density consistent and avoid stretching or blurry UVs.
- Clear glass, lamps, trim, tires, brakes, interior and readable material separation.
- LOD0/LOD1/LOD2 (and further where useful), with tested transitions and simplified distant geometry.
- Correct pivots, colliders, wheel visuals, suspension travel and scale (Unity 1 unit = 1 metre).
- Original or properly licensed art, logos, sounds and materials. No PUBG game files, meshes, textures, names or proprietary data.

### Texture sharpness standards
- Choose texture resolution based on visible screen size and asset importance; hero vehicles deserve higher texture budgets than distant props.
- Use mipmaps for 3D textures and inspect mip transitions at real gameplay camera distances.
- Enable anisotropic filtering for road surfaces and textures viewed at grazing angles.
- Use suitable texture compression and platform overrides; verify that compression does not visibly destroy important details.
- Avoid excessive global render-scale reduction. Expose render scale as a graphics option only within tested device tiers.
- Inspect the actual Android device output, not only high-resolution editor screenshots.

## Open-world design
Build toward a large, connected open-world driving map. Do not pretend the first greybox loop is already an open world. Develop it in expandable streamed world tiles or additive scenes.

### Road and landscape requirements
- Wide, readable multi-lane highways with shoulders, lane markings, medians and safe junction design.
- Long uninterrupted scenic driving routes, connected regional roads and narrower secondary roads.
- Dedicated off-road routes, dirt tracks, slopes and terrain transitions.
- Distinct regions such as countryside, hills, open plains, roadside settlements, industrial edges and service areas.
- Convincing road elevation, bends, bridges, intersections, signage, guardrails, lighting and road surface variation.
- Terrain horizons, distant landmarks and atmospheric depth to make the world feel expansive.
- Safe road boundaries and collision treatment so players do not encounter obvious invisible walls along intended routes.

### World streaming and performance
- Start with a polished vertical-slice district, then expand by modular terrain/world chunks.
- Stream distant and nearby content using additive scenes or an appropriate world-streaming solution.
- Use LODs, occlusion culling where useful, GPU instancing for repeated vegetation/props and baked lighting for static environment elements.
- Use terrain detail density and shadow distance by quality tier.
- Keep collision meshes simpler than render meshes; avoid excessive active rigidbodies.
- Profile memory, CPU, GPU, loading hitches and thermals on target Android devices before scaling map density.

## Quality validation
- Review vehicles at close, chase-camera and distant gameplay views.
- Check texture sharpness on the target phone at native display resolution.
- Inspect road markings, signs and terrain at speed.
- Test LOD transitions, mipmaps, shadow quality and texture compression.
- Measure frame pacing and thermal behavior on low-, mid- and high-tier target devices.
- Record the quality tier and device for every visual-performance comparison.

## Blender blockout generator
1. Install Blender 4.x or later.
2. Clone this repository.
3. From the repository root, run:
   `blender --background --python Tools/Blender/build_vehicle_blockouts.py`
4. FBX exports appear in `Game/Assets/NeonFrontier/Art/Exports/`.
5. Import into Unity and validate scale, pivots, normals, wheels and colliders.
