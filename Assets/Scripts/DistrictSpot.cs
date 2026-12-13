using UnityEngine;

namespace District78
{
    public enum SpotKind { Trainer, Pullups, Weights, Bag, Arena, Shop, Home, Job, Upgrade, Rope }
    public sealed class DistrictSpot : MonoBehaviour
    {
        public SpotKind kind;
        public string russian, english;
        public Transform standPoint, leftGrip, rightGrip, equipment;
        public LineRenderer rope;
        public Transform[] cargo;
        public Transform delivery;
        public int requiredStory;
        [System.NonSerialized] public bool markerVisible;
        public string Name(bool en) => en ? english : russian;
    }
}
