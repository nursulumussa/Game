# Assignment 14-15 - Release Sprint

The original Level1, Level2, Level3, EnemyTrial and victory flow remain in this project.
No authored scene geometry is replaced. Version 1.3 / Android code 4 retains the original
application ID `com.DefaultCompany.urp_2d` and the existing version-1 JSON save format.

## Advertising and privacy

The official Google Mobile Ads Unity package is pinned to 11.5.0 via the OpenUPM registry.
Version 11.7.0 could not resolve its external dependency manager in this Unity installation;
11.5.0 uses the available Google external dependency manager 1.2.187.
Only Google's Android sample app and ad unit identifiers are configured:

- App: `ca-app-pub-3940256099942544~3347511713`.
- Banner: `ca-app-pub-3940256099942544/6300978111`, menus only.
- Interstitial: `ca-app-pub-3940256099942544/1033173712`, level transitions only,
  with a minimum 180-second real-time interval, including a startup wait.
- Rewarded: `ca-app-pub-3940256099942544/5224354917`, voluntarily selected in Settings
  during an active level. The confirmed SDK reward adds 30 seconds to that level.

RewardTicket prevents duplicate reward callbacks. Ad close/failure restores gameplay or
the existing Settings pause; neither callback grants a reward. If an interstitial is not
ready, the level continues without it. Failed ad loads retry at bounded intervals.
The game does not grant a bonus for an unavailable rewarded ad.

Privacy policy: https://github.com/nursulumussa/Game/blob/main/Documentation/PRIVACY.md

The SDK is skipped only in automated Editor verification, explicitly marked by SessionState.
No custom simulated ad is presented as evidence of a real Android advertisement. SDK loading,
real creatives, native close behaviour and reward callbacks still require a physical phone.
This is a sample-ad assignment build; before commercial publication the real AdMob account,
app/ad IDs, audience and consent messages must be configured and reviewed.

Official integration references:
- https://developers.google.com/admob/unity/quick-start
- https://developers.google.com/admob/unity/test-ads
- https://developers.google.com/admob/unity/rewarded
- https://developers.google.com/admob/unity/interstitial
- https://developers.google.com/admob/unity/privacy

## Pooling and performance

ProjectilePool uses UnityEngine.Pool.ObjectPool for player and enemy projectiles.
Hits, walls, timeout, screen exit and scene changes return pooled projectiles. Release
is idempotent, and colliders are reset on reuse. A warmed pool reuses existing objects.
The previous particle burst pool and shared flash materials remain active.

The Editor check records allocation for 100 warmed spawn/release calls. It is an Editor
micro-check, not an on-device Profiler screenshot or a claim of 30+ FPS on two phones.

For real before/after Profiler captures, use the separate ProfilerBaseline-PoolingOFF.apk
first, then the final Assignment14-15.apk with the same shooting workload and phone.
The baseline uses the same code and development build options, with only the serialized
projectilePoolingEnabled flag off and version name 1.3-baseline. Both APKs retain the
previous debug signing certificate. Warm up the pool and leave Deep Profile off.
Restore the final APK after the comparison. Neither Editor samples nor these build
configurations replace actual connected-device GC Alloc screenshots.

## Languages and save compatibility

Language loads the en/ru/kz dictionary from Resources/Release/Translations.json.
LocalizedLabel refreshes UI text when the user changes language. Existing bitmap control
labels are covered by live translated labels; enemy state text, objectives, coin/health
counters and progress UI are translated. Language preference is added to SavedSettings;
older saves with no language load in English. Reset restores default settings.

Noto Sans is bundled with its SIL Open Font License. Verification checks the Kazakh
characters `ә ғ қ ң ө ұ ү һ і` and uppercase variants. Original scene files are retained;
the translated victory presentation is created at runtime.

## Builds and signing

- AAB: non-development IL2CPP ARM64, signed with a private upload/release key.
- APK: Development + Profiler, same previous debug certificate for in-place testing.
  Its signing certificate intentionally differs from the store AAB.
- Both are version 1.3/code 4. No Play Console publication is performed.
- Keystore and password are outside the repository. Build credentials come from process
  environment variables and are cleared from PlayerSettings after building.
- Back up the private signing folder separately; losing it can prevent future uploads.

The APK can update the Assignment13 development APK without deleting existing progress.
It is not a production APK generated from the release AAB.

## Store materials and remaining evidence

The output folder contains the 512x512 icon, 1024x500 feature graphic, English/Russian/Kazakh
listings, a store-page draft PDF and actual Unity camera renders. Store descriptions respect
the 30-character name and 80-character short-description limits. Renders are explicitly
identified as Editor previews and never replace physical-device performance evidence.

Still required from actual testing: video of all three ad formats, earned/cancelled reward
behaviour, two phone gameplay clips and measured 30+ FPS, connected Profiler GC Alloc
before/after pooling, and the student's 2-3 minute English video.

The original gameplay backgrounds visibly contain third-party watermarks. Their licenses
have not been established here. The store draft retains them as existing project content;
commercial publication requires confirming those rights or replacing them with licensed art.
The project history records real development dates; no two-week history is fabricated.

## Script map

GameSession -> ReleaseAds.BetweenLevels -> native interstitial -> next level.
Settings -> ReleaseAds.WatchReward -> SDK reward callback -> RewardTicket -> GameSession time bonus.
Settings/home language buttons -> Language -> LocalizedLabel/UI -> SavedSettings -> SaveStore.
Shooter/EnemyShooter2D -> ProjectilePool -> hit/timeout/scene transition -> Release.
GameSession -> existing AdventureAudio + JuiceEffects + save/campaign systems.
