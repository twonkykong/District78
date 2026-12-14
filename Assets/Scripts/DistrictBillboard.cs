using UnityEngine;
using UnityEngine.UI;
namespace District78
{
    [RequireComponent(typeof(TextMesh))]
    public sealed class DistrictBillboard : MonoBehaviour
    {
        public DistrictSpot owner;
        public bool showWhenDistant;
        public Sprite worldIcon;
        Camera view;TextMesh label;Renderer old;DistrictSpot spot;Canvas canvas;Text text;RectTransform rect;
        void Awake()
        {
            view=Camera.main;label=GetComponent<TextMesh>();old=GetComponent<Renderer>();spot=owner?owner:GetComponentInParent<DistrictSpot>();
            old.enabled=false;
            var go=new GameObject("Readable world label",typeof(RectTransform),typeof(Canvas));rect=(RectTransform)go.transform;rect.SetParent(transform,false);rect.sizeDelta=new Vector2(420,84);rect.localScale=Vector3.one*.0045f;canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.sortingOrder=5;
            var child=new GameObject("Bold text",typeof(RectTransform),typeof(Text));var rt=(RectTransform)child.transform;rt.SetParent(rect,false);rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;
            text=child.GetComponent<Text>();text.font=label.font;text.fontSize=53;text.fontStyle=FontStyle.Bold;text.alignment=TextAnchor.MiddleCenter;text.resizeTextForBestFit=true;text.resizeTextMinSize=28;text.resizeTextMaxSize=53;text.raycastTarget=false;text.color=new Color(1,.91f,.42f);
            var outline=child.AddComponent<Outline>();outline.effectColor=new Color(.025f,.04f,.06f,1);outline.effectDistance=new Vector2(3,-3);
            if(worldIcon){child.SetActive(false);var icon=new GameObject("World icon",typeof(RectTransform),typeof(Image));var ir=(RectTransform)icon.transform;ir.SetParent(rect,false);ir.anchorMin=ir.anchorMax=new Vector2(.5f,.5f);ir.sizeDelta=new Vector2(150,150);var image=icon.GetComponent<Image>();image.sprite=worldIcon;image.raycastTarget=false;image.preserveAspect=true;}
            canvas.enabled=false;
        }
        void LateUpdate()
        {
            if(!view)view=Camera.main;if(!view||!canvas)return;
            Vector3 delta=transform.position-view.transform.position;
            bool visible=delta.sqrMagnitude<324f&&(!spot||showWhenDistant||spot.markerVisible)&&!Physics.Linecast(view.transform.position,transform.position,~(1<<2),QueryTriggerInteraction.Ignore);
            if(canvas.enabled!=visible)canvas.enabled=visible;if(!visible)return;
            // Canvas front faces the camera; keep upright and readable.
            if(delta.sqrMagnitude>.001f)transform.rotation=Quaternion.LookRotation(delta,Vector3.up);
            if(text.text!=label.text)text.text=label.text;
        }
    }
}
