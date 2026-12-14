using UnityEngine;
namespace District78
{
    public sealed class DistrictBird:MonoBehaviour
    {
        public float phase;
        Vector3 home;DistrictAudio audioBus;Transform player;float nextSound;
        void Start(){home=transform.position;audioBus=FindObjectOfType<DistrictAudio>();var motor=FindObjectOfType<DistrictMotor>();if(motor)player=motor.transform;nextSound=Time.time+phase+2;}
        void Update()
        {
            if(!player||(player.position-home).sqrMagnitude>625)return;
            float a=Time.time*.65f+phase;Vector3 offset=new Vector3(Mathf.Sin(a)*.35f,Mathf.Abs(Mathf.Sin(a*5))*.035f,Mathf.Cos(a)*.35f);
            transform.position=home+offset;transform.rotation=Quaternion.Euler(0,a*57.29578f,0);
            if(Time.time>=nextSound){nextSound=Time.time+5+phase;if(audioBus)audioBus.At(DistrictAudio.Sound.Bird,transform.position,.25f);}
        }
    }
}
