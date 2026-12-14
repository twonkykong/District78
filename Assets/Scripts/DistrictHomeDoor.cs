using UnityEngine;
namespace District78
{
    public sealed class DistrictHomeDoor:MonoBehaviour
    {
        public GameObject locked;
        void OnEnable(){if(locked)locked.SetActive(false);}
        void OnDisable(){if(locked)locked.SetActive(true);}
    }
}
