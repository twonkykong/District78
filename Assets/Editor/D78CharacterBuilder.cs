using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object=UnityEngine.Object;

namespace District78.Editor
{
    internal static class D78CharacterBuilder
    {
        static readonly string[] Names={"Smooth_Male_LongSleeve","Smooth_Male_Casual","Smooth_Male_Shirt","Smooth_Male_Suit","Smooth_Female_Casual","Smooth_Female_Dress"};
        static string PathFor(int i)=>"Assets/Models/Characters/"+Names[i]+".fbx";
        static readonly Dictionary<int,RuntimeAnimatorController> Controllers=new Dictionary<int,RuntimeAnimatorController>();
        public static void Prepare()
        {
            Controllers.Clear();
            Directory.CreateDirectory("Assets/Animations/Characters");
            AssetDatabase.Refresh();
            for(int i=0;i<Names.Length;i++)
            {
                var importer=AssetImporter.GetAtPath(PathFor(i)) as ModelImporter;
                if(!importer)throw new InvalidOperationException("Missing character: "+PathFor(i));
                bool change=importer.animationType!=ModelImporterAnimationType.Generic||!importer.importAnimation||importer.optimizeGameObjects||!importer.isReadable;
                if(change)
                {
                    importer.animationType=ModelImporterAnimationType.Generic;
                    importer.importAnimation=true;importer.optimizeGameObjects=false;importer.isReadable=true;importer.SaveAndReimport();
                }
            }
        }
        public static DistrictActor Create(string name,Material jacket,bool female,int variant,Shader shader)
        {
            int id=variant>=0?Mathf.Clamp(variant,0,Names.Length-1):female?4:name=="Player"?0:name.Contains("Coach")?3:name=="Rival"?2:1;
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(PathFor(id));
            if(!asset)throw new InvalidOperationException("Missing model "+Names[id]);
            var root=new GameObject(name);
            var visual=new GameObject("Character Visual");visual.transform.SetParent(root.transform,false);
            var model=(GameObject)PrefabUtility.InstantiatePrefab(asset,visual.transform);
            model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;
            var skins=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if(skins.Length==0)throw new InvalidOperationException("No skinned mesh: "+Names[id]);
            Transform Find(string n)=>model.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name==n||t.name.EndsWith(":"+n,StringComparison.Ordinal));
            var actor=root.AddComponent<DistrictActor>();actor.visual=visual.transform;
            actor.leftArm=Find("UpperArm.L");actor.rightArm=Find("UpperArm.R");actor.leftForearm=Find("LowerArm.L");actor.rightForearm=Find("LowerArm.R");
            actor.leftHand=Find("MiddleHand.L");actor.rightHand=Find("MiddleHand.R");actor.leftLeg=Find("UpperLeg.L");actor.rightLeg=Find("UpperLeg.R");
            actor.leftShin=Find("LowerLeg.L");actor.rightShin=Find("LowerLeg.R");actor.leftFoot=Find("Foot.L");actor.rightFoot=Find("Foot.R");
            actor.torso=Find("Torso");actor.hips=Find("Hips");
            actor.skinnedRig=actor.leftArm&&actor.rightArm&&actor.leftForearm&&actor.rightForearm&&actor.leftHand&&actor.rightHand&&actor.leftLeg&&actor.rightLeg&&actor.leftShin&&actor.rightShin&&actor.leftFoot&&actor.rightFoot&&actor.torso&&actor.hips;
            if(!actor.skinnedRig)throw new InvalidOperationException("Incomplete skeleton: "+Names[id]);
            // Align anatomical right with the controller's local +X.
            Vector3 right=actor.rightArm.position-actor.leftArm.position;right.y=0;
            if(right.sqrMagnitude>.0001f)visual.transform.rotation=Quaternion.FromToRotation(right.normalized,Vector3.right);
            Bounds bounds=skins[0].bounds;foreach(var skin in skins)bounds.Encapsulate(skin.bounds);
            model.transform.localScale*= (id>=4?1.69f:1.82f)/Mathf.Max(.001f,bounds.size.y);
            bounds=skins[0].bounds;foreach(var skin in skins)bounds.Encapsulate(skin.bounds);
            visual.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            // Keep the visual wrapper rotation and offset outside the Animator hierarchy.
            int skinIndex=0;
            var characterShader=Shader.Find("District78/Character");
            if(!characterShader||!characterShader.isSupported||ShaderUtil.ShaderHasError(characterShader))characterShader=shader;
            foreach(var skin in skins)
            {
                D78CharacterShape.Build(skin,id,skinIndex++);
                var slots=skin.sharedMaterials;
                for(int i=0;i<slots.Length;i++)
                {
                    var src=slots[i];string source=src?src.name:"Default";
                    string key=Names[id]+"_"+name.Replace(" ","_")+"_"+source;
                    // Reuse material by clothing category rather than every resident.
                    key=Names[id]+"_"+jacket.name+"_"+source;
                    foreach(char ch in Path.GetInvalidFileNameChars())key=key.Replace(ch,'_');
                    string path="Assets/Materials/"+key+".mat";
                    var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
                    Color color=src&&src.HasProperty("_Color")?src.color:Color.white;
                    string lower=source.ToLowerInvariant();
                    if(lower.Contains("skin"))color=D78Art.C(0xc58c67);
                    else if(lower.Contains("hair"))color=D78Art.C(id%2==0?0x44332a:0x73583f);
                    else if(lower.Contains("shirt")||lower.Contains("dress")||lower.Contains("jacket"))color=jacket.color;
                    else if(lower.Contains("pants"))color=D78Art.C(0x39464d);
                    else if(lower.Contains("shoes"))color=D78Art.C(0xcfc3ab);
                    mat.shader=characterShader;mat.color=color;mat.mainTexture=src&&src.HasProperty("_MainTex")?src.mainTexture:null;
                    if(mat.HasProperty("_Fabric"))mat.SetFloat("_Fabric",lower.Contains("skin")||lower.Contains("hair")?0:.35f);
                    EditorUtility.SetDirty(mat);slots[i]=mat;
                }
                skin.sharedMaterials=slots;var boundsLocal=skin.localBounds;boundsLocal.Expand(boundsLocal.size*.65f);skin.localBounds=boundsLocal;
            }
            actor.jacket=skins[0];actor.bodyMeshes=skins;
            actor.baseBuild=id>=4?12:name=="Player"?22:name=="Rival"?35:name.Contains("Coach")?45:12+Mathf.Abs(name.GetHashCode()%26);
            foreach(var skin in skins)
            {
                int shape=skin.sharedMesh.GetBlendShapeIndex("D78_Athletic");
                if(shape>=0)skin.SetBlendShapeWeight(shape,actor.baseBuild);
            }
            actor.animator=model.GetComponent<Animator>();
            if(!actor.animator)actor.animator=model.AddComponent<Animator>();
            actor.animator.applyRootMotion=false;actor.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            foreach(var legacy in model.GetComponentsInChildren<Animation>(true))legacy.enabled=false;
            foreach(var other in model.GetComponentsInChildren<Animator>(true))if(other!=actor.animator)other.enabled=false;
            if(!Controllers.TryGetValue(id,out var controller))
            {
                controller=BuildController(id,actor,model);
                Controllers.Add(id,controller);
            }
            actor.animator.runtimeAnimatorController=controller;
            D78VisualDirection.ContactShadow(root.transform);
            return actor;
        }
        static AnimationClip ImportClip(int id,string suffix,bool loop)
        {
            var raw=AssetDatabase.LoadAllAssetsAtPath(PathFor(id)).OfType<AnimationClip>().FirstOrDefault(c=>!c.name.StartsWith("__",StringComparison.Ordinal)&&c.name.EndsWith("_"+suffix,StringComparison.OrdinalIgnoreCase));
            if(!raw)throw new InvalidOperationException("Missing imported animation "+suffix+" in "+Names[id]);
            var clip=Object.Instantiate(raw);clip.name=suffix;clip.legacy=false;
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=loop;AnimationUtility.SetAnimationClipSettings(clip,settings);
            return Store(clip,id,suffix);
        }
        internal static AnimationClip Store(AnimationClip clip,int id,string name)
        {
            string path="Assets/Animations/Characters/"+Names[id]+"_"+name+".anim";
            var old=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if(old){EditorUtility.CopySerialized(clip,old);Object.DestroyImmediate(clip);EditorUtility.SetDirty(old);return old;}
            AssetDatabase.CreateAsset(clip,path);return clip;
        }
        static RuntimeAnimatorController BuildController(int id,DistrictActor actor,GameObject model)
        {
            var clips=new Dictionary<string,AnimationClip>{
                {"Idle",ImportClip(id,"Idle",true)},{"Walk",ImportClip(id,"Walk",true)},{"Run",ImportClip(id,"Run",true)},{"Punch",ImportClip(id,"Punch",false)},
                {"Sit",ImportClip(id,"Sitting",true)},{"Clap",ImportClip(id,"Clapping",false)},{"Jump",ImportClip(id,"Jump",false)},{"Death",ImportClip(id,"Death",false)}
            };
            foreach(string action in new[]{"Pullups","Rope","Weights","Bag","Guard","Dodge","Hit","Carry","CarryWalk","Pickup","Drop","Clean","Repair","Kick"})
                clips[action]=Store(D78SportClips.Bake(actor,model.transform,action,clips["Walk"]),id,action);
            string path="Assets/Animations/Characters/"+Names[id]+".controller";
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if(!controller)controller=AnimatorController.CreateAnimatorControllerAtPath(path);
            var sm=controller.layers[0].stateMachine;
            foreach(var state in sm.states)sm.RemoveState(state.state);
            foreach(var oldTree in AssetDatabase.LoadAllAssetsAtPath(path).OfType<BlendTree>())Object.DestroyImmediate(oldTree,true);
            if(!controller.parameters.Any(p=>p.name=="MoveSpeed"))controller.AddParameter("MoveSpeed",AnimatorControllerParameterType.Float);
            int i=0;foreach(var pair in clips)
            {
                var state=sm.AddState(pair.Key,new Vector3(250+(i%4)*200,40+(i/4)*75));state.motion=pair.Value;state.writeDefaultValues=true;
                if(pair.Key=="Idle")sm.defaultState=state;i++;
            }
            // Alternate equivalent states so a new timed input can blend from the current pose.
            foreach(string sport in new[]{"Pullups","Weights","Rope","Bag"})
            {
                var repeat=sm.AddState(sport+"Repeat");repeat.motion=clips[sport];repeat.writeDefaultValues=true;
            }
            var locomotion=controller.CreateBlendTreeInController("Locomotion",out BlendTree tree,0);
            tree.blendType=BlendTreeType.Simple1D;tree.blendParameter="MoveSpeed";tree.useAutomaticThresholds=false;
            tree.AddChild(clips["Idle"],0f);tree.AddChild(clips["Walk"],2.5f);tree.AddChild(clips["Run"],5.7f);sm.defaultState=locomotion;
            EditorUtility.SetDirty(controller);return controller;
        }
    }
}
