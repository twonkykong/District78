using UnityEngine;

namespace District78
{
    public sealed class DistrictBillboard : MonoBehaviour
    {
        Camera view;
        TextMesh label;
        void Awake(){view=Camera.main;label=GetComponent<TextMesh>();}
        void LateUpdate()
        {
            if(!view)view=Camera.main;if(!view)return;
            Vector3 direction=transform.position-view.transform.position;
            if(direction.sqrMagnitude>.001f)transform.rotation=Quaternion.LookRotation(direction);
            if(label)label.color=new Color(1f,.94f,.75f,Mathf.Clamp01((24f-direction.magnitude)/5f));
        }
    }
}
