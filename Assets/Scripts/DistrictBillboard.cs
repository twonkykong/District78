using UnityEngine;
namespace District78
{
    [RequireComponent(typeof(TextMesh))]
    public sealed class DistrictBillboard : MonoBehaviour
    {
        Camera view;
        TextMesh label;
        Renderer visual;
        DistrictSpot spot;
        void Awake(){view=Camera.main;label=GetComponent<TextMesh>();visual=GetComponent<Renderer>();spot=GetComponentInParent<DistrictSpot>();}
        void LateUpdate()
        {
            if(!view)view=Camera.main;if(!view)return;
            Vector3 direction=transform.position-view.transform.position;
            if(direction.sqrMagnitude>.001f)transform.rotation=Quaternion.LookRotation(direction);
            bool visible=direction.sqrMagnitude<100f&&!Physics.Linecast(view.transform.position,transform.position,~(1<<2),QueryTriggerInteraction.Ignore);
            if(spot&&!spot.markerVisible)visible=false;
            visual.enabled=visible;
            if(visible){label.color=new Color(1f,.94f,.75f,1);visual.sharedMaterial.mainTexture=label.font.material.mainTexture;}
        }
    }
}
