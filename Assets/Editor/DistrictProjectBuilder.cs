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
        const string ScenePath=Root+"/Scenes/Yard.unity";
        [MenuItem("Tools/District 78/Setup Full Project",false,10)]
        public static void Setup()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode){Debug.LogWarning("[District78] Exit Play Mode before setup.");return;}
            if(File.Exists(ScenePath))
            {
                if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
                if(EditorUtility.DisplayDialog("District 78","The generated scene already exists. Open it instead of overwriting manual edits?","Open existing","Cancel"))
                    {
                    EditorSceneManager.OpenScene(ScenePath);
                    EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
                    DistrictLegacyCleanup.Archive();
                }
                return;
            }
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            try
            {
                EditorUtility.DisplayProgressBar("District 78","Creating original materials, sprites and audio",.1f);
                Generate();
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                ConfigureProject();
                var world=Node("DISTRICT 78 / WORLD",null,Vector3.zero);
                EditorUtility.DisplayProgressBar("District 78","Building courtyard, sports yard and models",.4f);
                var spots=D78World.Build(world.transform,out var spawn,out var arenaPlayer,out var arenaRival,out var upgrades);
                var actor=Person("Player",Red);actor.transform.position=spawn.position;
                PrefabUtility.SaveAsPrefabAssetAndConnect(actor.gameObject,Root+"/Prefabs/Player.prefab",InteractionMode.AutomatedAction);
                var controller=actor.gameObject.AddComponent<CharacterController>();controller.height=2;controller.radius=.3f;controller.center=new Vector3(0,1,0);controller.stepOffset=.32f;controller.slopeLimit=50;
                foreach(var t in actor.GetComponentsInChildren<Transform>())t.gameObject.layer=2;
                var motor=actor.gameObject.AddComponent<DistrictMotor>();motor.actor=actor;motor.obstruction=~(1<<2);
                var rival=Person("Rival",Blue);rival.transform.position=arenaRival.position;
                foreach(var t in rival.GetComponentsInChildren<Transform>())t.gameObject.layer=2;
                PrefabUtility.SaveAsPrefabAssetAndConnect(rival.gameObject,Root+"/Prefabs/Rival.prefab",InteractionMode.AutomatedAction);
                var cameraGo=Node("Main Camera",null,spawn.position+new Vector3(0,3,-5));cameraGo.tag="MainCamera";
                var cam=cameraGo.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=C(0xa6c2c7);cam.fieldOfView=61;cam.nearClipPlane=.1f;cam.farClipPlane=105;cam.allowHDR=false;cam.allowMSAA=true;
                cameraGo.AddComponent<AudioListener>();motor.view=cam;
                var sun=Node("Late afternoon sun",null,Vector3.zero);sun.transform.rotation=Quaternion.Euler(43,-39,0);
                var light=sun.AddComponent<Light>();light.type=LightType.Directional;light.color=C(0xffdfb3);light.intensity=.8f;light.shadows=LightShadows.Soft;light.shadowStrength=.72f;
                RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=C(0xb3c6c6);RenderSettings.ambientEquatorColor=C(0x8d9387);RenderSettings.ambientGroundColor=C(0x6d6453);RenderSettings.ambientIntensity=.55f;RenderSettings.reflectionIntensity=0;
                RenderSettings.fog=true;RenderSettings.fogColor=C(0xa6c2c7);RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=35;RenderSettings.fogEndDistance=95;
                var core=Node("District game",null,Vector3.zero);var game=core.AddComponent<DistrictGame>();
                var platform=Node("D78_Platform",null,Vector3.zero).AddComponent<DistrictAds>();
                var audio=Node("Audio mix",null,Vector3.zero).AddComponent<DistrictAudio>();
                audio.music=Source(audio.transform,"Music",Music,true);audio.ambience=Source(audio.transform,"Ambience",Ambience,true);audio.sfx=Source(audio.transform,"Effects",null,false);
                audio.step=Step;audio.hit=Hit;audio.success=Success;audio.click=Click;
                game.motor=motor;game.rival=rival;game.ads=platform;game.audioBus=audio;game.spots=spots;game.spawn=spawn;game.arenaPlayer=arenaPlayer;game.arenaRival=arenaRival;game.gymUpgrades=upgrades;
                EditorUtility.DisplayProgressBar("District 78","Creating responsive interface and mobile controls",.78f);
                D78UI.Build(game);
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException("Failed to save "+ScenePath);
                EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
                AssetDatabase.SaveAssets();AssetDatabase.Refresh();
                DistrictLegacyCleanup.Archive();
                Selection.activeGameObject=actor.gameObject;
                Debug.Log("[District78 v0.2] Scene created: "+ScenePath+". Press Play.");
            }
            finally{EditorUtility.ClearProgressBar();}
        }
        static AudioSource Source(Transform parent,string name,AudioClip clip,bool loop)
        {
            var s=Node(name,parent,Vector3.zero).AddComponent<AudioSource>();s.clip=clip;s.loop=loop;s.playOnAwake=loop;s.spatialBlend=0;return s;
        }
        static void ConfigureProject()
        {
            PlayerSettings.companyName="District78";PlayerSettings.productName="District78";PlayerSettings.bundleVersion="0.2.0";
            UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline=null;QualitySettings.renderPipeline=null;PlayerSettings.colorSpace=ColorSpace.Gamma;PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
            PlayerSettings.runInBackground=false;PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL,new[]{UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3});
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;PlayerSettings.WebGL.decompressionFallback=true;
            PlayerSettings.WebGL.template="PROJECT:District78";
            QualitySettings.vSyncCount=0;QualitySettings.antiAliasing=2;QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=32;QualitySettings.shadowCascades=0;QualitySettings.pixelLightCount=1;
        }
        [MenuItem("Tools/District 78/Validate Project",false,20)]
        public static void Validate()
        {
            if(!File.Exists(ScenePath)){Debug.LogError("Run Setup Full Project first.");return;}
            var game=UnityEngine.Object.FindObjectOfType<DistrictGame>(true);
            if(!game || SceneManager.GetActiveScene().path!=ScenePath){Debug.LogError("Open Assets/Scenes/Yard.unity.");return;}
            int missing=0;foreach(var g in SceneManager.GetActiveScene().GetRootGameObjects())foreach(var t in g.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            if(!game.motor||!game.ads||!game.audioBus||game.spots==null||game.spots.Length<8||!game.modal||!game.mobile||!game.modalCard||missing>0)Debug.LogError("[District78] Missing references/scripts: "+missing);
            else Debug.Log("[District78] Required scene references present; "+game.spots.Length+" activity points. Play test still required.");
            Shader worldShader=Shader.Find("District78/Courtyard");if(!worldShader||!worldShader.isSupported||ShaderUtil.ShaderHasError(worldShader))Debug.LogError("[District78] Courtyard shader failed to compile.");
            else Debug.Log("[District78] Courtyard shader is supported. Verify colors in Game View.");
        }
        [MenuItem("Tools/District 78/Build Yandex WebGL",false,30)]
        public static void Yandex()=>Build("District78","Builds/Yandex");
        [MenuItem("Tools/District 78/Build CrazyGames WebGL",false,31)]
        public static void Crazy()=>Build("District78Crazy","Builds/CrazyGames");
        static void Build(string template,string destination)
        {
            if(!File.Exists(ScenePath)){Debug.LogError("Run Setup Full Project first.");return;}
            if(!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL,BuildTarget.WebGL)){Debug.LogError("Install the WebGL build module.");return;}
            PlayerSettings.WebGL.template="PROJECT:"+template;
            Directory.CreateDirectory(destination);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName=destination,target=BuildTarget.WebGL,options=BuildOptions.None});
            Debug.Log("[District78] "+report.summary.result+" / "+report.summary.totalSize+" bytes");
        }
    }
}
