using UnityEngine;
namespace District78
{
    public sealed class DistrictFinalFeatures:MonoBehaviour
    {
        public DistrictSpot bicycle;
        public Transform bikeModel,frontWheel,backWheel,crank,entranceInside,entranceOutside;
        public DistrictSpot[] caches;
        public GameObject entranceInterior;
        public DistrictSpot entranceMail,entranceExit,entranceNeighbor,entranceAttic;
        public DistrictSpot[] entranceStairs;
    }
}
