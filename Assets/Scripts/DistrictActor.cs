using System.Collections.Generic;
using UnityEngine;

namespace District78
{
    public sealed class DistrictActor : MonoBehaviour
    {
        public Transform visual, leftArm,rightArm,leftLeg,rightLeg,torso,hips;
        public Transform leftForearm,rightForearm,leftShin,rightShin,leftHand,rightHand,leftFoot,rightFoot;
        public Renderer jacket;
        public SkinnedMeshRenderer[] bodyMeshes;
        public Transform[] cartoonGrowth;
        public Vector3[] cartoonRestScale;
        public Renderer[] cartoonClothing;
        public GameObject[] hairStyles;
        public float baseBuild=22;
        float shapeTarget=-1,shapeCurrent;
        public Animator animator;
        public Transform broom;
        bool alternateRep;
        public float ActionDuration(string name)=>Duration(name);
        public bool skinnedRig,inFight,carrying,riding;
        public bool IsExercising=>station!=null;
        public SpotKind? ExerciseKind=>station?station.kind:(SpotKind?)null;
        DistrictSpot station;
        string state="";
        float actionEnd,repStart,repEnd;
        Quaternion equipmentRotation;
        Vector3 equipmentStart;
        readonly Dictionary<string,float> durations=new Dictionary<string,float>();
        public float PunchDuration=>Mathf.Max(.45f,Duration("Punch"));
        public float PunchImpact=>PunchDuration*.38f;
        public float RepetitionDuration=>station?Duration(SportState())+.04f:1f;
        void Awake(){InitializeRig();}
        public void InitializeRig()
        {
            if(!animator)animator=GetComponentInChildren<Animator>(true);
            if(!animator||!animator.runtimeAnimatorController)return;
            foreach(var clip in animator.runtimeAnimatorController.animationClips)if(clip)durations[clip.name]=clip.length;
        }
        float Duration(string name)=>durations.TryGetValue(name,out float length)?Mathf.Max(.1f,length):1f;
        string SportState()=>station.kind==SpotKind.Speed?"Run":station.kind==SpotKind.Pullups?"Pullups":station.kind==SpotKind.Rope?"Rope":station.kind==SpotKind.Bag?"Bag":"Weights";
        void State(string name,bool restart=false,float blend=.12f)
        {
            if(!animator||!animator.isActiveAndEnabled)return;
            if(!restart&&state==name)return;
            state=name;animator.speed=1;
            if(restart||blend<=0)animator.Play(name,0,0);
            else animator.CrossFadeInFixedTime(name,blend,0,0);
        }
        public void Strike(){State("Punch",true);actionEnd=Time.time+PunchDuration;}
        public void React(){State("Hit",true);actionEnd=Time.time+Duration("Hit");}
        public void Dodge(){State("Dodge",true);actionEnd=Time.time+Duration("Dodge");}
        public void Gesture(string name,float seconds=0)
        {
            if(animator&&animator.isActiveAndEnabled){animator.speed=1;state=name;animator.CrossFadeInFixedTime(name,.10f,0,0);}
            actionEnd=Time.time+Mathf.Max(Duration(name),seconds);
            if(broom)broom.gameObject.SetActive(name=="Clean");
        }
        public void CancelGesture()
        {
            actionEnd=0;state="";if(broom)broom.gameObject.SetActive(false);
        }
        public void Exercise()
        {
            if(!station)return;
            if(station.kind==SpotKind.Speed){if(animator){animator.speed=1.35f;State("Run");animator.speed=1.35f;}return;}
            repStart=Time.time;repEnd=repStart+Duration(SportState());
            alternateRep=!alternateRep;
            string next=SportState()+(alternateRep?"Repeat":"");
            if(animator&&animator.isActiveAndEnabled)
            {
                animator.speed=1;state=next;animator.CrossFadeInFixedTime(next,.10f,0,0);
            }
        }
        public void BeginExercise(DistrictSpot spot)
        {
            station=spot;actionEnd=0;repStart=repEnd=0;alternateRep=false;
            if(spot.equipment){equipmentStart=spot.equipment.position;equipmentRotation=spot.equipment.rotation;}
            if(spot.rope)spot.rope.enabled=true;
            State(SportState(),true,0);
            if(animator){animator.Update(0);animator.speed=spot.kind==SpotKind.Speed?1.2f:0;}
        }
        public void EndExercise()
        {
            if(station&&station.rope)station.rope.enabled=false;
            if(station&&station.equipment){station.equipment.position=equipmentStart;station.equipment.rotation=equipmentRotation;}
            station=null;repEnd=0;actionEnd=0;State("Idle",true);
        }
        public void Shape(int strength)
        {
            // No bone scaling: mesh blend shape preserves all hand/foot targets.
            shapeTarget=Mathf.Lerp(baseBuild,100,Mathf.SmoothStep(0,1,Mathf.Clamp01((strength-10)/190f)));
            if(shapeCurrent==0){shapeCurrent=shapeTarget;ApplyShape();}
        }
        void ApplyShape()
        {
            if(cartoonGrowth!=null&&cartoonRestScale!=null)
            {
                float build=shapeCurrent*.01f;
                for(int i=0;i<cartoonGrowth.Length&&i<cartoonRestScale.Length;i++)
                {
                    if(!cartoonGrowth[i])continue;
                    cartoonGrowth[i].localScale=Vector3.Scale(cartoonRestScale[i],new Vector3(1+build*.53f,1,1+build*.48f));
                }
            }
            if(bodyMeshes==null)return;
            foreach(var skin in bodyMeshes)
            {
                if(!skin||!skin.sharedMesh)continue;
                int index=skin.sharedMesh.GetBlendShapeIndex("D78_Athletic");
                if(index>=0)skin.SetBlendShapeWeight(index,shapeCurrent);
            }
        }
        public void ApplyAppearance(int clothes,int hair)
        {
            Color[] colors={new Color32(36,95,196,255),new Color32(32,176,158,255),new Color32(219,51,43,255),new Color32(160,105,211,255),new Color32(226,168,39,255)};
            if(cartoonClothing!=null){var block=new MaterialPropertyBlock();foreach(var part in cartoonClothing){if(!part)continue;part.GetPropertyBlock(block);block.SetColor("_Color",colors[Mathf.Clamp(clothes,0,colors.Length-1)]);part.SetPropertyBlock(block);}}
            if(hairStyles!=null)for(int i=0;i<hairStyles.Length;i++)if(hairStyles[i])hairStyles[i].SetActive(i==Mathf.Clamp(hair,0,hairStyles.Length-1));
        }
        public void SetCartoonOutfit(bool purchased)
        {
            if(cartoonClothing==null)return;
            var block=new MaterialPropertyBlock();
            foreach(var part in cartoonClothing)
            {
                if(!part)continue;
                part.GetPropertyBlock(block);block.SetColor("_Color",purchased?new Color32(32,176,158,255):new Color32(36,95,196,255));part.SetPropertyBlock(block);
            }
        }
        void Update()
        {
            if(shapeTarget<0||Mathf.Abs(shapeCurrent-shapeTarget)<.05f)return;
            shapeCurrent=Mathf.MoveTowards(shapeCurrent,shapeTarget,Time.deltaTime*55);ApplyShape();
        }
        public void Animate(float speed,bool guard=false)
        {
            if(!animator)return;
            if(riding){if(state!="Bike"){State("Bike",true,0);animator.Update(0);}animator.speed=speed>.12f?Mathf.Clamp(speed/8f,.55f,1.65f):0;return;}
            if(station)
            {
                if(repEnd>0&&Time.time>=repEnd)
                {
                    repEnd=0;animator.Play(state,0,1f);animator.Update(0);animator.speed=0;
                }
                return;
            }
            if(Time.time<actionEnd)return;
            if(broom&&broom.gameObject.activeSelf)broom.gameObject.SetActive(false);
            if(carrying)
            {
                State(speed>.12f?"CarryWalk":"Carry");
                if(state=="CarryWalk")animator.speed=Mathf.Clamp(speed/1.30f,.45f,2.1f);
                return;
            }
            if(inFight||guard){State(speed>.45f&&!guard?"Walk":"Guard");animator.speed=state=="Walk"?Mathf.Clamp(speed/1.30f,.4f,2.1f):1;return;}
            // Direct walk state for ordinary pedestrians, cadence calibrated to actual ground speed.
            if(speed<.08f){State("Idle");animator.speed=1;return;}
            bool running=speed>2.65f;
            State(running?"Run":"Walk",false,.16f);
            animator.speed=Mathf.Clamp(speed/(running?2.72f:1.30f),.38f,running?2.55f:1.85f);
        }
        void LateUpdate()
        {
            if(!leftHand||!rightHand)return;
            if(broom&&broom.gameObject.activeSelf)
            {
                Vector3 axis=leftHand.position-rightHand.position;
                if(axis.sqrMagnitude>.0001f)
                {
                    broom.position=(leftHand.position+rightHand.position)*.5f;
                    broom.rotation=Quaternion.FromToRotation(Vector3.up,axis.normalized);
                }
            }
            if(!station)return;
            float t=repEnd>0?Mathf.Clamp01((Time.time-repStart)/Mathf.Max(.01f,repEnd-repStart)):0;
            if(station.kind==SpotKind.Weights&&station.equipment)
            {
                station.equipment.position=(leftHand.position+rightHand.position)*.5f;
                station.equipment.rotation=Quaternion.FromToRotation(Vector3.right,(rightHand.position-leftHand.position).normalized);
            }
            if(station.kind==SpotKind.Bag&&station.equipment)
                station.equipment.rotation=equipmentRotation*Quaternion.Euler(Mathf.Sin(t*4*Mathf.PI)*Mathf.Sin(t*Mathf.PI)*13,0,0);
            if(station.kind==SpotKind.Rope&&station.rope)
            {
                Vector3 l=leftHand.position,r=rightHand.position;float angle=t*2*Mathf.PI+Mathf.PI;
                for(int i=0;i<station.rope.positionCount;i++){float u=i/(float)(station.rope.positionCount-1);float arc=Mathf.Sin(u*Mathf.PI);station.rope.SetPosition(i,Vector3.Lerp(l,r,u)+(transform.up*Mathf.Cos(angle)+transform.forward*Mathf.Sin(angle))*arc*1.03f);}
            }
        }
    }
}
