# Vehicle Archetypes and Tuning

The canonical fictional tuning targets are stored in `Data/vehicles.json`. They are initial game-balance targets, not real-world specifications and not imported PUBG data.

## Unity profile workflow
1. Import `VehicleTuningProfile.cs` with the other vehicle scripts.
2. In the Project window choose **Create → Neon Frontier → Vehicle Tuning Profile**.
3. Create one profile per archetype and set drive mode, torque, braking, steering, downforce and centre-of-mass offset from `Data/vehicles.json`.
4. Assign the profile to the vehicle prefab/controller using `VehicleController.ApplyProfile(profile)` from the vehicle spawn/garage system.
5. Keep the Titan AWD in the current greybox bootstrap; the controller now supports front-, rear- and all-wheel drive.
6. Tune each archetype on asphalt and dirt. Do not treat the JSON values as final until measured against handling goals and physical device performance.

## Handling intent
- Titan 4x4: predictable low-speed steering, high ride height, stable AWD traction.
- Vex GT: road grip, quick turn-in, progressive high-speed steering reduction.
- Phantom Buggy: low mass, forgiving suspension travel, responsive dirt handling.
- Solaris X: high speed, stable steering at speed, stronger downforce and brakes.

## Important
The current procedural car is still a cube/cylinder greybox. The Blender generator exports original mesh blockouts only. Production models need authored interiors, UVs, PBR textures, proper wheel pivots, colliders, LODs, and licensed/original audio.
