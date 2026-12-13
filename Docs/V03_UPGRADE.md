# District78 v0.3 — rebuild and visual overhaul

After pulling, leave Play Mode and run Tools > District 78 > Setup Full Project. The canonical Assets/Scenes/Yard.unity is rebuilt when its serialized sceneRevision differs from 3. Old scene and asset files are copied outside Assets to .district78-backup first. The tool preserves the flat Assets structure. Rebuild Yard (Backup) explicitly regenerates the canonical scene if needed. The Editor Play guard refuses stale or wrong scenes.

Expected visible proof: a "DISTRICT 78 / v0.3" footer, dark title menu with Play/Continue, Settings and Stats; a colored courtyard with gradient sky, imported skinned Kenney character and a compact training panel. The character is CC0 and uses a custom procedural bone pose system rather than authored motion clips; its period clothing is provisional.

Validation: Tools > District 78 > Validate Project checks scene references, revision, skinned character and tinted material slots. Run Play and test menu, movement, coach, pull-ups, shop, combat and mobile input. No Unity runtime was available in the authoring environment; compilation, FBX import pose, visual result and WebGL build require local verification.
