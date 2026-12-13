using System.Collections.Generic;
using UnityEngine;

namespace District78
{
    public sealed class DistrictActor : MonoBehaviour
    {
        public Transform visual, leftArm, rightArm, leftLeg, rightLeg, torso;
        public Transform leftForearm,rightForearm,leftShin,rightShin,leftHand,rightHand,leftFoot,rightFoot;
        public Renderer jacket;
        public bool skinnedRig, inFight, carrying;
        public bool IsExercising=>station!=null;
        DistrictSpot station;
        float phase, attack, exercise, dodge, react;
        int punchSide;
        Vector3 torsoScale;
        Quaternion[] rest;
        Transform[] bones;
        Vector3 equipmentStart;
        Quaternion equipmentRotation;
        void Awake(){InitializeRig();}
        public void InitializeRig()
        {
            if(rest!=null)return;
            bones=new[]{torso,leftArm,rightArm,leftForearm,rightForearm,leftLeg,rightLeg,leftShin,rightShin,leftHand,rightHand,leftFoot,rightFoot};
            rest=new Quaternion[bones.Length];for(int i=0;i<bones.Length;i++)if(bones[i])rest[i]=bones[i].localRotation;
            if(torso)torsoScale=torso.localScale;
        }
        public void Strike(){attack=1;punchSide=1-punchSide;}
        public void React()=>react=1;
        public void Dodge()=>dodge=1;
        public void Exercise()=>exercise=1;
        public void BeginExercise(DistrictSpot spot)
        {
            station=spot;exercise=0;
            if(spot.equipment){equipmentStart=spot.equipment.position;equipmentRotation=spot.equipment.rotation;}
            if(spot.rope)spot.rope.enabled=true;
        }
        public void EndExercise()
        {
            if(station&&station.rope)station.rope.enabled=false;
            station=null;exercise=0;if(visual)visual.localPosition=Vector3.zero;
        }
        public void Shape(int strength)
        {
            InitializeRig();
            // Avoid stretching the whole skeleton and separating clothing geometry.
            if(torso)torso.localScale=torsoScale;
        }
        public void Animate(float speed,bool guard=false)
        {
            InitializeRig();
            float dt=Application.isPlaying?Time.deltaTime:0;
            phase+=dt*(speed>.1f?7.5f:2);
            float duration=station&&station.kind==SpotKind.Pullups?1.0f:station&&station.kind==SpotKind.Weights ? .9f : .62f;
            float hit=attack>0?Mathf.Sin((1-attack)*Mathf.PI):0;
            float rep=exercise>0?Mathf.Sin((1-exercise)*Mathf.PI):0;
            float dip=dodge>0?Mathf.Sin((1-dodge)*Mathf.PI):0;
            float recoil=react>0?Mathf.Sin((1-react)*Mathf.PI):0;
            attack=Mathf.Max(0,attack-dt*2.35f);exercise=Mathf.Max(0,exercise-dt/duration);
            dodge=Mathf.Max(0,dodge-dt*2.5f);react=Mathf.Max(0,react-dt*3.4f);
            float swing=Mathf.Sin(phase)*Mathf.Clamp01(speed/3);
            if(!skinnedRig)
            {
                if(leftArm)leftArm.localRotation=Quaternion.Euler(-swing*25,0,7);
                if(rightArm)rightArm.localRotation=Quaternion.Euler(swing*25-hit*65,0,-7);
                if(leftLeg)leftLeg.localRotation=Quaternion.Euler(swing*29,0,0);
                if(rightLeg)rightLeg.localRotation=Quaternion.Euler(-swing*29,0,0);
                return;
            }
            // Reconstruct from the bind pose every frame; no accumulated twist or drifting bones.
            for(int i=0;i<bones.Length;i++)if(bones[i])bones[i].localRotation=rest[i];
            if(visual)visual.localPosition=Vector3.up*(Mathf.Abs(swing)*.025f);
            if(station){ExercisePose(rep);return;}
            Vector3 left=new Vector3(-.14f,-1,-swing*.45f),right=new Vector3(.14f,-1,swing*.45f);
            if(inFight||guard||carrying)
            {
                if(visual)visual.localPosition=Vector3.up*(carrying?0:-.06f-.13f*dip);
                if(torso)torso.rotation=Quaternion.AngleAxis((punchSide==0?-1:1)*hit*22,transform.up)*Quaternion.AngleAxis(-recoil*12+dip*17,transform.right)*torso.rotation;
                Vector3 lTarget=new Vector3(-.24f,1.54f,.34f),rTarget=new Vector3(.24f,1.48f,.32f);
                if(carrying){lTarget=new Vector3(-.31f,1.06f,.55f);rTarget=new Vector3(.31f,1.06f,.55f);}
                else if(hit>0){if(punchSide==0)lTarget=Vector3.Lerp(lTarget,new Vector3(-.08f,1.52f,.85f),hit);else rTarget=Vector3.Lerp(rTarget,new Vector3(.08f,1.52f,.85f),hit);}
                HandTarget(leftArm,leftForearm,leftHand,transform.TransformPoint(lTarget),-transform.right-transform.up*.45f);
                HandTarget(rightArm,rightForearm,rightHand,transform.TransformPoint(rTarget),transform.right-transform.up*.45f);
                Aim(leftLeg,leftShin,new Vector3(-.12f,-1,.18f+swing*.25f));Aim(rightLeg,rightShin,new Vector3(.12f,-1,-.20f-swing*.25f));
                Aim(leftShin,leftFoot,new Vector3(0,-1,-.14f-dip*.4f));Aim(rightShin,rightFoot,new Vector3(0,-1,-.14f-dip*.4f));
                return;
            }
            Aim(leftArm,leftForearm,left);Aim(rightArm,rightForearm,right);
            Aim(leftForearm,leftHand,left+Vector3.forward*.14f);Aim(rightForearm,rightHand,right+Vector3.forward*.14f);
            Aim(leftLeg,leftShin,new Vector3(-.025f,-1,swing*.38f));Aim(rightLeg,rightShin,new Vector3(.025f,-1,-swing*.38f));
            Aim(leftShin,leftFoot,new Vector3(0,-1,-Mathf.Max(0,-swing)*.47f));Aim(rightShin,rightFoot,new Vector3(0,-1,-Mathf.Max(0,swing)*.47f));
        }
        void ExercisePose(float rep)
        {
            if(station.kind==SpotKind.Pullups&&station.leftGrip&&station.rightGrip)
            {
                if(visual)visual.localPosition=Vector3.up*(.08f+rep*.43f);
                Aim(leftLeg,leftShin,new Vector3(0,-1,.08f));Aim(rightLeg,rightShin,new Vector3(0,-1,.08f));
                Aim(leftShin,leftFoot,new Vector3(0,-1,-.35f));Aim(rightShin,rightFoot,new Vector3(0,-1,-.35f));
                HandTarget(leftArm,leftForearm,leftHand,station.leftGrip.position,-transform.right-transform.forward*.35f);
                HandTarget(rightArm,rightForearm,rightHand,station.rightGrip.position,transform.right-transform.forward*.35f);
            }
            else if(station.kind==SpotKind.Weights&&station.equipment)
            {
                station.equipment.position=transform.TransformPoint(new Vector3(0,.94f+rep*.45f,.34f+rep*.05f));
                HandTarget(leftArm,leftForearm,leftHand,station.leftGrip.position,-transform.up-transform.right*.5f);
                HandTarget(rightArm,rightForearm,rightHand,station.rightGrip.position,-transform.up+transform.right*.5f);
            }
            else if(station.kind==SpotKind.Bag)
            {
                if(rep>.01f&&station.equipment)station.equipment.rotation=equipmentRotation*Quaternion.Euler(rep*12,0,0);
                Vector3 left=transform.TransformPoint(new Vector3(-.18f,1.48f,.37f+rep*.28f));
                Vector3 right=transform.TransformPoint(new Vector3(.18f,1.48f,.38f));
                HandTarget(leftArm,leftForearm,leftHand,left,-transform.right-transform.up);
                HandTarget(rightArm,rightForearm,rightHand,right,transform.right-transform.up);
                Aim(leftLeg,leftShin,new Vector3(-.1f,-1,.18f));Aim(rightLeg,rightShin,new Vector3(.1f,-1,-.18f));
            }
            else if(station.kind==SpotKind.Rope)
            {
                float angle=(1-exercise)*Mathf.PI*2;
                if(visual)visual.localPosition=Vector3.up*(rep*.20f);
                HandTarget(leftArm,leftForearm,leftHand,transform.TransformPoint(new Vector3(-.48f,.97f,.15f)), -transform.right);
                HandTarget(rightArm,rightForearm,rightHand,transform.TransformPoint(new Vector3(.48f,.97f,.15f)), transform.right);
                Aim(leftLeg,leftShin,new Vector3(0,-1,rep*.12f));Aim(rightLeg,rightShin,new Vector3(0,-1,rep*.12f));
                Aim(leftShin,leftFoot,new Vector3(0,-1,-rep*.35f));Aim(rightShin,rightFoot,new Vector3(0,-1,-rep*.35f));
                if(station.rope)
                {
                    Vector3 l=leftHand.position,r=rightHand.position;
                    for(int i=0;i<station.rope.positionCount;i++){float t=i/(float)(station.rope.positionCount-1),arc=Mathf.Sin(t*Mathf.PI);station.rope.SetPosition(i,Vector3.Lerp(l,r,t)+(transform.up*Mathf.Cos(angle)+transform.forward*Mathf.Sin(angle))*arc*1.03f);}
                }
            }
        }
        void HandTarget(Transform upper,Transform lower,Transform hand,Vector3 target,Vector3 pole)
        {
            if(!upper||!lower||!hand)return;
            Vector3 start=upper.position,delta=target-start;
            float a=Vector3.Distance(start,lower.position),b=Vector3.Distance(lower.position,hand.position);
            if(a<.001f||b<.001f||delta.sqrMagnitude<.000001f)return;
            float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);
            Vector3 dir=delta.normalized;Vector3 bend=Vector3.ProjectOnPlane(pole,dir).normalized;
            if(bend.sqrMagnitude<.01f)bend=Vector3.Cross(dir,transform.forward).normalized;
            float x=(a*a+d*d-b*b)/(2*d),y=Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
            Vector3 elbow=start+dir*x+bend*y;
            RotateToward(upper,lower,elbow-upper.position);
            RotateToward(lower,hand,start+dir*d-lower.position);
        }
        static void RotateToward(Transform bone,Transform child,Vector3 direction)
        {
            Vector3 current=child.position-bone.position;
            if(current.sqrMagnitude>.000001f&&direction.sqrMagnitude>.000001f)bone.rotation=Quaternion.FromToRotation(current,direction)*bone.rotation;
        }
        void Aim(Transform bone,Transform child,Vector3 direction)
        {
            if(bone&&child)RotateToward(bone,child,transform.TransformDirection(direction));
        }
    }
}
