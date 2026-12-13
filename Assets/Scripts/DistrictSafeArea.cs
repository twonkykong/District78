using UnityEngine;

namespace District78
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class DistrictSafeArea : MonoBehaviour
    {
        Rect last; int width,height;
        void Update()
        {
            if(Screen.width<=0||Screen.height<=0)return;
            Rect s=Screen.safeArea;if(s==last&&width==Screen.width&&height==Screen.height)return;
            last=s;width=Screen.width;height=Screen.height;
            var r=(RectTransform)transform;r.anchorMin=new Vector2(s.xMin/width,s.yMin/height);r.anchorMax=new Vector2(s.xMax/width,s.yMax/height);r.offsetMin=r.offsetMax=Vector2.zero;
        }
    }
}
