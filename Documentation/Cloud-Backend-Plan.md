# Cloud Backend Plan — Superseded

## Decision

The previous hybrid-cloud backend proposal is **superseded** by the approved offline-first architecture in [Architecture.md](Architecture.md).

NEON FRONTIER does not require PlayFab, Supabase, Cloudflare, a hosted player database, online identity or dedicated multiplayer servers for its initial single-player release.

## What replaces the old plan

- Local device storage is the primary source of player progress.
- All core gameplay, levels, missions, vehicles and unlock progression must work offline.
- Optional Google cloud backup may be added after the local save system is complete and tested.
- Optional achievements or leaderboards may be evaluated separately; they must never gate core gameplay.

## Important implementation condition

Do not integrate a cloud save API based on assumptions about legacy Google Play Games features. Before implementation, verify the currently supported Google Play Games Services APIs, Unity SDK, Android requirements, quotas/limits and policy. Keep the provider behind an interface so the game remains functional with a no-op cloud provider.

See [Local Progress and Optional Cloud Save](Local-Progress-and-Cloud-Save.md) for the current persistence specification and [Architecture.md](Architecture.md) for the approved system design.
