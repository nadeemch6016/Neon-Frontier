# Cloud Backend Plan

## Selected backend
PlayFab is the selected backend candidate for NEON FRONTIER player identity, player data, inventory/progression, leaderboards and server-side validation. This repository does not yet contain configured PlayFab credentials, a PlayFab title ID, a deployed cloud function or a verified SDK integration.

## Initial service scope
1. **Identity:** anonymous/guest entry where supported, then account linking to a durable platform identity. Define recovery and account-switching UX before release.
2. **Player profile:** non-sensitive display profile and schema version.
3. **Progression:** unlocked vehicles, mission completion and progression flags.
4. **Garage:** authoritative vehicle ownership and selected vehicle. Client tuning may contain local presentation settings; server validates unlocks and competitive restrictions.
5. **Leaderboards:** submit only validated results; do not trust client-reported currency or rewards.
6. **Server functions:** privileged reward grants, mission completion validation and future matchmaking/session orchestration.

## Data ownership
| Data | Offline/local | Cloud authority |
|---|---|---|
| Input, camera, moment-to-moment physics | Yes | No |
| Graphics and control preferences | Yes | Optional backup |
| Local practice results | Yes | Optional sync |
| Account identity and linked providers | Cached identity only | Yes |
| Vehicle ownership/unlocks | Read-only cache | Yes |
| Currency and purchases | Display cache only | Yes |
| Mission reward grants | Provisional display only | Yes |
| Competitive leaderboard result | Pending submission only | Validated service/server |

## Sync model
- Maintain a local schema-versioned snapshot.
- Queue only safe, idempotent operations with unique operation IDs.
- Never use client wall-clock time as proof of mission completion or purchase.
- On reconnect: authenticate → fetch server version → submit queued operations → reconcile response → persist new snapshot.
- If local and cloud state conflict, server wins for currency, entitlements, purchases and competitive rewards. Use explicit merge rules for preferences and non-competitive progress; never silently overwrite.
- Retry transient network errors with exponential backoff and jitter. Stop retrying on authentication/authorization failures until the user signs in again.

## Security
- Do not commit title secrets, admin credentials, API secrets, signing keys or access tokens.
- Client builds may contain only credentials explicitly designed for public client use by the provider.
- Privileged mutations run server-side.
- Validate ownership, mission eligibility, reward amount and request idempotency on the server.
- Rate-limit sensitive operations and monitor suspicious reward patterns.
- Provide account deletion and data-retention workflows before public release.

## Integration sequence
1. Create a PlayFab development title in the project owner's account.
2. Confirm current Unity SDK and Android support from official PlayFab documentation before pinning a package version.
3. Add SDK via Unity Package Manager or the vendor's supported installation process; record exact version in the Unity project manifest.
4. Implement interfaces under Scripts/Services/Contracts and a local mock first.
5. Add PlayFab adapter behind compile-time/project configuration; keep gameplay independent of SDK types.
6. Configure development environment without committing secrets.
7. Test guest identity, account linking, offline start, interrupted sync, duplicate operation, account switching and authoritative reward validation.
8. Create production environment only after privacy, security and operational reviews.

## Cost and operations
Start with a development environment and low-volume testing. Before public launch, estimate monthly active users, API volume, cloud function execution, leaderboard usage, telemetry and support requirements. Reassess vendor pricing and service limits using current official terms; do not assume free-tier capacity or fixed pricing.
