# Driving Experience and Vehicle Physics Specification

## Goal

Deliver a direct, satisfying mobile vehicle-driving experience with the broad control feel and immediacy players recognize from PUBG Mobile vehicle driving. This is a reference for experience quality only. NEON FRONTIER must use its own vehicle designs, physics implementation, tuning, audio, map, UI and effects. Do not copy PUBG Mobile source code, assets, proprietary data, map layouts or exact vehicle parameters.

## 1. Phone orientation and camera

- Lock phone gameplay to landscape left and landscape right.
- Portrait gameplay is not supported. Menus, garage and driving HUD must be authored for landscape rather than rotated from portrait.
- Use a third-person chase camera as the default, with a stable follow distance and clear view of the road.
- Camera response should communicate speed and direction without excessive lag, shake, forced cinematic movement or distracting transitions.
- Keep vehicle and road readable. Avoid heavy motion blur and depth-of-field effects.

## 2. Driving controls

Default two-thumb layout:
- Left side: steering left/right (buttons initially; optional analog steering can be evaluated later).
- Right side: throttle/accelerate and brake.
- Reverse and handbrake are separate configurable actions.
- Support hold behavior for throttle/brake and predictable steering return/centering.
- Control layout must later support move, resize, opacity, save, reset and landscape safe-area handling.

Inputs must be frame-rate independent and passed into the physics step safely. UI press/release must not leave throttle or brake stuck after focus loss, app pause or pointer cancellation.

## 3. Physics model

Use Unity Rigidbody + WheelCollider as the initial implementation baseline, with a vehicle abstraction that allows future tire/drivetrain improvements.

### Required behavior
- Acceleration depends on engine torque, gearing, drivetrain, wheel radius, vehicle mass and traction.
- Braking applies wheel braking torque; handbrake can bias rear braking and cause controlled rear slip.
- Steering response varies with speed and vehicle archetype; avoid full steering lock at high speed.
- Suspension responds to vehicle mass, spring rate, damping, travel and terrain.
- Tire grip uses forward and sideways friction curves; grip changes with surface material and load.
- Weight transfer emerges from mass, center of mass, acceleration, braking and cornering forces.
- Collisions use physical colliders and Rigidbody response; no scripted teleporting or fake impact animation.
- Vehicle recovery/reset is an explicit gameplay action, not an automatic hidden animation.

### Surface response
Create data-driven surface profiles at minimum for asphalt, dirt and grass:
- Longitudinal grip / braking response.
- Lateral grip / cornering response.
- Optional rolling resistance and audio surface identity.
- Consistent transition when wheels cross between surfaces.

### Archetype tuning
- Titan 4x4: stable, heavier feel, AWD traction and compliant off-road suspension.
- Vex GT: road-focused RWD balance, responsive steering and controlled oversteer envelope.
- Phantom Buggy: light mass, long-travel suspension, loose-surface agility and reduced high-speed stability.
- Solaris X: low center of mass, high grip, strong acceleration and high-speed steering sensitivity.

These are qualitative targets. Numeric values must be tuned through repeatable tests; do not treat placeholder JSON values as measured real-world specifications.

## 4. No unnecessary animation

The game is a driving simulator first:
- Do not add unnecessary player-character animations, cinematic cutscenes, decorative emotes or scripted vehicle movement.
- Wheels rotate from wheel RPM; steering visuals follow wheel steer angle; suspension visuals follow suspension travel.
- Vehicle body movement should be the result of simulated forces and suspension, not canned rocking animations.
- Keep functional feedback such as brake lights, indicators and gear/reverse lights where useful; these are vehicle systems, not decorative character animation.

## 5. Validation route and acceptance criteria

Use one repeatable test route containing straight asphalt, tight and broad turns, braking zone, bumps, dirt and grass.

A physics milestone is accepted only when:
- Throttle, brake, reverse and steering remain responsive and predictable.
- Vehicle accelerates, brakes and corners with a believable sense of mass.
- Suspension reacts to bumps without excessive bouncing or clipping.
- Tire grip differs clearly between asphalt, dirt and grass.
- Handbrake produces controlled behavior rather than an arbitrary spin.
- The four archetypes feel meaningfully different.
- Camera remains readable at low and high speeds.
- Touch input works in landscape on supported aspect ratios and safely handles pointer release/app pause.
- No vehicle movement is faked by directly setting the transform during normal driving.

Record speed, acceleration, braking distance, lap/route time, frame time and device profile during tuning. Tune against target Android devices, not Editor performance alone.

## Current status

The existing repository contains an early Rigidbody/WheelCollider-oriented vehicle controller and a greybox scene bootstrap. It is not yet a verified PUBG-like driving implementation. Detailed tuning, surface profiles, landscape orientation settings, camera validation and physical-device testing remain development tasks.
