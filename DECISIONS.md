# Assignment 10 — decisions

- 2026-11-12 — Asked Codex to implement the revised assignment, which explicitly permits agents. Kept Mountain Adventure as a 2D platformer and preserved the previous project in a separate backup.
- 2026-11-12 — The earlier guard hit immediately and moved without ground checks. Replaced it with waypoint movement, wall/ledge probes, a visible 0.6 s wind-up and a recovery state.
- 2026-11-12 — Chose three different FSMs: pursuing melee guard, stationary shooter with locked aim, and charger with a committed dash. Shared only sensing, movement safety and presentation.
- 2026-11-12 - Background Unity launch failed during license-client connection; separate C# compilation/reference checks passed. A user screenshot confirmed EnemyTrial starts but showed overlapping HUD text: moved Coins left, HP right and the objective to the center. The student later reported the Android game opening EnemyTrial; the agent has not independently tested the APK.
- 2026-11-12 - Assisted with recording plans and converted two student videos to MP4. Actual tester attempt counts and two post-playtest old/new settings have not been supplied here; add those real observations before claiming the playtest criteria are complete. Detailed assistance is recorded in AI_LOG.txt.


# Assignment 11 — decisions

- 2026-11-19 — Corrected the integration base to C:/workspace/MountainAdventure after the student identified the actual Assignment 10 project. The first implementation in Assignment7_InputSystem was an older version and is not the submission build.
- 2026-11-19 — Retained Level1, Level2, Level3 and EnemyTrial, their authored ground, platforms, references and mobile controls. LevelData binds existing objects by hierarchy path; no replacement Gameplay scene or enemy rewrite is used.
- 2026-11-19 — Moved the existing player, weapon, item and all three enemy FSM tuning values into ScriptableObjects. Original FSM Update bodies remain unchanged except for a pause guard. Restored world-label anchoring during Unity serialization.
- 2026-11-19 — Campaign progression now comes from LevelData.nextLevelId: Level1 → Level2 → Level3 → WinScene. The old Level1 portal pointed to EnemyTrial, which remains accessible separately from level select.
- 2026-11-19 — Added validated JSON saves, settings, pause/completion saving and confirmed reset. Automated checks cover original scenes, three actual FSM cycles, wall occlusion, off-screen fairness and save failure cases; real phone testing and the student video are still required.

- 2026-11-19 — At the student's request, connected the complete campaign as Level1 → Level2 → Level3 → EnemyTrial → WinScene. Kept a separate practice entry, added persistent unfinished/completed finale flags without breaking existing version-1 saves, and added transition/resume/retry/practice-isolation checks.


# Assignment 12 — decisions

- 2026-11-25 — Integrated sound into Mountain Adventure after Assignment 11, retaining the authored campaign, EnemyTrial practice, all three enemy FSMs and JSON saves. Kept the existing player speed of 8.
- 2026-11-25 — Chose original procedural audio instead of undocumented third-party clips: 12 sound events and two composed loops, with a reproducible Python generator and CC0 source/license entries in README.
- 2026-11-25 — Replaced listener/source multiplication with exposed Master/Music/SFX mixer dB parameters. Put pause attenuation and lowpass on a child music group so snapshots do not overwrite saved Music volume.
- 2026-11-25 — The first automated crossfade check exposed a scene-load stall consuming the whole transition. Limited per-frame fade advancement and changed verification to wait for the actual transition in slow batch mode; music decks persist across level loads.
- 2026-11-25 — Sound integration checks cover real jump/shot calls, actual fall-trigger and lethal-damage restarts, three FSM warning entries, mixer routing, saved settings, crossfade overlap, track position, pause/resume and pitch variation. The existing campaign/save/FSM regression suite runs before the APK build. Physical-phone listening and restart results are separate from these automated checks.


# Assignment 13 — decisions

- 2026-12-03 — Integrated the juice pass into the existing Mountain Adventure rather than replacing scenes. Retained the Level1 → Level2 → Level3 → EnemyTrial campaign, current audio and JSON save schema.
- 2026-12-03 — Used the URP Sprite Unlit Shader Graph template with an added Flash Amount interpolation. Chose a shared material and MaterialPropertyBlock; bounded bursts to twelve systems of forty particles each.
- 2026-12-03 — Kept shake small and post-processing restrained so silhouettes, warnings and touch controls stay readable. Victory particles render through a non-interactive UI projection above the existing victory background.
- 2026-12-03 — Separated transient hit-stop ownership from Settings pause and audio snapshots. Added unscaled recovery on normal timeout, scene change, disable and application pause; a short death presentation precedes the existing restart.
- 2026-12-03 — Added FX ON/OFF and a measured FPS counter, automated comparisons and regression checks. Built a Profiler-capable Android APK; real phone FPS and connected-Profiler screenshots remain separate required evidence.


# Assignment 14-15 - decisions

- 2026-12-10 - Extended the existing Mountain Adventure campaign, sound and JSON system for release preparation. Added only a language field to saved settings, with English fallback for old saves.
- 2026-12-10 - The latest ad SDK could not resolve its dependency manager; pinned official Google Mobile Ads Unity 11.5.0 with EDM 1.2.187. Used only Google sample IDs, rewarded callback ownership, menu-only banner and a real-time 180-second interstitial gate.
- 2026-12-10 - Replaced repeated player/enemy projectile creation with ObjectPool, reset colliders and made release idempotent. Kept the existing particle pool and collected a separately labelled Editor allocation sample.
- 2026-12-10 - Screenshot review found untranslated bitmap JUMP/FIRE labels and stale objective text after switching languages. Added live translated labels, immediate state/objective refresh and a Noto Sans font with checked Kazakh characters.
- 2026-12-10 - Prepared a private-key ARM64 AAB and a previous-certificate development APK so installed test progress can be retained. Store draft/screenshots are Editor previews; real ads, two-phone FPS and Profiler evidence are not claimed before testing.

- 2026-12-10 - At the student's request, used the new cover illustration for MainMenu. Kept separate PLAY/QUIT callbacks and translations, used aspect-preserving fit to retain the title, and verified real PLAY navigation before rebuilding.

- 2026-12-10 - Replaced the launcher artwork at the student's request and assigned it to Android adaptive, round and legacy icon slots. Built a development APK and verified its icon resources, six scenes, ZIP integrity and matching previous signing certificate.
