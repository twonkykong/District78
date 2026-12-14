using UnityEngine;
namespace District78
{
    public sealed class DistrictEmpire : MonoBehaviour
    {
        public Transform apartmentInside,apartmentOutside,clubEntry,clubUpper;
        public GameObject secondFloor,homeExtension;
        public GameObject[] furniture,equipment,staff;
        public Transform[] stations;
        public DistrictSpot[] trainingSpots;
        public DistrictActor[] visitors;
        public Transform[] ambiencePoints;
        public int[] ambienceKinds;
    }
}
