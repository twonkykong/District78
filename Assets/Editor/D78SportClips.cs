using System.Linq;
using UnityEditor;
using UnityEngine;

namespace District78.Editor
{
    internal static class D78SportClips
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        public static AnimationClip Bake(DistrictActor a,Transform model,string action,AnimationClip unused)
        {
            var bones=model.GetComponentsInChildren<Transform>(true).Where(b=>b!=model).ToArray();
            var pos=bones.Select(b=>b.localPosition).ToArray();
            var rot=bones.Select(b=>b.localRotation).ToArray();
            var curves=new AnimationCurve[bones.Length,7];
            for(int i=0;i<bones.Length;i++)for(int j=0;j<7;j++)curves[i,j]=new AnimationCurve();
            float duration=action=="Idle"?2f:action=="Walk"||action=="CarryWalk" ? .86f:action=="Run" ? .58f:action=="Bike" ? .85f:action=="Pullups"?1.25f:action=="Weights"?1.1f:action=="Rope" ? .72f:action=="Bag" ? .85f:action=="Pickup"||action=="Drop"?1.1f:action=="Clean"||action=="Repair"?1.25f:action=="Punch" ? .56f:.85f;
            bool loop=action=="Idle"||action=="Walk"||action=="Run"||action=="CarryWalk"||action=="Carry"||action=="Guard"||action=="Clean"||action=="Repair"||action=="Sit"||action=="Bike";
            int samples=Mathf.CeilToInt(duration*30);
            var clip=new AnimationClip{name=action,frameRate=30,legacy=false};
            try
            {
                for(int frame=0;frame<=samples;frame++)
                {
                    for(int i=0;i<bones.Length;i++){bones[i].localPosition=pos[i];bones[i].localRotation=rot[i];}
                    float t=frame/(float)samples;
                    Pose(a,action,loop&&frame==samples?0:t);
                    for(int i=0;i<bones.Length;i++)
                    {
                        Vector3 p=bones[i].localPosition;Quaternion q=bones[i].localRotation;
                        float[] values={p.x,p.y,p.z,q.x,q.y,q.z,q.w};
                        for(int j=0;j<7;j++)curves[i,j].AddKey(t*duration,values[j]);
                    }
                }
            }
            finally{for(int i=0;i<bones.Length;i++){bones[i].localPosition=pos[i];bones[i].localRotation=rot[i];}}
            string[] properties={"m_LocalPosition.x","m_LocalPosition.y","m_LocalPosition.z","m_LocalRotation.x","m_LocalRotation.y","m_LocalRotation.z","m_LocalRotation.w"};
            for(int i=0;i<bones.Length;i++)
            {
                string path=AnimationUtility.CalculateTransformPath(bones[i],model);
                for(int j=0;j<7;j++)AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(path,typeof(Transform),properties[j]),curves[i,j]);
            }
            clip.EnsureQuaternionContinuity();
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=loop;AnimationUtility.SetAnimationClipSettings(clip,settings);return clip;
        }
        // Every target is authored in actor space; only rotations and the shared pelvis move.
        static void Pose(DistrictActor a,string action,float t)
        {
            if(action=="Drop"){action="Pickup";t=1-t;}
            float wave=Mathf.Sin(Mathf.PI*t),cycle=Mathf.Sin(2*Mathf.PI*t);
            Vector3 lf=V(-.13f,.095f,.015f),rf=V(.13f,.095f,.015f);
            Vector3 lh=V(-.37f,.825f,.025f),rh=V(.37f,.825f,.025f);
            float lift=-.025f,lean=0,twist=0;
            bool walk=action=="Walk"||action=="Run"||action=="CarryWalk";
            if(walk)
            {
                bool run=action=="Run";
                float stride=run ? .82f:.67f,stance=run ? .52f:.60f;
                lift=(run?-.095f:-.055f)+Mathf.Abs(cycle)*(run ? .045f:.025f);lean=run?11:3;twist=cycle*(run?8:5);
                Vector3 Foot(float phase,float side)
                {
                    phase=Mathf.Repeat(phase,1);
                    if(phase<stance)return V(side,.095f,Mathf.Lerp(stride*.5f,-stride*.5f,phase/stance));
                    float u=(phase-stance)/(1-stance);
                    return V(side,.095f+Mathf.Sin(u*Mathf.PI)*(run ? .20f:.11f),Mathf.Lerp(-stride*.5f,stride*.5f,Mathf.SmoothStep(0,1,u)));
                }
                lf=Foot(t,-.13f);rf=Foot(t+.5f,.13f);
                lh=V(-.37f,.85f,-cycle*(run ? .32f:.22f));rh=V(.37f,.85f,cycle*(run ? .32f:.22f));
            }
            if(action=="Idle")
            {
                lift=-.018f+Mathf.Sin(t*2*Mathf.PI)*.009f;
                lh.z=.04f+cycle*.012f;rh.z=.04f-cycle*.012f;
            }
            if(action=="Carry"||action=="CarryWalk"){lh=V(-.32f,1.06f,.49f);rh=V(.32f,1.06f,.49f);}
            else if(action=="Pullups")
            {
                lift=.12f+.37f*wave;lf=V(-.13f,.22f+lift,-.12f);rf=V(.13f,.22f+lift,-.12f);
                lh=V(-.32f,2.03f,.28f);rh=V(.32f,2.03f,.28f);lean=-5*wave;
            }
            else if(action=="Rope")
            {
                lift=.23f*wave-.025f;lf.y+=.23f*wave;rf.y+=.23f*wave;
                lh=V(-.49f,.95f+lift,.12f);rh=V(.49f,.95f+lift,.12f);
            }
            else if(action=="Weights")
            {
                lh=V(-.30f,.88f+.51f*wave,.36f);rh=V(.30f,.88f+.51f*wave,.36f);lift=-.045f*wave-.025f;
            }
            else if(action=="Bag"||action=="Punch"||action=="Guard")
            {
                float first=action=="Punch"?wave:action=="Bag"?Mathf.Sin(Mathf.Clamp01(t*2)*Mathf.PI):0;
                float second=action=="Bag"?Mathf.Sin(Mathf.Clamp01(t*2-1)*Mathf.PI):0;
                lh=V(-.26f,1.39f,.31f+first*.30f);rh=V(.26f,1.39f,.31f+second*.30f);
                lf.z=.13f;rf.z=-.15f;lift=-.065f;twist=(first-second)*12;lean=6;
            }
            else if(action=="Pickup")
            {
                lift=-.31f*wave-.025f;lean=35*wave;
                lh=V(-.30f,Mathf.Lerp(.85f,1.06f,t)-.61f*wave,Mathf.Lerp(.08f,.49f,t)+.16f*wave);
                rh=V(.30f,lh.y,lh.z);
            }
            else if(action=="Clean")
            {
                lift=-.07f;lean=12+5*cycle;twist=cycle*8;
                lh=V(-.15f+cycle*.17f,1.13f,.32f);rh=V(.12f+cycle*.17f,.71f,.42f);
            }
            else if(action=="Repair"){lift=-.13f;lean=21;lh=V(-.24f,.79f,.40f+cycle*.10f);rh=V(.24f,.75f,.41f-cycle*.10f);}
            else if(action=="Dodge"){lift=-.18f*wave-.025f;lean=19*wave;lh=V(-.27f,1.32f,.28f);rh=V(.27f,1.32f,.28f);}
            else if(action=="Hit"){lean=-22*wave;lh.z=-.13f*wave;rh.z=-.13f*wave;}
            else if(action=="Kick"){lift=-.05f;lean=-12*wave;rf=V(.13f,.095f+.48f*wave,.62f*wave);}
            else if(action=="Jump"){lift=.24f*wave;lf.y+=.24f*wave;rf.y+=.24f*wave;lh.y+=.25f*wave;rh.y+=.25f*wave;}
            else if(action=="Clap"){float c=Mathf.Abs(Mathf.Sin(t*3*Mathf.PI));lh=V(-.32f+.25f*c,1.35f,.34f);rh=V(.32f-.25f*c,1.35f,.34f);}
            else if(action=="Bike"){lift=-.10f;lean=16;lh=V(-.32f,1.10f,.58f);rh=V(.32f,1.10f,.58f);lf=V(-.13f,.39f+cycle*.16f,.10f+Mathf.Cos(t*Mathf.PI*2)*.16f);rf=V(.13f,.39f-cycle*.16f,.10f-Mathf.Cos(t*Mathf.PI*2)*.16f);}
            else if(action=="Sit"){lift=-.40f;lf.z=.33f;rf.z=.33f;lh=V(-.30f,.73f,.25f);rh=V(.30f,.73f,.25f);}
            else if(action=="Death"){lift=-.38f*wave;lean=55*wave;}
            a.hips.localPosition+=V(0,lift,0);
            a.torso.localRotation=Quaternion.Euler(lean,twist,0);
            Solve(a.leftLeg,a.leftShin,a.leftFoot,a.transform.TransformPoint(lf),a.transform.forward);
            Solve(a.rightLeg,a.rightShin,a.rightFoot,a.transform.TransformPoint(rf),a.transform.forward);
            a.leftFoot.rotation=a.transform.rotation;a.rightFoot.rotation=a.transform.rotation;
            Vector3 lp=-a.transform.right-a.transform.up*.25f,rp=a.transform.right-a.transform.up*.25f;
            if(action=="Pullups"){lp=-a.transform.right-a.transform.forward*.45f;rp=a.transform.right-a.transform.forward*.45f;}
            Solve(a.leftArm,a.leftForearm,a.leftHand,a.transform.TransformPoint(lh),lp);
            Solve(a.rightArm,a.rightForearm,a.rightHand,a.transform.TransformPoint(rh),rp);
        }
        static void Rotate(Transform bone,Transform child,Vector3 direction)
        {
            Vector3 current=child.position-bone.position;
            if(current.sqrMagnitude>.000001f&&direction.sqrMagnitude>.000001f)bone.rotation=Quaternion.FromToRotation(current,direction)*bone.rotation;
        }
        static void Solve(Transform upper,Transform lower,Transform end,Vector3 target,Vector3 pole)
        {
            Vector3 start=upper.position,delta=target-start;
            float a=Vector3.Distance(start,lower.position),b=Vector3.Distance(lower.position,end.position);
            if(a<.001f||b<.001f||delta.sqrMagnitude<.000001f)return;
            float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);Vector3 dir=delta.normalized;
            Vector3 bend=Vector3.ProjectOnPlane(pole,dir).normalized;
            if(bend.sqrMagnitude<.01f)bend=Vector3.Cross(dir,Vector3.up).normalized;
            if(bend.sqrMagnitude<.01f)bend=Vector3.right;
            float x=(a*a+d*d-b*b)/(2*d),y=Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
            Rotate(upper,lower,dir*x+bend*y);Rotate(lower,end,start+dir*d-lower.position);
        }
    }
}
