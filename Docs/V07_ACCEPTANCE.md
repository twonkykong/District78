# District78 v0.7 — animation and courtyard polish

Install using Tools > District 78 > INSTALL UPDATE v0.7 (or Setup Full Project). Existing generated scene/assets are backed up; PlayerPrefs are unchanged. Re-open Yard and validate the project.

Manual Unity checks (not executed in the connector):
- Collect all four crates: approach, turn, crouch, lift from the ground, walk/turn/stop; check toe deformation and hand/box attachment. Drop each crate and confirm rewards only once. Cancel at approach, lift and drop; original cargo must reset.
- Test parcel delivery, cancel cleanup mid-sweep, then restart. Broom should follow both hands and hide on interruption/completion.
- At each exercise, verify the first and final clip pose agree, hands/equipment align, and input is accepted after the 0.22s debounce regardless of clip duration; rapidly make five inputs and confirm one result.
- Turn camera 360 degrees with stationary goal; arrow stays in its own center and points camera-relative.
- Verify brighter daylight, animated leaves, flowers, grass and bins; check collider/navigation and WebGL build performance.
- Inspect player and resident animations in Unity; no claim of verified rig appearance without Play Mode.
