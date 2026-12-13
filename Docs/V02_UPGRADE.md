# District78 v0.2 — visual and menu overhaul

Run git pull, wait for Unity to finish importing, then Tools > District 78 > Setup Full Project. The builder writes Assets/Scenes/Yard.unity and uses standard folders directly under Assets. Old Generated and GeneratedV02 folders are archived outside Assets after the new scene is saved; only Yard is registered in Build Settings. PlayerPrefs saves remain compatible.

New bounded-light Built-in shader with explicit _Color and palette texture, reduced lighting, tinted fog, birches, garage row, vintage sedan, curbs, planters and furnished covered sports club. Main menu always appears at startup (including existing saves), has Play/Continue, Settings, Stats and language. Goal arrow and distance guide the first quest. Custom characters are still procedural, not production-quality skeletal FBX rigs.

Run Validate Project in the new scene and then Play. Check Console, material colors, menu buttons, trainer, five pull-up reps, first match and mobile input. No Unity runtime or WebGL build was available to the author; these are code changes, not a verified build.
