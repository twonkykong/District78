using UnityEngine;

namespace District78
{
    public sealed class DistrictGroundShadow : MonoBehaviour
    {
        public Transform actor;
        Renderer shadow;
        void Awake(){shadow=GetComponent<Renderer>();}
        void LateUpdate()
        {
            if(!actor||!shadow)return;
            if(Physics.Raycast(actor.position+Vector3.up*.65f,Vector3.down,out RaycastHit hit,1.4f,~(1<<2),QueryTriggerInteraction.Ignore)&&hit.normal.y>.65f)
            {
                // Ignore resident and coach capsules when ray starts inside one.
                if(hit.collider.GetComponentInParent<DistrictActor>()){shadow.enabled=false;return;}
                shadow.enabled=true;transform.position=hit.point+hit.normal*.012f;transform.rotation=Quaternion.FromToRotation(Vector3.up,hit.normal);
            }
            else shadow.enabled=false;
        }
    }
}
