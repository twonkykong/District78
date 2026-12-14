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
        }
        public static DistrictActor Create(string name,Material jacket,bool female,int variant,Shader shader)
        {
            int id=variant>=0?Mathf.Clamp(variant,0,Names.Length-1):female?4:name=="Player"?0:name.Contains("Coach")?3:name=="Rival"?2:1;
            var root=new GameObject(name);
            var visual=new GameObject("Character Visual");visual.transform.SetParent(root.transform,false);
            var model=new GameObject("Cartoon Rig");model.transform.SetParent(visual.transform,false);
            var actor=root.AddComponent<DistrictActor>();actor.visual=visual.transform;
            // All joints use metres, unit scale and a known hierarchy. No FBX transform curves or bind offsets.
            Transform Joint(string n,Transform parent,float x,float y,float z)
            {
                var joint=new GameObject(n).transform;joint.SetParent(parent,false);joint.localPosition=new Vector3(x,y,z);return joint;
            }
            actor.hips=Joint("Hips",model.transform,0,.94f,0);
            actor.torso=Joint("Torso",actor.hips,0,.12f,0);
            Joint("Head",actor.torso,0,.69f,0);
            actor.leftArm=Joint("UpperArm.L",actor.torso,-.285f,.39f,0);
            actor.rightArm=Joint("UpperArm.R",actor.torso,.285f,.39f,0);
            actor.leftForearm=Joint("LowerArm.L",actor.leftArm,-.063f,-.31f,0);
            actor.rightForearm=Joint("LowerArm.R",actor.rightArm,.063f,-.31f,0);
            actor.leftHand=Joint("MiddleHand.L",actor.leftForearm,-.032f,-.30f,.015f);
            actor.rightHand=Joint("MiddleHand.R",actor.rightForearm,.032f,-.30f,.015f);
            actor.leftLeg=Joint("UpperLeg.L",actor.hips,-.113f,-.045f,0);
            actor.rightLeg=Joint("UpperLeg.R",actor.hips,.113f,-.045f,0);
            actor.leftShin=Joint("LowerLeg.L",actor.leftLeg,0,-.405f,.01f);
            actor.rightShin=Joint("LowerLeg.R",actor.rightLeg,0,-.405f,.01f);
            actor.leftFoot=Joint("Foot.L",actor.leftShin,0,-.395f,-.01f);
            actor.rightFoot=Joint("Foot.R",actor.rightShin,0,-.395f,-.01f);
            actor.skinnedRig=true;
            actor.baseBuild=id>=4?12:name=="Player"?18:name=="Rival"?35:name.Contains("Coach")?45:24;
            actor.animator=model.AddComponent<Animator>();
            actor.animator.applyRootMotion=false;actor.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            if(!Controllers.TryGetValue(0,out var controller))
            {
                controller=BuildController(0,actor,model);
                Controllers.Add(0,controller);
            }
            actor.animator.runtimeAnimatorController=controller;
            D78CartoonPeople.Build(actor,model.transform,id,name,jacket);
            D78VisualDirection.ContactShadow(root.transform);
            return actor;
        }
        internal static AnimationClip Store(AnimationClip clip,int id,string name)
        {
            string path="Assets/Animations/Characters/"+"CartoonRig10_"+Names[id]+"_"+name+".anim";
            var old=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if(old){EditorUtility.CopySerialized(clip,old);Object.DestroyImmediate(clip);EditorUtility.SetDirty(old);return old;}
            AssetDatabase.CreateAsset(clip,path);return clip;
        }
        static RuntimeAnimatorController BuildController(int id,DistrictActor actor,GameObject model)
        {
            var clips=new Dictionary<string,AnimationClip>();
            foreach(string action in new[]{"Idle","Walk","Run","Punch","Sit","Clap","Jump","Death","Pullups","Rope","Weights","Bag","Guard","Dodge","Hit","Carry","CarryWalk","Pickup","Drop","Clean","Repair","Kick","Bike"})
                clips[action]=Store(D78SportClips.Bake(actor,model.transform,action,null),id,action);
            string path="Assets/Animations/Characters/"+"CartoonRig10_"+Names[id]+".controller";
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
            tree.AddChild(clips["Idle"],0f);tree.AddChild(clips["Walk"],1.45f);tree.AddChild(clips["Run"],3.8f);sm.defaultState=locomotion;
            EditorUtility.SetDirty(controller);return controller;
        }
    }
}
