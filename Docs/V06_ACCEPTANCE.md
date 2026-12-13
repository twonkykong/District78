# Living District v0.6 — implementation and acceptance

## Implemented in source
- Six distinct smooth Quaternius CC0 character FBXs, embedded authored Idle/Walk/Run/Punch/Sit/Clap/Jump/Death clips; FBX skeleton import (Generic, deliberately not Humanoid retargeting in this revision). No Kenney round character fallback. Animator Controllers and a locomotion Blend Tree.
- Original editor-baked, editable keyframe clips for pull-ups, rope, weights, bag, guard, dodge, hit reaction, carry, pickup, cleanup, repair and kick. These are not professionally recorded motion capture. Runtime Animator plays these clips; equipment is synchronized separately. Four existing training stations, not all eight from the design.
- 12 residents with multi-point NavMesh routes, pauses, path validation and several gestures; six model variants. Baked NavMesh asset, collider-based world navigation, solid NPCs, trunks, benches, planters and other listed props.
- Four repeatable jobs: unload crates, clean seven spots, repair four stations, deliver parcel to bus stop. Completion rewards, cancellation and existing ad result flow. Repair and cleaning are simple timed interactions, not complex minigames.
- Door with moving collider, shop interior, noticeboard, bench rest, newspaper, radio, fountain, kickable football; imported four tree variants. Period architecture from v0.5 remains. No authentic car asset, high-detail tracksuit or character muscle morph yet.
- One canonical Yard scene, flat standard asset layout, v0.6 installation and backup.

## Verification to run locally (not executed by author)
1. Open Unity 2022.3.62f3 after pulling; install v0.6. Confirm all six FBX models import, their skeleton paths resolve, and all required clips/controller states exist. Installer must fail explicitly on missing models or required clips.
2. Confirm v0.6 footer, one Yard scene, no console errors. Walk/run/idle, inspect model geometry and animation transitions. Ensure visible motion during all four exercises and all five repetitions. Check actual grip position, rope timing, barbell attachment and bag hits. Check camera inside gym.
3. Test punch, block, dodge, hit reaction, win/lose/retry. Inspect impact timing and contact visually.
4. Test collider contacts with residents, trees, benches, fences, door, and ring. Confirm NPCs traverse several destinations without clipping; no route deadlock.
5. Complete and cancel each of four jobs; no money before completion. Verify shop entrance and extra interactive objects; test football reset.
6. Confirm Yandex/CrazyGames SDK flows, save compatibility and mobile input. Measure WebGL download and FPS. No Unity runtime, compilation, build, on-device QA or visual acceptance was available in the authoring environment.

Not claimed complete: semi-realistic custom character art, historically exact clothing/transport, 40–60 unique authored motion clips, 8 exercises, 20–30 NPC, 15 interaction types, all interiors, audio overhaul, full visual fidelity to concept screenshots.
