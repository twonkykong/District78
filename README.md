# District78 / Район 78
Unity 2022.3.62f3 · Built-in · WebGL. Original fictional sports-yard simulator.

## Open
Clone, add the root to Unity Hub, open with 2022.3.62f3 (WebGL module installed).
Wait for import, then Tools > District 78 > Setup Full Project. The tool creates or updates Assets/Scenes/Yard.unity to the current revision. Press Play. In v0.3 the footer identifies the scene revision; an Editor guard prevents playing a stale scene. Rebuild Yard (Backup) forces regeneration, preserving old asset files outside Assets.
Generated project assets are editable prefabs, meshes, materials, sprites and audio clips. The builder is the source of the first scene; do not rebuild over manual edits without backing up.
PC: WASD, shift to run, hold RMB to orbit, E interact. In sparring: LMB punch, RMB/F block, Space dodge. Mobile: left joystick, swipe right side, context buttons. Toggle mobile controls in pause menu.
Yandex: Tools > District 78 > Build Yandex WebGL (native JS SDK, no YG2 dependency).
CrazyGames: Tools > District 78 > Build CrazyGames WebGL.
Editor rewarded uses simulated success; WebGL uses real callbacks only. SDK not present = no reward. Ads are only requested at safe breaks with a 180 second interstitial throttle.
Local PlayerPrefs JSON is implemented; cloud saves, full analytics, additional districts, skeletal imported player animations and publication QA are not included in this slice.
Asset credits: Assets/Models/Kenney/LICENSE.txt.
This is a first playable slice, not a finished or verified platform release. Unity and browser smoke testing required.

## Asset layout
Scripts, Editor, Scenes, Prefabs, Models, Meshes, Materials, Textures, Sprites, Audio, Fonts, Shaders, Plugins and WebGLTemplates are directly inside Assets. Generated assets are ordinary editable Unity assets and should be committed with their .meta files when saved. No versioned Generated folders. After the new scene is saved, old Generated/GeneratedV02 directories are archived outside Assets in .district78-backup (gitignored); unrelated files are kept. Only Yard is enabled in Build Settings.

Character model: Assets/Models/Characters/LICENSE.txt (Kenney CC0). See Docs/V03_UPGRADE.md for migration and verification.

## v0.4 migration
Close Unity before pulling. Reopen; legacy Yard installs automatically after import if not dirty. Otherwise choose Tools > District 78 > INSTALL UPDATE v0.4. Check for INSTALL SUCCESS in Console, then Play. The active scene must be Assets/Scenes/Yard.unity. See Docs/V04_UPGRADE.md.

## v0.5
Update via Tools > District 78 > INSTALL UPDATE v0.5. See Docs/V05_ACCEPTANCE.md. The flat folder layout and local save key remain unchanged.

## Living District v0.6 (development slice)
Install with Tools > District 78 > INSTALL UPDATE v0.6. Six new Quaternius CC0 FBXs with embedded motion clips, generated editable animation assets in Assets/Animations/Characters, a baked NavMesh asset, four jobs, and additional interactables. Old Kenney character FBXs are not used. See Docs/V06_ACCEPTANCE.md for scope and manual tests. This commit is not Unity-tested or WebGL-certified.

## Visual Direction v0.8
Install with Tools > District 78 > INSTALL UPDATE v0.8. Generated athletic blend shapes preserve the original CC0 rig, new period props and facade variation, shader lighting, contact shadows, improved camera and HUD. No new third-party dependencies. See Docs/V08_ACCEPTANCE.md. Unity and browser QA are required before release.

## Cartoon Edition v0.9
Install via Tools > District 78 > INSTALL UPDATE v0.9. Original rounded avatars on existing animation rig, bright autumn courtyard, new HUD artwork and animated rewards. See Docs/V09_ACCEPTANCE.md.

### v0.9 installer recovery
Close Unity, pull main in the actual Unity project root, reopen. Console should report `Editor installer v0.9b loaded; builder revision 9` and the project root. Use **District78 > Install v0.9 (force rebuild)** or **Tools > District 78 > INSTALL LATEST (force rebuild)**. This always regenerates the scene and backs up generated assets; PlayerPrefs is unchanged. If both menu entries are absent, compare the Console project root and the working tree (`git rev-parse --show-toplevel`, `git log -1 --oneline`, `git status --short`). The repository cannot update a different local checkout automatically.

## v0.10 — animation and collision revision
Install via Tools > District 78 > INSTALL LATEST (force rebuild). Original unit-scale joint hierarchy for cartoon characters, newly baked locomotion and action clips, side/front activity camera, larger collision envelope and prop colliders. See Docs/V010_ACCEPTANCE.md.

## v0.11 District Stories
Original branching neighborhood story, persistent quests, faction trust, daily contracts, four repeatable activities and expanded gym. Noncombat residents are nonblocking and yield on NavMesh. Install with INSTALL LATEST (force rebuild). See Docs/V011_CONTENT.md.

## v0.12 — District Empire
Threefold enclosed world area, club management and visitor revenue, furnished apartment, hair and outfit customization, two-player draw dominoes, procedural spatial audio, readable world labels and mobile build budget diagnostics. Install latest force rebuild. See Docs/V012_EMPIRE.md.
