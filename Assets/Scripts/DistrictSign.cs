using UnityEngine;
namespace District78
{
    [RequireComponent(typeof(TextMesh))]
    public sealed class DistrictSign : MonoBehaviour
    {
        TextMesh textMesh;
        Renderer visual;
        void Awake(){textMesh=GetComponent<TextMesh>();visual=GetComponent<Renderer>();Refresh(textMesh.font);}
        void OnEnable(){Font.textureRebuilt+=Refresh;}
        void OnDisable(){Font.textureRebuilt-=Refresh;}
        void Refresh(Font font){if(textMesh&&visual&&font==textMesh.font)visual.sharedMaterial.mainTexture=font.material.mainTexture;}
    }
}
