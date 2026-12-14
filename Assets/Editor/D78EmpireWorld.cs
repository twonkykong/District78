using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static District78.Editor.D78Art;
namespace District78.Editor
{
    internal static class D78EmpireWorld
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static DistrictEmpire Build(Transform world,ref DistrictSpot[] original)
        {
            var all=new List<DistrictSpot>(original);
            var root=Node("Expanded district",world,Vector3.zero).transform;
            var data=root.gameObject.AddComponent<DistrictEmpire>();
            DistrictSpot Spot(string ru,string en,SpotKind kind,Vector3 pos){var s=D78World.Spot(root,ru,en,kind,pos,0);all.Add(s);return s;}
            var west=Node("Western neighborhood",root,V(-66,0,34)).transform;
            var east=Node("Eastern neighborhood",root,V(65,0,34)).transform;
            var park=Node("Northern park",root,V(0,0,75)).transform;
            Part("West road",root,V(-62,.02f,0),V(6,.08f,184),Asphalt,true);
            Part("East road",root,V(61,.02f,0),V(6,.08f,184),Asphalt,true);
            Part("North road",root,V(0,.02f,58),V(188,.08f,6),Asphalt,true);
            Part("South road",root,V(0,.02f,-62),V(188,.08f,6),Asphalt,true);
            Part("East avenue",root,V(45,.03f,18),V(38,.10f,3.8f),Path,true);
            Part("West avenue",root,V(-46,.03f,34),V(44,.10f,3.8f),Path,true);
            Part("Park walkway",root,V(0,.03f,69),V(5,.10f,24),Path,true);
            foreach(int side in new[]{-1,1})
            {
                D78World.Building(root,V(side*89,0,-24),10,34,5,false);
                D78World.Building(root,V(side*88,0,28),10,30,5,false);
                D78World.Building(root,V(side*42,0,86),29,10,5,false);
                D78World.Building(root,V(side*48,0,-82),30,10,5,false);
                for(int i=0;i<5;i++){D78World.Tree(root,V(side*70,0,-54+i*9),4.4f,100+side*10+i);D78World.Lamp(root,V(side*57,0,-51+i*21));}
            }
            for(int i=0;i<8;i++){float x=-24+i*7;D78World.Tree(park,V(x,0,4.5f),4.5f,140+i);if(i%2==0)D78World.Bench(park,V(x,0,-2.5f));}
            Part("Park court",park,V(17,.05f,0),V(12,.1f,10),Asphalt,true);
            for(int i=0;i<3;i++){Part("Park stripe",park,V(17,.11f,-3+i*3),V(10,.015f,.075f),Cream);}
            D78World.Sign(park,"ПАРК",V(0,1.85f,-5),Blue,.035f);
            Spot("ПАРКОВАЯ ПЛОЩАДКА","PARK COURT",SpotKind.ParkChallenge,park.position+V(12,0,-4));
            // Market, barber and apartment share a walkable courtyard, not a separate loading scene.
            Part("Market paving",west,V(0,.05f,-9),V(17,.10f,12),Path,true);
            for(int i=0;i<3;i++)
            {
                var stall=Node("Market stall "+i,west,V(-5+i*5,0,-12)).transform;
                Part("Counter",stall,V(0,.60f,0),V(3.1f,1.2f,.95f),Wood,true);
                Part("Stall roof",stall,V(0,2.45f,0),V(3.55f,.15f,1.8f),i==1?Blue:Red);
                foreach(float x in new[]{-1.42f,1.42f})Rod("Stall pole",stall,V(x,0,.4f),V(x,2.5f,.4f),.10f,Metal);
                for(int j=0;j<5;j++)Form("Produce",stall,V(-1.15f+j*.52f,1.32f,0),V(.31f,.29f,.30f),j%2==0?Gold:Green);
            }
            Spot("РЫНОК","MARKET",SpotKind.Market,west.position+V(0,0,-10));
            Spot("ПАРИКМАХЕРСКАЯ","BARBER",SpotKind.Barber,west.position+V(5,0,-10));
            Spot("ГАРДЕРОБ","WARDROBE",SpotKind.Wardrobe,west.position+V(-5,0,-10));
            D78World.Sign(west,"РЫНОК",V(0,2.8f,-12.1f),Cream,.032f);
            var apt=Node("Apartment interior",west,V(0,0,4)).transform;
            Part("Apartment floor",apt,V(0,.04f,0),V(12,.12f,10),Wood,true);
            Part("Apartment back wall",apt,V(0,1.55f,5),V(12,3.1f,.20f),Wall,true);
            Part("Apartment side wall",apt,V(-6,1.55f,0),V(.20f,3.1f,10),Wall,true);
            Part("Apartment side wall",apt,V(6,1.55f,0),V(.20f,3.1f,10),Wall,true);
            foreach(float x in new[]{-4.1f,4.1f})Part("Apartment front wall",apt,V(x,1.55f,-5),V(3.8f,3.1f,.20f),Brick,true);
            Part("Apartment doorway lintel",apt,V(0,2.75f,-5),V(4.4f,.7f,.20f),Brick,true);
            for(int i=0;i<2;i++){Part("Apartment window",apt,V(-2.7f+i*5.4f,1.92f,4.87f),V(2.15f,1.45f,.08f),Glass);Part("Window mullion",apt,V(-2.7f+i*5.4f,1.92f,4.79f),V(.07f,1.45f,.04f),Cream);}
            D78World.Sign(apt,"КВАРТИРА 78",V(0,2.76f,-5.15f),Cream,.027f);
            data.apartmentInside=Node("Apartment spawn",apt,V(0,.16f,-2.9f)).transform;
            data.apartmentOutside=Node("Apartment exit spawn",apt,V(0,.12f,-7.3f)).transform;
            Spot("КВАРТИРА","APARTMENT",SpotKind.ApartmentEntry,data.apartmentOutside.position);
            Spot("ВЫХОД","EXIT",SpotKind.ApartmentExit,apt.position+V(0,0,-3.9f));
            Spot("МЕБЕЛЬ","FURNITURE",SpotKind.Furniture,apt.position+V(0,0,.8f));
            Spot("ГАРДЕРОБ","WARDROBE",SpotKind.Wardrobe,apt.position+V(3.1f,0,-1.7f));
            data.furniture=new GameObject[24];
            for(int i=0;i<10;i++){var g=Node("Furniture "+i,apt,Vector3.zero);data.furniture[i]=g;var t=g.transform;
                switch(i)
                {
                    case 0:Part("Bed frame",t,V(-4.4f,.27f,2.8f),V(1.75f,.45f,2.9f),Wood,true);Part("Mattress",t,V(-4.4f,.58f,2.8f),V(1.65f,.22f,2.7f),Cream);Part("Blanket",t,V(-4.4f,.73f,2.35f),V(1.65f,.1f,1.65f),Teal);Part("Pillow",t,V(-4.4f,.75f,3.65f),V(1.2f,.18f,.55f),White);break;
                    case 1:Part("Wardrobe",t,V(4.8f,1.08f,3.5f),V(1.6f,2.1f,1.25f),Wood,true);Part("Door seam",t,V(4.8f,1.08f,2.86f),V(.035f,1.96f,.03f),Roof);break;
                    case 2:Part("TV cabinet",t,V(2.4f,.38f,3.8f),V(1.7f,.73f,.8f),Wood,true);Part("Tube television",t,V(2.4f,1.02f,3.8f),V(1.15f,.65f,.61f),Roof);Part("TV screen",t,V(2.4f,1.02f,3.47f),V(.84f,.48f,.05f),DarkGlass);break;
                    case 3:Part("Woven rug",t,V(0,.115f,0),V(3.6f,.025f,2.7f),Rust);for(int j=0;j<5;j++)Part("Rug stripe",t,V(0,.132f,-1+j*.5f),V(3.3f,.008f,.12f),Cream);break;
                    case 4:Part("Radio cabinet",t,V(-4.6f,.55f,-2.3f),V(1.3f,1.1f,.75f),Wood,true);Part("Radio dial",t,V(-4.6f,1.12f,-2.3f),V(1.13f,.26f,.62f),Gold);break;
                    case 5:Part("Table top",t,V(3.7f,.87f,.9f),V(1.5f,.12f,1.35f),Wood,true);foreach(float x in new[]{3.13f,4.27f})foreach(float z in new[]{.42f,1.38f})Part("Table leg",t,V(x,.42f,z),V(.10f,.84f,.10f),Wood);break;
                    case 6:Part("Sofa base",t,V(-3.3f,.31f,-3.55f),V(2.9f,.55f,1.0f),Teal,true);Part("Sofa back",t,V(-3.3f,.85f,-4f),V(2.9f,.65f,.23f),Teal);for(int j=0;j<3;j++)Part("Cushion",t,V(-4.23f+j*.93f,.68f,-3.55f),V(.88f,.18f,.76f),Green);break;
                    case 7:Part("Bookshelf",t,V(2.7f,1.15f,4.52f),V(1.4f,2.2f,.55f),Wood,true);for(int j=0;j<5;j++)Part("Book spine",t,V(2.2f+j*.22f,1.38f,4.20f),V(.17f,.44f,.13f),j%2==0?Red:Blue);break;
                    case 8:Rod("Lamp stand",t,V(-2.8f,0,3.8f),V(-2.8f,1.75f,3.8f),.07f,Metal);Form("Lamp shade",t,V(-2.8f,1.72f,3.8f),V(.56f,.40f,.56f),Gold,"tube");break;
                    case 9:Part("Trophy shelf",t,V(0,2.16f,4.68f),V(2.0f,.12f,.45f),Wood);for(int j=0;j<4;j++)Form("Trophy",t,V(-.75f+j*.5f,2.4f,4.68f),V(.30f,.39f,.30f),Gold,"tube");break;
                }
            }
            D78LongTycoon.Home(apt,data,all);
            // Large open-front sports club: two banks of six stations, clear center corridor.
            var gym=Node("Tycoon club",east,V(0,0,4)).transform;
            Part("Club floor",gym,V(0,.06f,0),V(20,.12f,22),Path,true);
            Part("Club rear wall",gym,V(0,1.8f,11),V(20,3.6f,.24f),Brick,true);
            foreach(float x in new[]{-10f,10f})Part("Club side wall",gym,V(x,1.8f,0),V(.24f,3.6f,22),Wall,true);
            foreach(float x in new[]{-7f,7f})Part("Club front pier",gym,V(x,1.8f,-11),V(6,3.6f,.24f),Brick,true);
            Part("Club sign",gym,V(0,3.05f,-11),V(7.5f,.85f,.15f),Red);
            D78World.Sign(gym,"СПОРТКЛУБ 78",V(0,3.05f,-11.12f),Cream,.046f);
            for(int i=0;i<4;i++){Part("Club window",gym,V(-7+i*4.6f,2.35f,10.85f),V(3,1.55f,.08f),Glass);}
            data.clubEntry=Node("Club entry",gym,V(0,.14f,-9.6f)).transform;
            Spot("МОЙ СПОРТКЛУБ","MY CLUB",SpotKind.ClubOffice,gym.position+V(0,0,-12.5f));
            Spot("ТРЕНАЖЁРЫ","EQUIPMENT",SpotKind.ClubEquipment,gym.position+V(-3.2f,0,-9.2f));
            Spot("ПЕРСОНАЛ","STAFF",SpotKind.ClubStaff,gym.position+V(3.2f,0,-9.2f));
            Spot("КАССА","CASHIER",SpotKind.ClubCashier,gym.position+V(-3.2f,0,-5.7f));
            Spot("АБОНЕМЕНТЫ","PASSES",SpotKind.ClubAdvertising,gym.position+V(3.2f,0,-5.7f));
            Part("Reception desk",gym,V(-5,.60f,-8.6f),V(2.2f,1.2f,1.1f),Wood,true);
            Part("Information board",gym,V(5,1.6f,-8.2f),V(2.0f,1.1f,.11f),Blue,true);
            data.equipment=new GameObject[24];data.stations=new Transform[24];data.trainingSpots=new DistrictSpot[24];data.staff=new GameObject[3];data.visitors=new DistrictActor[6];
            var upper=D78LongTycoon.Upper(gym,data,all);
            for(int i=0;i<24;i++)
            {
                int local=i%12;float x=local%2==0?-5.7f:5.7f,z=-4.5f+(local/2)*2.65f;
                var g=Node("Station equipment "+i,i<12?gym:upper,V(x,0,z));data.equipment[i]=g;
                g.transform.localRotation=Quaternion.Euler(0,i%2==0?-90:90,0);
                Part("Rubber exercise mat",g.transform,V(0,.13f,-.25f),V(2.15f,.055f,2.4f),i%2==0?Blue:Teal);
                string[] ru={"ГАНТЕЛИ","ТУРНИК","ГРУША","СКАКАЛКА","ШТАНГА","ВЫСОКИЙ ТУРНИК","ТЯЖЁЛАЯ ГРУША","КАРДИО","ТЯЖЁЛАЯ ШТАНГА","УСИЛЕННЫЙ ТУРНИК","БОКС","ПРЫЖКИ"};
                string[] en={"DUMBBELLS","PULL-UPS","BAG","JUMP ROPE","BARBELL","HIGH BAR","HEAVY BAG","CARDIO","HEAVY BARBELL","REINFORCED BAR","BOXING","JUMP ZONE"};
                var trainingKinds=new[]{SpotKind.Weights,SpotKind.Pullups,SpotKind.Bag,SpotKind.Rope};
                var activity=D78World.Spot(g.transform,ru[local],en[local],trainingKinds[i%4],V(0,0,-1.2f),0);
                activity.standPoint.position=g.transform.TransformPoint(V(0,.16f,i%4==1?-.22f:i%4==2?-.68f:-.38f));
                activity.standPoint.rotation=g.transform.rotation;
                Station(g.transform,i,activity);
                data.stations[i]=activity.standPoint;data.trainingSpots[i]=activity;all.Add(activity);
                D78World.Sign(g.transform,(i+1).ToString("00"),V(0,2.15f,.65f),Cream,.025f);
            }
            var prototype=Person("Club visitor",Blue,false,0);prototype.transform.SetParent(gym,false);prototype.transform.position=data.clubEntry.position;
            data.visitors[0]=prototype;
            for(int i=1;i<data.visitors.Length;i++){var a=UnityEngine.Object.Instantiate(prototype.gameObject,gym).GetComponent<DistrictActor>();a.name="Club visitor "+i;data.visitors[i]=a;}
            for(int i=0;i<data.visitors.Length;i++){data.visitors[i].gameObject.SetActive(false);}
            for(int i=0;i<3;i++)
            {var a=UnityEngine.Object.Instantiate(prototype.gameObject,gym).GetComponent<DistrictActor>();a.name="Club staff "+i;a.transform.localPosition=V(i==0?-5.2f:i==1?0:8,.12f,i==0?-7.7f:i==1?4:8);a.transform.localRotation=Quaternion.Euler(0,180,0);data.staff[i]=a.gameObject;a.gameObject.SetActive(false);}
            var ambience=new List<Transform>();var ambientKinds=new List<int>();
            void Ambient(Transform parent,Vector3 pos,DistrictAudio.Sound kind){ambience.Add(Node("Ambient "+kind,parent,pos).transform);ambientKinds.Add((int)kind);}
            Ambient(park,V(0,2,0),DistrictAudio.Sound.Bird);Ambient(west,V(0,1,-12),DistrictAudio.Sound.Crowd);Ambient(apt,V(-4,1,-2),DistrictAudio.Sound.Radio);Ambient(gym,V(0,1,0),DistrictAudio.Sound.Iron);Ambient(root,V(61,1,-62),DistrictAudio.Sound.Traffic);Ambient(root,V(-62,1,-22),DistrictAudio.Sound.Traffic);Ambient(root,V(8,1,9),DistrictAudio.Sound.Bird);Ambient(root,V(-12,1,10),DistrictAudio.Sound.Iron);Ambient(root,V(-7,1,-8),DistrictAudio.Sound.Box);
            data.ambiencePoints=ambience.ToArray();data.ambienceKinds=ambientKinds.ToArray();
            D78LongTycoon.Outer(root,all);
            original=all.ToArray();
            // Bake static decoration per local zone/material; leave dynamic furniture and characters independent.
            Batch(west,apt);Batch(east,gym);Batch(park,null);
            return data;
        }
        static void Station(Transform t,int i,DistrictSpot activity)
        {
            if(i%4==0)
            {
                var bar=Node("Training weight",t,V(0,.94f,.03f)).transform;
                Rod("Weight grip",bar,V(-.88f,0,0),V(.88f,0,0),.06f,Metal);
                foreach(float x in new[]{-.71f,.71f})
                {
                    float d=.36f+i*.014f;
                    var plate=Form("Iron plate",bar,V(x,0,0),V(d,.14f,d),Roof,"tube");plate.transform.localRotation=Quaternion.Euler(0,0,90);
                    if(i>=4){plate=Form("Extra plate",bar,V(x+Mathf.Sign(x)*.13f,0,0),V(d*.80f,.12f,d*.80f),Blue,"tube");plate.transform.localRotation=Quaternion.Euler(0,0,90);}
                }
                activity.equipment=bar;activity.leftGrip=Node("Left grip",bar,V(-.30f,0,0)).transform;activity.rightGrip=Node("Right grip",bar,V(.30f,0,0)).transform;
                Part("Rack foot",t,V(-.82f,.16f,.48f),V(.24f,.20f,.75f),Metal,true);Part("Rack foot",t,V(.82f,.16f,.48f),V(.24f,.20f,.75f),Metal,true);
            }
            else if(i%4==1)
            {
                foreach(float x in new[]{-.88f,.88f})Rod("Upright",t,V(x,0,.06f),V(x,2.19f,.06f),i>=8 ? .17f:.12f,Metal);
                Rod("Crossbar",t,V(-.88f,2.19f,.06f),V(.88f,2.19f,.06f),.085f,Red);
                activity.leftGrip=Node("Left grip",t,V(-.32f,2.19f,.06f)).transform;activity.rightGrip=Node("Right grip",t,V(.32f,2.19f,.06f)).transform;
            }
            else if(i%4==2)
            {
                Rod("Bag frame",t,V(0,0,.72f),V(0,2.85f,.72f),.14f,Metal);Rod("Bag support",t,V(0,2.85f,.72f),V(0,2.85f,.06f),.09f,Metal);
                Rod("Chain",t,V(0,2.85f,.06f),V(0,2.35f,.06f),.035f,Metal);
                var pivot=Node("Training bag pivot",t,V(0,2.35f,.06f)).transform;
                Form("Bag",pivot,V(0,-.65f,0),V(.45f+i*.012f,1.25f,.45f+i*.012f),i>=8?Blue:Red,"limb");
                activity.equipment=pivot;
            }
            else
            {
                var rope=Node("Skipping rope",t,Vector3.zero).AddComponent<LineRenderer>();rope.sharedMaterial=Metal;rope.useWorldSpace=true;rope.startWidth=rope.endWidth=.027f;rope.positionCount=25;rope.enabled=false;activity.rope=rope;
                foreach(float z in new[]{-.95f,.95f})Part("Training stripe",t,V(0,.165f,z),V(1.7f,.015f,.075f),Gold);
            }
        }
        static void Batch(Transform root,Transform excluded)
        {
            var groups=new Dictionary<Material,List<CombineInstance>>();var objects=new List<MeshRenderer>();
            foreach(var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if(excluded&&mf.transform.IsChildOf(excluded))continue;
                if(D78DistrictFiller.IsTree(mf.transform))continue;
                var mr=mf.GetComponent<MeshRenderer>();if(!mr||!mr.enabled||!mf.sharedMesh||!mr.sharedMaterial||mf.GetComponentInParent<DistrictActor>())continue;
                if(!groups.TryGetValue(mr.sharedMaterial,out var items)){items=new List<CombineInstance>();groups.Add(mr.sharedMaterial,items);}
                items.Add(new CombineInstance{mesh=mf.sharedMesh,transform=root.worldToLocalMatrix*mf.transform.localToWorldMatrix});objects.Add(mr);
            }
            foreach(var pair in groups)
            {
                var mesh=new Mesh{name="District zone "+root.name+" "+pair.Key.name,indexFormat=IndexFormat.UInt32};mesh.CombineMeshes(pair.Value.ToArray(),true,true);
                string path="Assets/Meshes/Empire_"+root.name.Replace(" ","_")+"_"+pair.Key.name+".asset";
                var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old){EditorUtility.CopySerialized(mesh,old);UnityEngine.Object.DestroyImmediate(mesh);mesh=old;EditorUtility.SetDirty(mesh);}else AssetDatabase.CreateAsset(mesh,path);
                var g=Node("Combined "+pair.Key.name,root,Vector3.zero);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
            }
            foreach(var mr in objects)mr.enabled=false;
        }
    }
}
