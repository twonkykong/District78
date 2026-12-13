using UnityEngine;

namespace District78
{
    public enum SpotKind { Trainer, Pullups, Weights, Bag, Arena, Shop, Home, Job, Upgrade, Rope }
    public sealed class DistrictSpot : MonoBehaviour
    {
        public SpotKind kind;
        public string russian, english;
        public Transform standPoint;
        public int requiredStory;
        public string Name(bool en) => en ? english : russian;
    }
}
