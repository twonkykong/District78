# District 78 — v0.5 acceptance criteria

Art direction: the approved generated screenshots are concept references, not actual Unity frames. Target: 1978 Soviet residential blocks, a dense inhabited district, visible indoor sports club, period props, legible HUD and believable animations. Do not equate generated concept artwork to verified WebGL rendering.

## Changes in this revision
- 114 x 114 m bounded playable area, 240 m terrain and background apartment blocks. Replaced imported suburban houses with panel/brick blocks; removed the inaccurate fabricated vehicle (a period car asset is still needed).
- Sports club with physical entrance and separate walls; fixed overlap with apartment blocks; storage, bus shelter, playground, paths and seven residents. Added a second licensed CC0 human model variant.
- Depth-tested world text shader, corrected sign facing, proximity and occlusion filtering. Interaction uses a separate line-of-sight ray.
- Pull-up hands use fixed grip targets and vertical body travel; barbell and grip targets move together; rope arc and jump; bag swing. Bone pose reset each frame to avoid drift. These are authored-in-code IK poses, not verified motion capture.
- Fight stance, alternating punches, impact timing, reaction, smooth collision-aware dodge. No new motion capture or high-detail character art.
- Four-crate delivery job with pickup, carry, destination, progress, reward on completion and cancellation. Existing ad result flow retained.
- Material and scene revision update, backup before rebuild, no extra version folders. Static apartment meshes merged per material and source geometry removed.
- Muscle morph is temporarily disabled to avoid deforming the current character clothing. Cosmetic tint remains.

## Local verification checklist (not yet run)
1. Close Unity; pull main; reopen 2022.3.62f3. Install v0.5; verify Console INSTALL SUCCESS, active Assets/Scenes/Yard.unity and v0.5 footer. No missing scripts.
2. Walk around building perimeter and club. No visible terrain cutoff, wall overlap, reversed signs, floating text through walls, flickering foundation. Test camera collision.
3. Interact with trainer, pull-up bar, weights, bag and rope. Check correct facing, actual grips, full repetition, no stretching or clipping, return to entry point on exit.
4. Start job, carry four crates one by one and deliver at club. Reward only at completion. Escape/menu cancels; can restart.
5. Sparring: movement, guard, alternating punch, hit timing, dodge, victory and loss. Repeat with mobile controls.
6. Verify real SDK ads and builds separately. No Unity runtime, browser performance, or visual QA has been performed by the author.
