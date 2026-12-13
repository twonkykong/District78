using UnityEngine;
namespace District78
{
    public sealed class DistrictBallSpot:MonoBehaviour
    {
        public Rigidbody ball;
        void LateUpdate(){if(ball){var p=ball.position;if(p.y< -4||Mathf.Abs(p.x)>56||Mathf.Abs(p.z)>56){ball.position=new Vector3(2,.27f,25.5f);ball.velocity=Vector3.zero;p=ball.position;}p.y=0;transform.position=p;}}
    }
}
