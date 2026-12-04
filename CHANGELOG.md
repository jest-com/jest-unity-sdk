# Changelog

## [2.24.0] - 2026-12-04

### Added

- `JestSDK.Instance.Chat` (`Chat`) — the player's chat rooms in this game. `ListMyRooms()` returns a `ListMyRoomsResponse` whose `Rooms` each carry the `Room` id, `Name` and `HasUnread`, so a game can badge its own chat button. `OpenRoom(string room = null)` opens the platform's chat on one of those rooms, or on the game's own room when none is named, and resolves to an `OpenRoomResponse` whose `Opened` is `false` when the player is not in that room. Your server decides room membership; the SDK cannot change it. Editor mocks list one stand-in room (`private-mock-guild`).

## [2.23.0] - 2026-10-20

### Added

- `JestSDK.Instance.Haptics` (`Haptics`, beta) — device vibration. `Vibrate(int)` and `Vibrate(int[])` behave like `navigator.vibrate()` and also work on iPhone (iOS 18+), where a call made during a tap on the game canvas plays one native tick when the tap is released; the first call installs a tap layer, so its tap does not tick. Returns whether the request was accepted. The default editor mock reports `None` and rejects every request; `ScriptableMock` has a Haptics capability setting to exercise the other branches.
- `Haptics.GetCapability()` — returns a `HapticsCapability` (`None`, `Vibrate`, or `Tap`) describing which kind of haptics `Vibrate` produces on this device.

## [2.22.0] - 2026-10-15

### Added

- `JestSDK.Instance.GetEntrySource()` — returns an `EntrySource` describing how the player entered the current game session (`Type` of `explore`, `home`, `profile`, `chat`, `notification`, `jest_ad`, `external_ad`, `referral`, `direct`, or `unknown`), with type-specific fields such as `Campaign` for Jest Ads and `Utm` for external ads. Editor mocks return `direct`.

## [2.21.0] - 2026-10-05

### Changed

- `RichNotifications.Options.asset` now also accepts an `https://` URL (at most 2MB, no redirects) that the platform downloads once. A URL is treated as immutable: change the URL to change the image.

## [2.20.0] - 2026-10-01

### Added

- `RichNotifications.Options.asset` — a base64 data URL (png, jpeg, or webp, at most 2MB) to attach to a notification, moderated before delivery. Mutually exclusive with `assetReference` (and the deprecated `imageReference`); `ScheduleNotification` throws `ArgumentException` if both are set.

## [2.19.0] - 2026-09-23

### Added

- `Social.ShareImage(image, entryPayload)` — opens the platform's share sheet for an image, the same sheet the platform's own screenshot button shows. Omit `image` to have the platform capture the game's canvas or its registered screenshot provider. Returns a `Social.ShareImageResponse` whose `Canceled` flag is `true` when the sheet closed without sharing; this is not proof that nothing was posted, since a player who left the page mid-post also reports `true`.

## [2.18.0] - 2026-09-23

### Changed

- `RichNotifications.Options.notificationPriority` now defaults to `Severity.Medium` instead of `Severity.Low`, matching the priority the platform has always applied when none was specified.
- `RichNotifications.ScheduleNotification` now throws `ArgumentException` when `Options.identifier` is missing, matching the field's existing "Required" doc comment.

## [2.17.1] - 2026-09-23

### Fixed

- `RichNotifications.Options.scheduledInDays` doc comment incorrectly said 1-7; the platform now permits 0 to deliver later the same day (lands 10 minutes from now at the earliest). No behavior change — the SDK never enforced this range client-side.

## [2.17.0] - 2026-09-23

### Added

- `Internal.ReserveLoginMessageOptions.TargetGameSlug` (`string`) — optional slug of a public game the login link should log the user into, instead of the onboarding's flagship game. `ReserveLoginMessageAsync` can now also return `error: "invalid_target_game"` when the slug does not resolve to a public game.

## [2.16.0] - 2026-09-23

### Added

- `Payment.SubscriptionData.IntroOffer` (`Payment.IntroOfferData`, nullable) — discounted `Price` for the first `DurationPeriods` billing periods of a subscription. Non-null only when an intro offer is configured and the wallet has never subscribed to that product before; the standard `Price` applies automatically afterward.

## [2.15.0] - 2026-09-23

### Added

- `RegistrationOverlay.Options.Message` (`string`) — optional text the player's messaging app is pre-filled with, in place of the platform's default wording. Must contain `{{registrationCode}}` exactly once, with a space or punctuation around it. Kept under 140 characters once the code is filled in; past 60 characters, emoji and accented characters are dropped rather than splitting the message in two.

## [2.14.0] - 2026-09-22

### Deprecated

- `JestSDK.Instance.MarkFirstMilestone()` now does nothing. The platform no longer collects a first-milestone signal; the call is safe to remove.

## [2.13.1] - 2026-09-18

### Fixed

- `JestUtils.SpriteToDataUrl` / `TextureToDataUrl` / `EncodeTextureToPng` produced a vertically flipped PNG in WebGL builds, so referral share images set via `shareImage` appeared upside down in link previews. The encoder flipped the blit on graphics APIs whose UVs start at the bottom (OpenGL/WebGL); the blit-and-read-back path already preserves orientation on every API, so the compensation inverted the image. Editor playback on Metal/D3D was unaffected, which is why it only showed up in shipped builds.
- `JestUtils.EncodeTextureToPng` logged `Destroy may not be called from edit mode!` and leaked its temporary texture when called outside play mode (editor tooling, tests); it now uses `DestroyImmediate` there.

## [2.13.0] - 2026-09-15

### Changed

- `Payment.PurchaseData.estimatedRevenue` and `Payment.SubscriptionData.EstimatedRevenue` are no longer deprecated and no longer always `0`. They now report the approximate revenue in USD for the publisher (per purchase, or per billing period for subscriptions).

### Fixed

- `RichNotifications.Options.ctaText` doc comment incorrectly said 1-25 characters; the platform limit is 1-50 characters. No behavior change — the SDK never enforced this client-side.

## [2.12.0] - 2026-09-15

### Added

- `JestSDK.Instance.MarkFirstMilestone()` — reports that the player reached the game's first meaningful milestone (for example completing the tutorial or Level 1), which the platform records as the standardized `first_milestone` analytics event. Required for launch — see https://docs.jest.com/launch-checklist. Safe to call every time the milestone is reached; calls after the first in a session are no-ops.

## [2.11.0] - 2026-09-12

### Fixed

- `IBridgeMock.GetPurchaseResponse()` now takes the requested `sku` and echoes it back as `productSku` on the mocked purchase, instead of always returning a hardcoded SKU regardless of what was purchased. Affects `ScriptableMock`, `TestBridgeMock`, and `DebugBridgeMock`. Custom `IBridgeMock` implementations must update their `GetPurchaseResponse` signature to accept the SKU.

## [2.10.1] - 2026-08-24

### Fixed

- `Runtime/Scripts/Lifecycle.cs` shipped without its `.meta` file in 2.9.0 and 2.10.0. Unity cannot generate `.meta` files for immutable packages (git URL and tarball installs), so the script was never imported and any project using it failed to compile with `error CS0246: The type or namespace name 'Lifecycle' could not be found`. Upgrade from either version to pick up `JestSDK.Instance.Lifecycle`.

## [2.10.0] - 2026-08-20

### Added

- `Payment.PurchaseData.Sandbox` (`bool?`) — true when no money changed hands: a sandbox user made the purchase (priced at 0), or it came from the Developer Console simulator (which keeps the configured price). Null on real purchases.
- `Payment.SubscriptionData.Sandbox` (`bool?`) — true when no money can change hands: the player is a sandbox user, or the entry came from the Developer Console simulator. Null for real players.

## [2.9.0] - 2026-08-17

### Added

- `JestSDK.Instance.Lifecycle` (`Lifecycle`) — app visibility and platform exit events.
- `Lifecycle.OnHide` — fires when the game document changes from visible to hidden.
- `Lifecycle.OnShow` — fires when the game document changes from hidden to visible.
- `Lifecycle.OnExitRequested` — fires when the platform begins an exit flow for the game.

## [2.8.0] - 2026-07-21

### Added

- `Payment.SubscriptionData.TrialEligible` (`bool`) — true only when the offer has a free trial and the wallet has never subscribed to it before, so games can show a "Start free trial" call to action only when it applies.
- `Payment.ClaimRetentionOffer(subscriptionSku)` — applies the subscription's configured retention discount to the player's existing subscription instantly, with no checkout. Returns a `ClaimRetentionOfferResult` with `Result` ("success" or "error") and `Error` ("internal_error", "not_eligible", or "guest_not_allowed").
- `Payment.ClaimRetentionOfferResult` DTO.
- `Payment.SubscriptionData.RetentionOffer` (`RetentionOfferData`) — the retention discount the wallet can claim once via `ClaimRetentionOffer`, or null.
- `Payment.RetentionOfferData` DTO.
- `JS_claimRetentionOffer` in the JS bridge layer.
- `SubscriptionController.ClaimRetentionOffer(string)` sample method.

### Fixed

- `SdkVersion.Value` corrected from `2.6.0` to `2.8.0` to stay in sync with `package.json`.

## [2.7.0] - 2026-06-11

### Changed

- `Referrals.OpenDialogOptions.shareImage` now also accepts `image/gif`. Animated GIFs are hosted unmodified, so they stay animated in link previews.

## [2.6.0] - 2026-06-05

### Changed

- `JestSDK.Instance.Login()` now returns a `JestSDKTask` that completes when the player dismisses the login popup, or immediately when the player is already registered. It no longer throws `InvalidOperationException` for already-registered players. Fire-and-forget callers are unaffected.

### Added

- `Referrals.OpenDialogOptions.shareImage` (`string`) — optional base64 data URL used as the OG preview image on the referral landing page. Accepted MIME: `image/png`, `image/jpeg`, `image/webp`; the data URL must be at most 2 MB. When omitted, the game's static share image is used.
- `JestUtils.SpriteToDataUrl(Sprite)` / `JestUtils.TextureToDataUrl(Texture)` — encode a sprite or texture to a PNG base64 data URL (for image fields such as `shareImage`). Handles GPU-compressed and non-readable textures by rendering into an uncompressed copy first.

## [2.4.0] - 2026-05-27

### Added

- `Payment.SubscriptionData.EstimatedRevenue` (`decimal`) — approximate revenue in USD for the game publisher per billing period.

## [2.2.0] - 2026-05-21

### Added

- `Payment.CancelSubscription(subscriptionSku)` — opens the platform cancellation confirmation dialog for a subscription. Returns a `CancelSubscriptionResult` with `Result` ("success", "cancel", or "error") and `Error` ("internal_error", "not_found", "not_active", or "guest_not_allowed").
- `Payment.CancelSubscriptionResult` DTO.
- `JS_cancelSubscription` in the JS bridge layer.
- `PaymentController.CancelSubscription()` / `CancelSubscription(string)` sample methods.

## [2.1.0] - 2026-05-19

### Changed

- `RichNotifications.Options.identifier` is now optional (removed the Unity-side required check); the JS SDK enforces any platform policy on this field.
- `SdkVersion.Value` corrected from `1.7.0` to `2.1.0` to stay in sync with `package.json`.

## [2.0.0] - 2026-05-13

### Added

- `JestSDK.Instance.Social.GetPlayerAvatar(size = 1000)` — returns a CDN URL for the
  current player's avatar, routed through Cloudflare Image Resizing so the
  response is a Unity-decodable format (PNG/JPEG) rather than the raw WebP
  that lives in the bucket. Returns `null` when the player has no avatar.
  `size` accepts 64, 128, 256, 512, or 1000; intermediate values bucket down
  to the next supported size. Localhost URLs are passed through unwrapped
  (Cloudflare can't fetch them in dev). Mirrors the HTML5 SDK's
  `social.getProfile({ avatarSize })`.
- `JestSDK.Instance.Social.GetBotAvatar(username, size = 1000)` is now the
  public bot avatar helper.

### Changed

- WebGL loads `https://cdn.jest.com/sdk/latest/jestsdk.js` at runtime and
  delegates platform behavior to the JavaScript SDK.
- `RichNotifications.ScheduleNotification(...)` and
  `RichNotifications.UnscheduleNotification(...)` now perform local shape
  validation and return `JestSDKTask` for JavaScript bridge dispatch. Completion is not a
  server-side delivery or deletion acknowledgement.
- Notification validation in Unity is limited to C# shape checks; platform
  policy limits are enforced by the JavaScript SDK/server.

### Removed

- Root avatar helpers moved from `JestSDK.Instance.GetPlayerAvatar(...)` and
  `JestSDK.Instance.GetBotAvatar(...)` to `JestSDK.Instance.Social`.

## [1.8.1] - 2026-05-12

### Changed

- `JestSDK.Instance.GetBotAvatar()` URL path changed from
  `cdn.jest.com/avatar/bot/<N>.webp` to `cdn.jest.com/avatars/bot/<N>.webp`,
  aligning with player avatars (`cdn.jest.com/avatars/<uuid>.webp`) so both
  live under a single `/avatars/*` prefix. The platform-side migration must
  run before this SDK is shipped, or `GetBotAvatar()` will return URLs that 404.

## [1.8.0] - 2026-05-07

### Added

- `Payment.PurchaseData.price` (`decimal`) and `Payment.PurchaseData.currency`
  (`string`, ISO 4217) — populated from the platform's purchase response so
  games can display the amount paid in the original currency.
- `Payment.Product.currency` (`string`, ISO 4217) — alongside `price`, returned
  by `JestSDK.Instance.Payment.GetProducts()` so games can format prices correctly.
- `JestSDK.Instance.GetBotAvatar(username, size = 1000)` — returns a CDN URL for
  a deterministic bot avatar seeded by username. `size` accepts 64, 128, 256,
  512, or 1000; intermediate values bucket down to the next supported size. The
  hash is bit-compatible with the HTML5 SDK so the same username yields the same
  avatar across SDKs.
- `RichNotifications.BODY_CHAR_LIMIT` (2000) and `TITLE_CHAR_LIMIT` (200) public
  constants alongside the existing `CTA_CHAR_LIMIT`.

### Changed

- `RichNotifications.ScheduleNotification` now also throws `ArgumentException` when:
  - `body` exceeds 2000 characters.
  - `title` (when set) exceeds 200 characters.
  - `ctaText` limit raised from 25 to 50 characters (mirrors HTML5 SDK).
- `JestSDK.Instance.OpenPrivacyPolicy()`, `OpenTermsOfService()`, and
  `OpenCopyright()` doc-marked as internal. They remain callable but are not
  part of the supported public API surface (mirrors the HTML5 SDK).

## [1.7.0] - 2026-04-29

### Added

- Custom registration overlay.

## [1.6.0] - 2026-04-24

### Added

- `Player.username` and `Player.avatarUrl` properties — mirror the new fields
  returned by the platform's `getPlayer()` response.
- `PlayerInfo` DTO (returned from `Player.GetSigned()`) now carries `username`
  and `avatarUrl`.
- `RichNotifications.Options.title` — optional notification title.
- `RichNotifications.Options.assetReference` — preferred replacement for
  `imageReference` (now deprecated but still honored).
- `RichNotifications.Severity.Critical` — highest priority level.
- `JestSDK.Instance.RegistrationOverlay.Show(options)` — opens the platform
  registration overlay with game-rendered UI. Returns a `Handle` with
  `LoginButtonAction()`, `CloseButtonAction()`, and an `OnClose` event.
- `Internal.ValidateName(name)` — validates a player name against platform rules.
- `Internal.CaptureOnboardingEvent(eventName, properties)` — reports onboarding
  analytics events. Event-name constants live on `Internal.OnboardingEvents`.

### Changed

- `sdkVersion` sent on postMessage envelopes now tracks the package version
  dynamically (propagated via `JS_setSdkVersion` at init time).
- Version bumped from `1.5.2` to `1.6.0`. CHANGELOG reconciled with package.json.

### Deprecated

- `RichNotifications.Options.imageReference` — use `assetReference` instead.

## [1.2.0] - 2026-03-06

### Breaking Changes

- Remove `plainText` field from `RichNotifications.Options` (V2 notifications use `body` only)
- Remove `Critical` from `RichNotifications.Severity` enum (valid values: Low, Medium, High)
- Remove obsolete `image` and `data` property aliases from `RichNotifications.Options`
- `identifier` is now required when scheduling notifications
- `scheduledInDays` range reduced from 1-14 to 1-7

### Added

- Client-side validation for `ScheduleNotification` matching platform constraints:
  - `body` and `ctaText` are required
  - `ctaText` must be 1-25 characters
  - `identifier` is required
  - `scheduledInDays` must be 1-7
  - `scheduledAt` must be within 7 days

### Fixed

- Demo controller field mapping (body/plainText were swapped)

## [1.1.0] - 2026-02-25

- Update api support to include Navigation, Referrals, Legal Pages
- Update existing Player, Payment, and Notification api
- Restructure package for cleaner UPM distribution
- Add importable Demo Sample via Package Manager

## [1.0.0] - 2025-10-03

- Published initial version as Jest Unity SDK
