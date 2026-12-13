using UnityEngine;
namespace District78
{
    public sealed class DistrictResident : MonoBehaviour
    {
        public DistrictActor actor;
        public Vector3 destinationA,destinationB;
        public float delay,speed=1;
        bool returning;
        float resume;
        void Start(){resume=Time.time+delay;}
        void Update()
        {
            if(Time.time<resume){actor.Animate(0);return;}
            Vector3 target=returning?destinationA:destinationB;
            Vector3 delta=target-transform.position;delta.y=0;
            if(delta.sqrMagnitude<.04f){returning=!returning;resume=Time.time+2.5f;actor.Animate(0);return;}
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),Time.deltaTime*6);
            transform.position+=delta.normalized*Mathf.Min(delta.magnitude,speed*Time.deltaTime);
            actor.Animate(speed);
        }
    }
}
