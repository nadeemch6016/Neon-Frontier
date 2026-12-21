# Art Pipeline — Vehicle Blockouts and World Pass

## Vehicle art blockouts
The repository includes an original Blender Python generator at `Tools/Blender/build_vehicle_blockouts.py`. It creates four distinct, deliberately simple original mesh blockouts and exports FBX files:
- Titan 4x4 — tall off-road SUV proportions and protective trim.
- Vex GT — low sports coupe proportions.
- Phantom Buggy — compact open roll-cage off-roader.
- Solaris X — low, wide supercar proportions.

These are greybox/proportion assets for scale and camera work, not production-ready realistic vehicle models. Replace or refine them with original licensed art before release. No PUBG game files, meshes, textures, names, or proprietary data are used.

### Run generator
1. Install Blender 4.x or later.
2. Clone this repository.
3. From the repository root, run:
   `blender --background --python Tools/Blender/build_vehicle_blockouts.py`
4. FBX exports appear in `Game/Assets/NeonFrontier/Art/Exports/`.
5. In Unity, select each FBX and set scale/orientation consistently; create a prefab with a Rigidbody, chassis collider, four WheelColliders, wheel visual transforms, and the appropriate vehicle tuning profile.
6. Inspect normals, pivots, wheel alignment and collider dimensions in Unity before driving tests.

## World art pass
Build the first driving region as a 1–2 km² modular test district, not a full open world yet:
- Main asphalt test loop with wide shoulders and safe runoff.
- Secondary dirt/off-road route for the Titan and Phantom.
- Low-poly hills as distant silhouettes; use terrain chunks around the active driving area.
- Modular roadside barriers, lamps, signs, rocks and sparse buildings.
- Baked lighting for static props; realtime shadows only near the player.
- LOD groups for buildings and props; GPU instancing for repeated vegetation.
- Occlusion culling in dense districts; additive scene streaming for separate world chunks.

## Quality targets
- Keep vehicle silhouettes and wheelbase distinct by archetype.
- Maintain consistent real-world scale (Unity 1 unit = 1 metre).
- Use original textures, logos, audio and environment art or assets with documented redistribution rights.
- Profile on a low/mid-range Android device before increasing material complexity, shadow distance, post-processing or terrain density.
