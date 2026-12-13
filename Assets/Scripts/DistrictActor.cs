using UnityEngine;

namespace District78
{
    public sealed class DistrictActor : MonoBehaviour
    {
        public Transform visual, leftArm, rightArm, leftLeg, rightLeg, torso;
        public Transform leftForearm,rightForearm,leftShin,rightShin,leftHand,rightHand,leftFoot,rightFoot;
        public Renderer jacket;
        public bool skinnedRig;
        float phase, attack, exercise;
        Vector3 torsoScale;
        bool initialized;
        public void InitializeRig()
        {
            if(initialized)return;
            initialized=true;
            if(torso)torsoScale=torso.localScale;
            if(skinnedRig)Animate(0);
        }
        void Awake(){InitializeRig();}
        public void Strike()=>attack=1;
        public void Exercise()=>exercise=1;
        public void Shape(int strength)
        {
            InitializeRig();
            if(torso)torso.localScale=Vector3.Scale(torsoScale,new Vector3(1+Mathf.Min(.25f,Mathf.Max(0,strength-10)*.002f),1,1+Mathf.Min(.18f,Mathf.Max(0,strength-10)*.0015f)));
        }
        public void Animate(float speed,bool guard=false)
        {
            float dt=Application.isPlaying?Time.deltaTime:0;
            phase+=dt*(speed>.1f?7.5f:2);
            attack=Mathf.Max(0,attack-dt*3.8f);exercise=Mathf.Max(0,exercise-dt*2.8f);
            float strength=Mathf.Clamp01(speed/3);
            float swing=Mathf.Sin(phase)*strength;
            float hit=Mathf.Sin(attack*Mathf.PI),rep=Mathf.Sin(exercise*Mathf.PI);
            if(skinnedRig)
            {
                Vector3 left=new Vector3(-.14f,-1,-swing*.45f),right=new Vector3(.14f,-1,swing*.45f);
                if(guard){left=new Vector3(-.22f,-.35f,.7f);right=new Vector3(.22f,-.35f,.7f);}
                if(hit>.01f)right=Vector3.Lerp(right,new Vector3(.10f,.05f,1),hit);
                if(rep>.01f){left=Vector3.Lerp(left,new Vector3(-.25f,1,.25f),rep);right=Vector3.Lerp(right,new Vector3(.25f,1,.25f),rep);}
                Aim(leftArm,leftForearm,left);Aim(rightArm,rightForearm,right);
                Aim(leftForearm,leftHand,guard?new Vector3(.2f,.75f,.35f):left+Vector3.forward*.14f);
                Aim(rightForearm,rightHand,guard?new Vector3(-.2f,.75f,.35f):right+Vector3.forward*.14f);
                Aim(leftLeg,leftShin,new Vector3(-.025f,-1,swing*.38f));Aim(rightLeg,rightShin,new Vector3(.025f,-1,-swing*.38f));
                Aim(leftShin,leftFoot,new Vector3(0,-1,-Mathf.Max(0,-swing)*.47f));Aim(rightShin,rightFoot,new Vector3(0,-1,-Mathf.Max(0,swing)*.47f));
            }
            else
            {
                float angle=swing*29;
                if(leftArm)leftArm.localRotation=Quaternion.Euler(guard?-65:-angle-rep*100,0,7);
                if(rightArm)rightArm.localRotation=Quaternion.Euler(guard?-65:angle-hit*105-rep*100,0,-7);
                if(leftLeg)leftLeg.localRotation=Quaternion.Euler(angle,0,0);
                if(rightLeg)rightLeg.localRotation=Quaternion.Euler(-angle,0,0);
            }
            if(visual)visual.localPosition=Vector3.up*(Mathf.Abs(swing)*.025f);
        }
        void Aim(Transform bone,Transform child,Vector3 direction)
        {
            if(!bone||!child)return;
            Vector3 current=child.position-bone.position;
            if(current.sqrMagnitude<.000001f)return;
            bone.rotation=Quaternion.FromToRotation(current,transform.TransformDirection(direction))*bone.rotation;
        }
    }
}
