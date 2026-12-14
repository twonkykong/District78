using System.Linq;
using UnityEditor;
using UnityEngine;

namespace District78.Editor
{
    // Bakes deterministic, original keyframes into editable AnimationClip assets.
    // No runtime bone rotation or competing animation system.
    internal static class D78SportClips
    {
        public static AnimationClip Bake(DistrictActor a,Transform model,string action,AnimationClip walk)
        {
            // Include the complete imported hierarchy (including toes and finger joints).
            var bones=model.GetComponentsInChildren<Transform>(true).Where(b=>b!=model).ToArray();
            var toes=bones.Where(b=>b.name.ToLowerInvariant().Contains("toe")).ToArray();
            var toeFeet=toes.Select(b=>b.name.EndsWith(".L")||b.name.ToLowerInvariant().Contains("left")?a.leftFoot:b.name.EndsWith(".R")||b.name.ToLowerInvariant().Contains("right")?a.rightFoot:null).ToArray();
            var toeOffsets=new Vector3[toes.Length];var toeRotations=new Quaternion[toes.Length];
            Vector3 modelPosition=model.localPosition,modelScale=model.localScale;Quaternion modelRotation=model.localRotation;
            var positions=new Vector3[bones.Length];var rotations=new Quaternion[bones.Length];var scales=new Vector3[bones.Length];
            var curves=new AnimationCurve[bones.Length,7];
            for(int i=0;i<bones.Length;i++)
            {
                positions[i]=bones[i].localPosition;rotations[i]=bones[i].localRotation;scales[i]=bones[i].localScale;
                for(int j=0;j<7;j++)curves[i,j]=new AnimationCurve();
            }
            float duration=action=="CarryWalk"&&walk?walk.length:action=="Pullups"?1.25f:action=="Weights"?1.10f:action=="Bag" ? .85f:action=="Rope" ? .72f:action=="Pickup"||action=="Drop"?1.10f:action=="Clean"||action=="Repair"?1.3f:.8f;
            int samples=Mathf.CeilToInt(duration*30);
            var clip=new AnimationClip{name=action,frameRate=30,legacy=false};
            try
            {
                for(int frame=0;frame<=samples;frame++)
                {
                    float t=frame/(float)samples;
                    for(int i=0;i<bones.Length;i++){bones[i].localPosition=positions[i];bones[i].localRotation=rotations[i];bones[i].localScale=scales[i];}
                    model.localPosition=modelPosition;model.localRotation=modelRotation;model.localScale=modelScale;
                    if(action=="CarryWalk"&&walk)
                    {
                        walk.SampleAnimation(model.gameObject,frame==samples?0:Mathf.Min(t*duration,Mathf.Max(0,walk.length-.0001f)));
                        model.localPosition=modelPosition;model.localRotation=modelRotation;model.localScale=modelScale;
                    }
                    for(int i=0;i<toes.Length;i++)if(toeFeet[i])
                    {toeOffsets[i]=toeFeet[i].InverseTransformPoint(toes[i].position);toeRotations[i]=Quaternion.Inverse(toeFeet[i].rotation)*toes[i].rotation;}
                    // Non-looping repetitions have identical beginning/end ready poses.
                    float poseTime=frame==samples&&(action=="Pullups"||action=="Weights"||action=="Bag"||action=="Rope"||action=="Clean"||action=="Repair")?0:t;
                    Pose(a,action,poseTime);
                    if(action!="CarryWalk")for(int i=0;i<toes.Length;i++)if(toeFeet[i]&&!toes[i].IsChildOf(toeFeet[i]))
                    {toes[i].position=toeFeet[i].TransformPoint(toeOffsets[i]);toes[i].rotation=toeFeet[i].rotation*toeRotations[i];}
                    for(int i=0;i<bones.Length;i++)
                    {
                        var p=bones[i].localPosition;var q=bones[i].localRotation;float time=t*duration;
                        float[] values={p.x,p.y,p.z,q.x,q.y,q.z,q.w};
                        for(int j=0;j<7;j++)curves[i,j].AddKey(time,values[j]);
                    }
                }
            }
            finally{for(int i=0;i<bones.Length;i++){bones[i].localPosition=positions[i];bones[i].localRotation=rotations[i];bones[i].localScale=scales[i];}model.localPosition=modelPosition;model.localRotation=modelRotation;model.localScale=modelScale;}
            string[] properties={"m_LocalPosition.x","m_LocalPosition.y","m_LocalPosition.z","m_LocalRotation.x","m_LocalRotation.y","m_LocalRotation.z","m_LocalRotation.w"};
            for(int i=0;i<bones.Length;i++)
            {
                string path=AnimationUtility.CalculateTransformPath(bones[i],model);
                for(int j=0;j<7;j++)AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(path,typeof(Transform),properties[j]),curves[i,j]);
            }
            clip.EnsureQuaternionContinuity();
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=action=="Guard"||action=="Carry"||action=="CarryWalk"||action=="Clean"||action=="Repair";AnimationUtility.SetAnimationClipSettings(clip,settings);
            return clip;
        }
        static void Pose(DistrictActor a,string action,float t)
        {
            if(action=="Drop"){action="Pickup";t=1-t;}
            float wave=Mathf.Sin(t*Mathf.PI),stride=Mathf.Sin(t*2*Mathf.PI);
            Vector3 leftFootStart=a.leftFoot.position,rightFootStart=a.rightFoot.position;
            Quaternion leftFootRotation=a.leftFoot.rotation,rightFootRotation=a.rightFoot.rotation;
            Vector3 left=new Vector3(-.25f,1.42f,.34f),right=new Vector3(.25f,1.42f,.34f);
            Vector3 leftPole=-a.transform.right-a.transform.up*.5f,rightPole=a.transform.right-a.transform.up*.5f;
            float lift=0,lean=0;
            if(action=="Pullups")
            {
                lift=.11f+wave*.40f;left=new Vector3(-.32f,2.03f,.28f);right=new Vector3(.32f,2.03f,.28f);
                leftPole=-a.transform.right-a.transform.forward*.45f;rightPole=a.transform.right-a.transform.forward*.45f;
            }
            else if(action=="Weights")
            {
                left=new Vector3(-.30f,.93f+wave*.46f,.40f-wave*.06f);right=new Vector3(.30f,.93f+wave*.46f,.40f-wave*.06f);
            }
            else if(action=="Rope")
            {
                lift=.24f*wave;left=new Vector3(-.47f,.96f+lift,.14f);right=new Vector3(.47f,.96f+lift,.14f);
            }
            else if(action=="Bag")
            {
                float first=Mathf.Sin(Mathf.Clamp01(t*2)*Mathf.PI),second=Mathf.Sin(Mathf.Clamp01(t*2-1)*Mathf.PI);
                left.z+=first*.44f;right.z+=second*.44f;lean=(first-second)*7;
            }
            else if(action=="Carry"||action=="CarryWalk")
            {
                left=new Vector3(-.30f,1.06f,.55f);right=new Vector3(.30f,1.06f,.55f);
                // Keep the original imported hips, knees, ankles and toes during carrying.
                Solve(a.leftArm,a.leftForearm,a.leftHand,a.transform.TransformPoint(left),leftPole);
                Solve(a.rightArm,a.rightForearm,a.rightHand,a.transform.TransformPoint(right),rightPole);
                return;
            }
            else if(action=="Kick"){lean=-12*wave;left.z+=.08f*wave;right.z-=.12f*wave;}
            else if(action=="Dodge"){lift=-.19f*wave;lean=20*wave;left.y-=.14f*wave;right.y-=.14f*wave;}
            else if(action=="Hit"){lean=-23*wave;left.z-=.18f*wave;right.z-=.18f*wave;}
            else if(action=="Pickup")
            {
                lift=-.30f*wave;lean=38*wave;
                float reach=Mathf.SmoothStep(0,1,t);
                left=new Vector3(-.30f,Mathf.Lerp(.96f,1.06f,reach)-.67f*wave,Mathf.Lerp(.28f,.55f,reach)+.12f*wave);
                right=new Vector3(.30f,left.y,left.z);
            }
            else if(action=="Clean")
            {
                lift=-.06f;lean=10+6*stride;
                float sweep=stride*.19f;
                left=new Vector3(-.13f+sweep,1.10f,.31f);
                right=new Vector3(.09f+sweep,.70f,.42f);
            }
            else if(action=="Repair"){lift=-.12f;lean=18;left=new Vector3(-.25f,.85f,.48f+stride*.16f);right=new Vector3(.2f,.7f,.5f+stride*.16f);}
            else {left.y+=.035f*wave;right.y+=.035f*wave;}
            a.hips.position+=a.transform.up*lift;
            a.torso.rotation=Quaternion.AngleAxis(lean,a.transform.right)*a.torso.rotation;
            float leg=action=="CarryWalk"?stride*.36f:0;
            Aim(a,a.leftLeg,a.leftShin,new Vector3(-.035f,-1,leg+(action=="Pullups" ? .16f:0)));
            Aim(a,a.rightLeg,a.rightShin,action=="Kick"?new Vector3(.05f,-1+wave*.85f,wave*.85f):new Vector3(.035f,-1,-leg+(action=="Pullups" ? .16f:0)));
            Aim(a,a.leftShin,a.leftFoot,new Vector3(0,-1,-Mathf.Max(0,-leg)*.6f-(action=="Pullups" ? .38f:0)));
            Aim(a,a.rightShin,a.rightFoot,new Vector3(0,-1,-Mathf.Max(0,leg)*.6f-(action=="Pullups" ? .38f:0)));
            if(action=="Pickup"||action=="Clean"||action=="Repair"||action=="Dodge"||action=="Weights"||action=="Bag")
            {
                Solve(a.leftLeg,a.leftShin,a.leftFoot,leftFootStart,a.transform.forward);
                Solve(a.rightLeg,a.rightShin,a.rightFoot,rightFootStart,a.transform.forward);
                a.leftFoot.rotation=leftFootRotation;a.rightFoot.rotation=rightFootRotation;
            }
            Solve(a.leftArm,a.leftForearm,a.leftHand,a.transform.TransformPoint(left),leftPole);
            Solve(a.rightArm,a.rightForearm,a.rightHand,a.transform.TransformPoint(right),rightPole);
        }
        static void Aim(DistrictActor a,Transform bone,Transform child,Vector3 direction)=>Rotate(bone,child,a.transform.TransformDirection(direction));
        static void Rotate(Transform bone,Transform child,Vector3 direction)
        {
            Vector3 current=child.position-bone.position;if(current.sqrMagnitude>.000001f&&direction.sqrMagnitude>.000001f)bone.rotation=Quaternion.FromToRotation(current,direction)*bone.rotation;
        }
        static void Solve(Transform upper,Transform lower,Transform hand,Vector3 target,Vector3 pole)
        {
            Vector3 start=upper.position,delta=target-start;
            float a=Vector3.Distance(start,lower.position),b=Vector3.Distance(lower.position,hand.position);
            if(a<.001f||b<.001f||delta.sqrMagnitude<.000001f)return;
            float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);Vector3 dir=delta.normalized;
            Vector3 bend=Vector3.ProjectOnPlane(pole,dir).normalized;if(bend.sqrMagnitude<.01f)bend=Vector3.Cross(dir,Vector3.up).normalized;
            float x=(a*a+d*d-b*b)/(2*d),y=Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
            Rotate(upper,lower,dir*x+bend*y);Rotate(lower,hand,start+dir*d-lower.position);
        }
    }
}
