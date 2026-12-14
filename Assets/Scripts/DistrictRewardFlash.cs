using UnityEngine;
using UnityEngine.UI;

namespace District78
{
    public sealed class DistrictRewardFlash:MonoBehaviour
    {
        float started;Color color;Text label;RectTransform rect;
        public void Show(string message,bool perfect)
        {
            if(!label)label=GetComponent<Text>();if(!rect)rect=(RectTransform)transform;
            label.text=message;color=perfect?new Color(1,.80f,.24f):new Color(.72f,1,.43f);
            started=Time.unscaledTime;gameObject.SetActive(true);Update();
        }
        void Update()
        {
            if(!label)return;float t=(Time.unscaledTime-started)/.86f;
            if(t>=1){gameObject.SetActive(false);return;}
            rect.anchoredPosition=new Vector2(0,90+Mathf.SmoothStep(0,1,t)*110);
            rect.localScale=Vector3.one*(1+.18f*Mathf.Sin(Mathf.Clamp01(t*3)*Mathf.PI));
            Color c=color;c.a=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.58f,1,t));label.color=c;
        }
    }
}
