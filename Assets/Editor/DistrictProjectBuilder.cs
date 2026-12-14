using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    public static class DistrictProjectBuilder
    {
        public const string ScenePath=Root+"/Scenes/Yard.unity";
        public const int Revision=22;
        public static bool CurrentSceneExists()=>File.Exists(ScenePath)&&System.Text.RegularExpressions.Regex.IsMatch(File.ReadAllText(ScenePath),@"(?m)^\s*sceneRevision:\s*"+Revision+@"\s*$");
        [MenuItem("Tools/District 78/Setup Full Project",false,10)]
        public static void Setup()=>BuildYard(false);
        [MenuItem("Tools/District 78/INSTALL UPDATE v0.17.3",false,0)]
        public static void InstallUpdate()=>BuildYard(false);
        public static void ForceInstallCurrent()=>BuildYard(true);
        public static void OpenOrInstall()=>BuildYard(false);
        [MenuItem("Tools/District 78/Rebuild Yard (Backup)",false,11)]
        public static void Rebuild()=>BuildYard(true);
        static void BuildYard(bool force)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode){Debug.LogWarning("[District78] Exit Play Mode before setup.");return;}
            if(!force && CurrentSceneExists())
            {
                if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
                EditorSceneManager.OpenScene(ScenePath);
                EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
                DistrictLegacyCleanup.Archive();
                Selection.activeObject=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
                return;
            }
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string previousScene=SceneManager.GetActiveScene().path;
            string step="backup";
            try
            {
                if(Directory.Exists("Assets/Scenes")||Directory.Exists("Assets/Materials"))DistrictRevisionBackup.Copy();
                EditorUtility.DisplayProgressBar("District 78","Creating original materials, sprites and audio",.1f);
                step="configure project";
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                ConfigureProject();
                step="generate materials and textures";
                Generate();
                D78CharacterBuilder.Prepare();
                EditorSettings.serializationMode=SerializationMode.ForceText;
                var world=Node("DISTRICT 78 / WORLD",null,Vector3.zero);
                EditorUtility.DisplayProgressBar("District 78","Building courtyard, sports yard and models",.4f);
                step="construct courtyard";
                var spots=D78World.Build(world.transform,out var spawn,out var arenaPlayer,out var arenaRival,out var upgrades);
                D78YardPolish.Build(world.transform);
                D78VisualDirection.Dress(world.transform);
                D78CartoonYard.Dress(world.transform);
                D78DistrictStories.Build(world.transform,ref spots,ref upgrades);
                var expansion=D78EmpireWorld.Build(world.transform,ref spots);
                D78LivingBlocks.Build(world.transform,ref spots);
                D78DistrictFiller.Build(world.transform,ref spots);
                var finalFeatures=D78FinalWorld.Build(world.transform,ref spots);
                step="import player and rival";
                var actor=Person("Player",Blue);actor.transform.position=spawn.position;
                actor.broom=D78YardPolish.Broom(actor.transform);
                PrefabUtility.SaveAsPrefabAssetAndConnect(actor.gameObject,Root+"/Prefabs/Player.prefab",InteractionMode.AutomatedAction);
                var controller=actor.gameObject.AddComponent<CharacterController>();controller.height=2.08f;controller.radius=.39f;controller.center=new Vector3(0,1.04f,0);controller.stepOffset=.32f;controller.slopeLimit=50;
                foreach(var t in actor.GetComponentsInChildren<Transform>())t.gameObject.layer=2;
                var motor=actor.gameObject.AddComponent<DistrictMotor>();motor.actor=actor;motor.obstruction=~(1<<2);
                var rival=Person("Rival",Blue);rival.transform.position=arenaRival.position;
                foreach(var t in rival.GetComponentsInChildren<Transform>())t.gameObject.layer=2;
                PrefabUtility.SaveAsPrefabAssetAndConnect(rival.gameObject,Root+"/Prefabs/Rival.prefab",InteractionMode.AutomatedAction);
                var cameraGo=Node("Main Camera",null,spawn.position+new Vector3(0,3,-5));cameraGo.tag="MainCamera";
                var cam=cameraGo.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.Skybox;cam.backgroundColor=C(0x94b9d1);cam.fieldOfView=55;cam.nearClipPlane=.1f;cam.farClipPlane=180;cam.allowHDR=false;cam.allowMSAA=true;
                cameraGo.AddComponent<AudioListener>();motor.view=cam;
                var sun=Node("Late afternoon sun",null,Vector3.zero);sun.transform.rotation=Quaternion.Euler(42,-42,0);
                var light=sun.AddComponent<Light>();light.type=LightType.Directional;light.color=C(0xffe9cf);light.intensity=1.05f;light.shadows=LightShadows.Soft;light.shadowStrength=.70f;light.shadowBias=.035f;light.shadowNormalBias=.35f;
                RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=C(0xd0e0e6);RenderSettings.ambientEquatorColor=C(0xa6b8a2);RenderSettings.ambientGroundColor=C(0x8a795e);RenderSettings.ambientIntensity=.8f;RenderSettings.reflectionIntensity=0;
                var skyShader=Shader.Find("District78/Sky");
                if(skyShader&&skyShader.isSupported&&!ShaderUtil.ShaderHasError(skyShader))
                {
                    var sky=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/yard_sky.mat");
                    if(!sky){sky=new Material(skyShader);AssetDatabase.CreateAsset(sky,"Assets/Materials/yard_sky.mat");}
                    sky.shader=skyShader;EditorUtility.SetDirty(sky);RenderSettings.skybox=sky;
                }
                else cam.clearFlags=CameraClearFlags.SolidColor;
                RenderSettings.fog=true;RenderSettings.fogColor=C(0xc9e1eb);RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=38;RenderSettings.fogEndDistance=135;
                var core=Node("District game",null,Vector3.zero);var game=core.AddComponent<DistrictGame>();game.sceneRevision=Revision;
                var platform=Node("D78_Platform",null,Vector3.zero).AddComponent<DistrictAds>();
                var audio=Node("Audio mix",null,Vector3.zero).AddComponent<DistrictAudio>();
                audio.music=Source(audio.transform,"Music",Music,true);audio.ambience=Source(audio.transform,"Ambience",Ambience,true);audio.sfx=Source(audio.transform,"Effects",null,false);
                audio.step=Step;audio.hit=Hit;audio.success=Success;audio.click=Click;audio.recorded=D78RecordedAudio.Load();
                game.motor=motor;game.rival=rival;game.ads=platform;game.audioBus=audio;game.spots=spots;game.spawn=spawn;game.arenaPlayer=arenaPlayer;game.arenaRival=arenaRival;game.gymUpgrades=upgrades;game.empire=expansion;game.finalFeatures=finalFeatures;
                EditorUtility.DisplayProgressBar("District 78","Creating responsive interface and mobile controls",.78f);
                step="create interface";
                D78UI.Build(game);
                step="bake navigation and world colliders";
                D78WorldPhysics.Build(world.transform,actor,rival);
                step="save scene and verify references";
                if(!game.modalCard||!game.settingsPanel||!game.musicSlider||!game.sfxSlider||!game.motor||!game.motor.actor)throw new InvalidOperationException("Required UI or player references are missing.");
                if(!game.motor.actor.animator || !game.motor.actor.animator.runtimeAnimatorController)throw new InvalidOperationException("Character animation controller missing.");
                if(game.motor.actor.cartoonGrowth==null||game.motor.actor.cartoonGrowth.Length<5||!game.motor.actor.jacket)throw new InvalidOperationException("Cartoon avatar generation failed.");
                var nav=world.GetComponent<DistrictNavigation>();if(!nav||!nav.data)throw new InvalidOperationException("Navigation data missing.");
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException("Failed to save "+ScenePath);
                EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
                AssetDatabase.SaveAssets();AssetDatabase.Refresh();
                if(!CurrentSceneExists())throw new IOException("Saved scene has no v0.17.3 revision marker.");
                step="archive legacy folder";
                DistrictLegacyCleanup.Archive();
                Selection.activeObject=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
                Debug.Log("[District78 v0.17.3] INSTALL SUCCESS: "+ScenePath+". Press Play.");
            }
            catch(Exception e)
            {
                Debug.LogError("[District78 v0.17.3] INSTALL FAILED at "+step+"\n"+e);
                EditorUtility.ClearProgressBar();
                if(!string.IsNullOrEmpty(previousScene)&&File.Exists(previousScene))EditorSceneManager.OpenScene(previousScene);
                EditorUtility.DisplayDialog("District78 installation failed",step+"\n"+e.Message+"\nSee Console for the full exception. Old local assets have not been intentionally deleted.","OK");
            }
            finally{EditorUtility.ClearProgressBar();}
        }
        static AudioSource Source(Transform parent,string name,AudioClip clip,bool loop)
        {
            var s=Node(name,parent,Vector3.zero).AddComponent<AudioSource>();s.clip=clip;s.loop=loop;s.playOnAwake=loop;s.spatialBlend=0;return s;
        }
        static void ConfigureProject()
        {
            PlayerSettings.companyName="District78";PlayerSettings.productName="District 78 Life Simulator";PlayerSettings.bundleVersion="0.17.3";
            UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline=null;QualitySettings.renderPipeline=null;PlayerSettings.colorSpace=ColorSpace.Gamma;PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
            PlayerSettings.runInBackground=false; // WebGL uses Unity 2022.3 platform defaults; do not override the graphics API list.
            PlayerSettings.stripEngineCode=true;PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.WebGL,ManagedStrippingLevel.Medium);
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;PlayerSettings.WebGL.decompressionFallback=true;
            PlayerSettings.WebGL.template="PROJECT:YandexGames";
            QualitySettings.vSyncCount=0;QualitySettings.antiAliasing=2;QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=34;QualitySettings.shadowCascades=0;QualitySettings.pixelLightCount=1;
        }
        [MenuItem("Tools/District 78/Validate Project",false,20)]
        public static void Validate()
        {
            if(!CurrentSceneExists()){Debug.LogError("Run Tools > District 78 > Setup Full Project to update Yard.");return;}
            var game=UnityEngine.Object.FindObjectOfType<DistrictGame>(true);
            if(!game || SceneManager.GetActiveScene().path!=ScenePath){Debug.LogError("Open Assets/Scenes/Yard.unity.");return;}
            int missing=0;foreach(var g in SceneManager.GetActiveScene().GetRootGameObjects())foreach(var t in g.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            if(!game.motor||!game.ads||!game.audioBus||game.spots==null||game.spots.Length<8||!game.modal||!game.mobile||!game.modalCard||!game.settingsPanel||!game.musicSlider||!game.sfxSlider||missing>0)Debug.LogError("[District78] Missing references/scripts: "+missing);
            else Debug.Log("[District78] Required scene references present; "+game.spots.Length+" activity points. Play test still required.");
            Shader worldShader=Shader.Find("District78/Courtyard");if(!worldShader||!worldShader.isSupported||ShaderUtil.ShaderHasError(worldShader))Debug.LogWarning("[District78] Custom shader unavailable; check diffuse fallback.");
            else Debug.Log("[District78] Courtyard shader is supported. Verify colors in Game View.");
            if(!game.motor||!game.motor.actor||!game.motor.actor.animator||!game.motor.actor.animator.runtimeAnimatorController)Debug.LogError("[District78] Imported animated character not active.");
            int colored=0;foreach(var renderer in UnityEngine.Object.FindObjectsOfType<Renderer>())foreach(var mat in renderer.sharedMaterials)if(mat&&mat.HasProperty("_Color")&&mat.color.maxColorComponent-Mathf.Min(mat.color.r,Mathf.Min(mat.color.g,mat.color.b))>.05f)colored++;
            if(colored<10)Debug.LogError("[District78] Expected colored materials are missing.");else Debug.Log("[District78] "+colored+" colored material slots; scene revision "+game.sceneRevision);
        }
        [MenuItem("Tools/District 78/Build Yandex WebGL",false,30)]
        public static void Yandex()=>Build("YandexGames","Builds/Yandex");
        [MenuItem("Tools/District 78/Build CrazyGames WebGL",false,31)]
        public static void Crazy()=>Debug.LogWarning("Select a supported CrazyGames integration before building. Native SDK removed.");
        static void Build(string template,string destination)
        {
            if(!CurrentSceneExists()){Debug.LogError("Run Tools > District 78 > Setup Full Project to update Yard.");return;}
            if(!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL,BuildTarget.WebGL)){Debug.LogError("Install the WebGL build module.");return;}
            if(!Directory.Exists("Assets/WebGLTemplates/"+template)){Debug.LogError("Install and configure PluginYG2 YandexGames template first.");return;}
            PlayerSettings.WebGL.template="PROJECT:"+template;
            Directory.CreateDirectory(destination);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=destination,target=BuildTarget.WebGL,options=BuildOptions.None});
            Debug.Log("[District78] "+report.summary.result+" / "+report.summary.totalSize+" bytes");
            if(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                string folder=System.IO.Path.Combine(destination,"Build");long bytes=0;
                if(Directory.Exists(folder))foreach(string file in Directory.GetFiles(folder,"*",SearchOption.AllDirectories))bytes+=new FileInfo(file).Length;
                Debug.Log("[District78] WebGL payload: "+(bytes/1000000.0).ToString("F2")+" MB / target 15 MB.");
                long total=0;foreach(string file in Directory.GetFiles(destination,"*",SearchOption.AllDirectories))total+=new FileInfo(file).Length;
                Debug.Log("[District78] Entire output: "+(total/1000000.0).ToString("F2")+" MB (including template/SDK).");
                if(bytes>15000000||total>15000000)Debug.LogWarning("[District78] Payload exceeds 15 MB. Review the build report before publishing.");
            }
        }
    }
}
