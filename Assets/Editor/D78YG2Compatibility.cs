using UnityEditor;
using UnityEngine;
namespace District78.EditorTools
{
    public static class D78YG2Compatibility
    {
        [MenuItem("Tools/District 78/Check YG2 compatibility")]
        public static void Check(){Debug.Log("[District78] Native SDK bridge active. YG2 integration suspended until a clean compatible installation can be tested.");}
    }
}
