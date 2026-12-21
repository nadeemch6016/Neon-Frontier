# NEON FRONTIER

An original Android-first open-world 3D vehicle simulator. Built with Unity 6 LTS + URP.

> This repository is the starter source and prototype scripts. It is not yet a complete Unity project, tested APK, or finished open world.

## Prototype scope
- Rigidbody vehicle controller with four WheelColliders
- Keyboard/editor input and touch-button input interface
- Follow camera
- Basic checkpoint scoring
- Original fictional vehicle classes: Titan 4x4, Vex GT, Phantom Buggy, Solaris X

## Unity setup
1. Install Unity 6 LTS with **Android Build Support**, SDK, NDK and OpenJDK.
2. Create a new **3D (URP)** project named NeonFrontier.
3. Copy `Game/Assets/NeonFrontier` into the new project's `Assets` folder.
4. Create a vehicle root with a Rigidbody, chassis collider, four WheelColliders and four wheel visual transforms.
5. Add `VehicleInput` and `VehicleController` to the vehicle root; assign the four wheel colliders and visual transforms in the Inspector.
6. Add `VehicleChaseCamera` to the camera and assign the vehicle target.
7. Press Play and test using WASD / arrow keys and Space for handbrake.

## Important WheelCollider setup
- Put each WheelCollider at the corresponding wheel hub position.
- Set a sensible radius (for example 0.35 m) and suspension distance (for example 0.2 m).
- Ensure the chassis collider does not intersect the ground at spawn.
- Assign the vehicle Rigidbody to all four WheelColliders.
- Tune mass, center of mass, motor torque, braking and steering for your model.

## Mobile controls
Use Unity UI buttons with pointer down/up events calling `MobileVehicleInput.SetThrottle`, `SetBrake`, `SetLeft`, `SetRight` and `SetHandbrake`. Keep the input component on the vehicle root.

## Status
Initial source scaffold committed. Runtime behavior has **not** been tested in Unity or on an Android device yet. See [QA checklist](Documentation/QA-Checklist.md).

## Roadmap
1. Assemble and validate the first drivable vehicle.
2. Add touch UI and Android device testing.
3. Add garage and selectable original vehicles.
4. Build a streamed open-world environment.
5. Add checkpoints, traffic, weather, audio and optimization.

All vehicle names, tuning values, models, textures, sounds and environments should be original or properly licensed. Do not extract proprietary PUBG Mobile assets.
