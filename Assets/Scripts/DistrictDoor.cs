using UnityEngine;
namespace District78
{
    public sealed class DistrictDoor:MonoBehaviour
    {
        public Transform panel;
        bool open;
        public void Toggle(){open=!open;}
        void Update(){if(panel)panel.localRotation=Quaternion.RotateTowards(panel.localRotation,Quaternion.Euler(0,open?100:0,0),Time.deltaTime*150);}
    }
}
