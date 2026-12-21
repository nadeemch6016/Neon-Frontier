# First Drivable Scene — Quick Setup

1. Create a Unity 6 LTS 3D URP project.
2. Copy `Game/Assets/NeonFrontier` into `Assets/`.
3. Open an empty scene and add an empty GameObject.
4. Add `PrototypeSceneBootstrap`.
5. Press Play. A test road, Titan 4x4 greybox, camera and mobile controls are generated.

The car uses rear-wheel drive torque for this initial handling prototype, front-wheel steering, four WheelColliders, and a Rigidbody. Reverse applies negative motor torque. This is a greybox physics milestone; do not treat its tuning as final vehicle performance.

See [Android First Drive Test](Android-First-Drive-Test.md) for device-build steps and the QA checklist.
