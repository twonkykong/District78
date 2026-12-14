using UnityEngine;

namespace District78
{
    public enum SpotKind { Trainer, Pullups, Weights, Bag, Arena, Shop, Home, Job, Upgrade, Rope, Bench, Board, Radio, Door, Water, Newspaper, Football, Quest, Domino, Memory, Reaction, Race, Checkpoint, Collectible, Journal, Contract, Crew, ClubOffice, ClubEquipment, ClubStaff, ClubCashier, ClubAdvertising, ApartmentEntry, ApartmentExit, Furniture, Wardrobe, Barber, Market, ParkChallenge, ClubFloor, ClubDown, HomeExpansion, HomeRest, Courier, Speed, AlbumItem, Bicycle, Entrance, EntranceExit, Mailboxes, DailyCache, EntranceNeighbor, EntranceAttic, EntranceStair }
    public sealed class DistrictSpot : MonoBehaviour
    {
        public SpotKind kind;
        public string russian, english;
        public Transform standPoint, leftGrip, rightGrip, equipment;
        public LineRenderer rope;
        public Transform[] cargo;
        public Transform delivery;
        public Transform[] cleaning,repair,parcel;
        public Transform parcelDestination;
        public DistrictDoor door;
        public Rigidbody ball;
        public int requiredStory;
        public int contentId;
        public GameObject contentMarker;
        [System.NonSerialized] public bool markerVisible;
        public string Name(bool en) => en ? english : russian;
    }
}
