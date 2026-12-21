# Prototype QA checklist

Do not mark an item passed until it has been executed in Unity or on a device.

## Editor
- [ ] Unity 6 LTS project opens without compile errors.
- [ ] Vehicle Rigidbody starts above the ground and chassis does not intersect the road.
- [ ] Four WheelColliders are assigned and make contact with the ground.
- [ ] W / Up accelerates.
- [ ] S / Down brakes; reverse behavior is intentionally not implemented yet.
- [ ] A/D or arrows steer.
- [ ] Space applies rear handbrake.
- [ ] Camera follows smoothly and remains above the ground.
- [ ] Checkpoint awards points once per pass.

## Android
- [ ] Touch buttons work with pointer down/up.
- [ ] Landscape orientation and safe areas are correct.
- [ ] No sustained overheating or unacceptable frame drops on target devices.
- [ ] APK installs and launches on a physical Android phone.

## Known prototype limitations
- Rear-wheel drive only in this initial controller.
- Reverse gear logic, steering curves, anti-roll, differential behavior and tire friction tuning remain to be added.
- Camera collision avoidance is not included.
- No 3D vehicle models, environment, traffic, weather or UI assets are included.
- This source has not yet been compiled or runtime-tested in Unity.
