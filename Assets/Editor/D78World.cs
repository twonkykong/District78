using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78World
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        public static DistrictSpot[] Build(Transform root, out Transform spawn,out Transform arenaPlayer,out Transform arenaRival,out Renderer[] upgrades)
        {
            var spots=new List<DistrictSpot>();
            Part("Ground",root,V(0,-.22f,0),V(82,.4f,82),Grass,true);
            Part("Main asphalt",root,V(0,.005f,-22),V(80,.07f,7),Asphalt,true);
            Part("Walkway",root,V(0,.02f,0),V(5,.1f,38),Path,true);
            Part("Crossing",root,V(0,.025f,5),V(59,.1f,4),Path,true);
            Part("Sports yard",root,V(15,.02f,13),V(20,.12f,19),Asphalt,true);
            for(int i=-3;i<=3;i++)Part("Road stripe",root,V(i*8,.05f,-22),V(3,.015f,.12f),Cream);
            Building(root,V(-23,0,9),28,10,3);Building(root,V(23,0,28),30,9,4);Building(root,V(-23,0,-13),29,8,3);
            // Imported, textured CC0 scenery at the edge of the district.
            var a=Imported("building-type-b",root,V(31,0,-9),7);var b=Imported("building-type-f",root,V(30,0,-27),6);
            ColliderFor(a);ColliderFor(b);
            for(int i=0;i<15;i++)
            {
                float x=(i%2==0?-1:1)*(9+i%3*3);float z=-16+i*3.1f;
                Tree(root,V(x,0,z),3.7f+i%4*.55f,i);
            }
            for(int i=0;i<9;i++){var fence=Imported("fence-low",root,V(-8+i*2.3f,0,24),.95f,Metal);fence.transform.rotation=Quaternion.Euler(0,90,0);}
            for(int i=0;i<5;i++){Bench(root,V(-5,0,-12+i*7));Lamp(root,V(4,0,-16+i*9));}
            DressCourtyard(root);
            var entrance=Node("Courtyard welcome",root,V(-3.8f,0,3.8f)).transform;
            Part("Noticeboard post",entrance,V(-.65f,.92f,0),V(.12f,1.84f,.12f),Metal);Part("Noticeboard post",entrance,V(.65f,.92f,0),V(.12f,1.84f,.12f),Metal);
            Part("Noticeboard frame",entrance,V(0,1.7f,0),V(1.7f,1.0f,.12f),Wood);Part("Noticeboard paper",entrance,V(0,1.7f,-.08f),V(1.52f,.83f,.04f),Cream);
            Sign(entrance,"РАЙОН 78",V(0,1.86f,-.12f),Red,.065f);Sign(entrance,"СПОРТ • ДВОР",V(0,1.55f,-.12f),Roof,.04f);
            for(int i=0;i<5;i++){float x=9+i*2.5f;Part("Court boundary",root,V(x,.09f,22.0f),V(2.4f,.02f,.08f),Cream);}
            for(int i=0;i<12;i++){float z=-15+i*2.7f;for(int j=0;j<3;j++){var leaf=Part("Fallen leaf",root,V(-4.4f-j*.55f,.015f,z+Mathf.Sin(i+j)*.5f),V(.12f,.013f,.18f),j%2==0?Gold:Brick);leaf.transform.localRotation=Quaternion.Euler(0,i*41+j*68,0);}}
            // Outdoor training equipment.
            var bar=Node("Pull-up station",root,V(8,0,9)).transform;
            Rod("Upright L",bar,V(-.85f,0,0),V(-.85f,2.4f,0),.13f,Metal);
            Rod("Upright R",bar,V(.85f,0,0),V(.85f,2.4f,0),.13f,Metal);
            Rod("Crossbar",bar,V(-.91f,2.4f,0),V(.91f,2.4f,0),.09f,Red);
            spots.Add(Spot(root,"ТУРНИК","PULL-UP BAR",SpotKind.Pullups,V(8,0,7.6f),1));
            var gym=Node("District sports club",root,V(-12,0,10)).transform;
            Part("Gym floor",gym,V(0,.05f,0),V(10,.1f,9),Path,true);
            Part("Back wall",gym,V(0,1.7f,4.5f),V(10,3.4f,.25f),Brick,true);
            Part("Left wall",gym,V(-5,1.7f,1.8f),V(.25f,3.4f,5.5f),Wall,true);
            Part("Right wall",gym,V(5,1.7f,1.8f),V(.25f,3.4f,5.5f),Wall,true);
            Part("Painted lower wall",gym,V(0,.73f,4.32f),V(9.7f,1.38f,.06f),Blue);
            Part("Club sign board",gym,V(0,2.8f,4.28f),V(4.7f,.63f,.08f),Red);
            Sign(gym,"СПОРТКЛУБ",V(0,2.8f,4.2f),Cream,0.095f);
            for(int i=0;i<3;i++){Part("Roof support",gym,V(-3.7f+i*3.7f,3.35f,1.3f),V(.18f,.18f,6.1f),Metal);}
            Part("Shallow canopy",gym,V(0,3.55f,2.6f),V(10.3f,.15f,3.8f),Roof);
            for(int i=0;i<4;i++){Part("Locker",gym,V(-4.3f+i*.65f,1.03f,3.95f),V(.59f,1.82f,.66f),Metal);Part("Locker handle",gym,V(-4.12f+i*.65f,1.02f,3.58f),V(.045f,.18f,.06f),Cream);}
            Part("Notice board",gym,V(3.2f,2.02f,4.15f),V(2.1f,1.12f,.08f),Wood);for(int i=0;i<3;i++)Part("Training notes",gym,V(2.6f+i*.55f,2.02f,4.09f),V(.4f,.68f,.03f),Cream);
            for(int i=0;i<3;i++){Part("Rubber mat",gym,V(-3+i*3,.13f,1),V(2.2f,.04f,2.5f),Roof);}
            Bench(gym,V(-2,0,1.5f));Rod("Barbell shaft",gym,V(-3.2f,1.15f,1.5f),V(-.8f,1.15f,1.5f),.085f,Metal);
            foreach(float x in new[]{-3.05f,-.95f}){var weight=Form("Iron plate",gym,V(x,1.15f,1.5f),V(.45f,.14f,.45f),Roof,"tube");weight.transform.localRotation=Quaternion.Euler(0,0,90);}
            spots.Add(Spot(root,"ШТАНГА","WEIGHTS",SpotKind.Weights,V(-14,0,10),1));
            Rod("Bag rack",gym,V(2,0,2.8f),V(2,2.9f,2.8f),.13f,Metal);
            Rod("Bag hanger",gym,V(2,2.9f,2.8f),V(2,2.9f,1.5f),.09f,Metal);
            Rod("Chain",gym,V(2,2.9f,1.5f),V(2,2.35f,1.5f),.035f,Metal);
            Form("Leather punching bag",gym,V(2,1.7f,1.5f),V(.45f,1.25f,.45f),Red,"limb");
            spots.Add(Spot(root,"ГРУША","PUNCHING BAG",SpotKind.Bag,V(-10,0,10),2));
            spots.Add(Spot(root,"СКАКАЛКА","JUMP ROPE",SpotKind.Rope,V(9,0,17),2));
            var ring=Node("Training ring",root,V(19,0,14)).transform;
            Part("Ring mat",ring,V(0,.13f,0),V(8,.26f,8),Blue,true);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Rod("Corner post",ring,V(i*3.9f,.2f,j*3.9f),V(i*3.9f,1.75f,j*3.9f),.22f,i==j?Red:Blue);
            for(int i=0;i<3;i++){float y=.65f+i*.45f;Rod("Rope",ring,V(-3.9f,y,3.9f),V(3.9f,y,3.9f),.075f,Cream);Rod("Rope",ring,V(-3.9f,y,-3.9f),V(-3.9f,y,3.9f),.075f,Cream);Rod("Rope",ring,V(3.9f,y,-3.9f),V(3.9f,y,3.9f),.075f,Cream);Rod("Rope",ring,V(-3.9f,y,-3.9f),V(3.9f,y,-3.9f),.075f,Cream);}
            // Invisible collision perimeter. The entrance is handled by the tournament prompt.
            for(int i=-1;i<=1;i+=2){var w=Node("Ring barrier",ring,V(i*4,1,0));var c=w.AddComponent<BoxCollider>();c.size=V(.2f,2,8);w=Node("Ring barrier",ring,V(0,1,i*4));c=w.AddComponent<BoxCollider>();c.size=V(8,2,.2f);}
            spots.Add(Spot(root,"ТУРНИР","TOURNAMENT",SpotKind.Arena,V(19,0,8.7f),2));
            arenaPlayer=Node("Player start",ring,V(0,.27f,-1.7f)).transform;arenaRival=Node("Rival start",ring,V(0,.27f,1.7f)).transform;
            var coach=Person("Coach Mikhalych",Blue);coach.transform.SetParent(root,false);coach.transform.localPosition=V(2,0,4);coach.transform.rotation=Quaternion.Euler(0,180,0);
            spots.Add(Spot(root,"ТРЕНЕР МИХАЛЫЧ","COACH MIKHALYCH",SpotKind.Trainer,V(2,0,2.8f),0));
            var shop=Node("Kiosk",root,V(6,0,-8)).transform;
            Part("Shop shell",shop,V(0,1.5f,0),V(4,3,2.8f),Wall,true);Part("Awning",shop,V(0,2.7f,-1.7f),V(4.5f,.15f,1.1f),Red);Part("Window",shop,V(0,1.55f,-1.43f),V(2.8f,1.2f,.08f),Glass);
            Sign(shop,"ПРОДУКТЫ",V(0,2.35f,-1.5f),Cream,.16f,180);
            spots.Add(Spot(root,"МАГАЗИН","SHOP",SpotKind.Shop,V(6,0,-10),1));
            spots.Add(Spot(root,"ДОМ","HOME",SpotKind.Home,V(-6.2f,0,-13),1));
            var neighbor=Person("Neighbor",Green);neighbor.transform.SetParent(root,false);neighbor.transform.localPosition=V(-7,0,-3);
            spots.Add(Spot(root,"ПОДРАБОТКА","ODD JOB",SpotKind.Job,V(-7,0,-1.9f),1));
            spots.Add(Spot(root,"УЛУЧШИТЬ ЗАЛ","RESTORE GYM",SpotKind.Upgrade,V(-12,0,6.6f),2));
            var upgradeList=new List<Renderer>();
            upgradeList.Add(Part("New wall panel",gym,V(0,1.3f,4.32f),V(4,1.9f,.07f),Cream).GetComponent<Renderer>());
            upgradeList.Add(Form("New kettlebell",gym,V(-1,.35f,2.7f),V(.5f,.5f,.5f),Gold).GetComponent<Renderer>());
            upgradeList.Add(Part("New floor mat",gym,V(0,.15f,-1),V(3,.05f,2.3f),Blue).GetComponent<Renderer>());
            upgrades=upgradeList.ToArray();
            for(int i=-1;i<=1;i+=2){var w=Node("World boundary",root,V(i*39,2,0));w.AddComponent<BoxCollider>().size=V(1,5,80);w=Node("World boundary",root,V(0,2,i*39));w.AddComponent<BoxCollider>().size=V(80,5,1);}
            spawn=Node("Spawn",root,V(0,.15f,-2.5f)).transform;
            return spots.ToArray();
        }
        static void Tree(Transform root,Vector3 p,float h,int seed)
        {
            var t=Node("Autumn birch",root,p).transform;
            Rod("Trunk",t,Vector3.zero,V(.12f,h*.8f,0),.19f,Cream);
            for(int i=0;i<5;i++)Part("Bark marking",t,V(.03f,h*.12f+i*h*.11f,-.085f),V(.16f,.045f,.025f),Roof);
            var rng=new System.Random(78+seed);
            for(int j=0;j<7;j++)
            {
                float a=j*2.39f;float r=j==0?0:.8f+(float)rng.NextDouble()*.25f;
                Vector3 end=V(Mathf.Sin(a)*r,h*(.58f+(float)rng.NextDouble()*.28f),Mathf.Cos(a)*r);
                Rod("Branch",t,V(0,h*.36f,0),end,.085f,Wood);
                Form("Foliage cluster",t,end+V(0,.35f,0),V(1.7f,1.45f,1.6f),j%3==0?Gold:j%3==1?Green:Grass);
            }
        }
        static void DressCourtyard(Transform root)
        {
            for(int i=0;i<7;i++)
            {
                float z=-17+i*5.2f;Part("Curb",root,V(-3.1f,.075f,z),V(.18f,.17f,4.8f),Frame);Part("Curb",root,V(3.1f,.075f,z),V(.18f,.17f,4.8f),Frame);
                var bed=Node("Flowerbed",root,V(-7.3f,0,z)).transform;Form("Soil",bed,V(0,.05f,0),V(1.8f,.14f,1.2f),Wood);for(int j=0;j<5;j++)Form("Autumn shrub",bed,V(-.6f+j*.3f,.25f,Mathf.Sin(j*2)*.22f),V(.5f,.5f,.5f),j%2==0?Gold:Green);
            }
            for(int i=0;i<3;i++){Imported("planter",root,V(5.2f,0,-2+i*4),.65f);}
            for(int i=0;i<4;i++)
            {
                var g=Node("Garage "+i,root,V(-7+i*3.2f,0,-30)).transform;
                Part("Brick garage",g,V(0,1.2f,0),V(3,2.4f,4.5f),Brick,true);Part("Roof",g,V(0,2.45f,0),V(3.2f,.16f,4.7f),Roof);
                Part("Garage door",g,V(0,1.07f,2.28f),V(2.45f,2.1f,.09f),i%2==0?Blue:Green);
                for(int s=-1;s<=1;s+=2)Part("Door handle",g,V(s*.14f,1.1f,2.35f),V(.07f,.22f,.07f),Metal);
            }
            var car=Node("Parked vintage sedan",root,V(11,0,-21)).transform;car.localRotation=Quaternion.Euler(0,90,0);
            Form("Rounded bodywork",car,V(0,.64f,0),V(1.73f,.85f,4.1f),Red);Part("Chassis",car,V(0,.42f,0),V(1.6f,.38f,3.7f),Roof,true);
            Form("Cabin",car,V(0,1.04f,-.12f),V(1.48f,.9f,2.12f),Cream);Part("Windshield",car,V(0,1.18f,.8f),V(1.23f,.48f,.07f),Glass);Part("Back window",car,V(0,1.15f,-1.02f),V(1.19f,.42f,.07f),Glass);
            for(int s=-1;s<=1;s+=2){Part("Side glass",car,V(s*.69f,1.14f,-.15f),V(.06f,.46f,1.3f),Glass);for(int j=-1;j<=1;j+=2){var wheel=Form("Tyre",car,V(s*.82f,.35f,j*1.28f),V(.66f,.22f,.66f),Roof,"tube");wheel.transform.localRotation=Quaternion.Euler(0,0,90);var hub=Form("Hubcap",car,V(s*.94f,.35f,j*1.28f),V(.33f,.05f,.33f),Cream,"tube");hub.transform.localRotation=Quaternion.Euler(0,0,90);}Form("Headlight",car,V(s*.56f,.71f,1.94f),V(.25f,.23f,.12f),Cream);}
        }
        static void ColliderFor(GameObject go)
        {
            var r=go.GetComponentsInChildren<Renderer>();Bounds b=r[0].bounds;foreach(var item in r)b.Encapsulate(item.bounds);
            var c=go.AddComponent<BoxCollider>();c.center=go.transform.InverseTransformPoint(b.center);c.size=b.size;
        }
        static void Building(Transform root,Vector3 pos,float width,float depth,int floors)
        {
            var b=Node("Panel apartment block",root,pos).transform;float h=floors*2.7f;
            Part("Foundation",b,V(0,.34f,0),V(width,.68f,depth),Brick,true);
            Part("Plaster structure",b,V(0,h*.5f+.45f,0),V(width,h,depth),Wall,true);
            for(int end=-1;end<=1;end+=2){Part("End wall cladding",b,V(end*(width*.5f+.015f),h*.5f+.45f,0),V(.045f,h-.15f,depth-.18f),Brick);for(int floor=1;floor<floors;floor++)Part("End seam",b,V(end*(width*.5f+.05f),floor*2.7f+.45f,0),V(.04f,.08f,depth),Frame);}
            Part("Roof cornice",b,V(0,h+.5f,0),V(width+.4f,.35f,depth+.4f),Roof);
            int cols=Mathf.FloorToInt(width/2.5f);
            for(int side=-1;side<=1;side+=2)
            {
                float z=side*(depth*.5f+.025f);
                for(int floor=0;floor<floors;floor++)
                {
                    float y=1.8f+floor*2.7f;
                    Part("Horizontal seam",b,V(0,y+1.25f,z),V(width,.055f,.09f),Brick);
                    for(int i=0;i<cols;i++)
                    {
                        float x=(i-(cols-1)*.5f)*2.5f;
                        Part("Window surround",b,V(x,y,z),V(1.47f,1.55f,.13f),Frame);
                        Part("Recessed glazing",b,V(x,y,z+side*.08f),V(1.23f,1.3f,.04f),Glass);
                        Part("Mullion",b,V(x,y,z+side*.115f),V(.07f,1.36f,.045f),Frame);
                        Part("Sill",b,V(x,y-.79f,z+side*.12f),V(1.54f,.095f,.3f),Cream);
                        if(floor>0&&i%3==1){Part("Balcony slab",b,V(x,y-.77f,z+side*.52f),V(1.9f,.15f,1.15f),Roof);Part("Balcony rail",b,V(x,y-.33f,z+side*1.02f),V(1.86f,.75f,.08f),Metal);}
                    }
                }
                for(int i=-1;i<=1;i+=2)
                {
                    Part("Entrance recess",b,V(i*width*.24f,1.25f,z+side*.15f),V(1.4f,2.45f,.12f),Metal);
                    Part("Entrance canopy",b,V(i*width*.24f,2.6f,z+side*.7f),V(2,.18f,1.5f),Roof);
                }
            }
            // Merge static facade mesh per material, while retaining collider objects.
            var groups=new Dictionary<Material,List<CombineInstance>>();
            foreach(var mf in b.GetComponentsInChildren<MeshFilter>())
            {
                var mr=mf.GetComponent<MeshRenderer>();if(mf.GetComponent<Collider>())continue;
                if(!groups.TryGetValue(mr.sharedMaterial,out var list)){list=new List<CombineInstance>();groups[mr.sharedMaterial]=list;}
                list.Add(new CombineInstance{mesh=mf.sharedMesh,transform=b.worldToLocalMatrix*mf.transform.localToWorldMatrix});mr.enabled=false;
            }
            foreach(var pair in groups){var mesh=new Mesh(){name="Facade "+pair.Key.name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(pair.Value.ToArray(),true,true);string path=Root+"/Meshes/Facade_"+Mathf.RoundToInt(pos.x)+"_"+Mathf.RoundToInt(pos.z)+"_"+pair.Key.name+".asset";var previous=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(previous){EditorUtility.CopySerialized(mesh,previous);UnityEngine.Object.DestroyImmediate(mesh);mesh=previous;EditorUtility.SetDirty(mesh);}else AssetDatabase.CreateAsset(mesh,path);var g=Node("Batched "+pair.Key.name,b,Vector3.zero);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;}
        }
        static void Bench(Transform root,Vector3 p)
        {
            var b=Node("Slatted bench",root,p).transform;
            for(int i=0;i<4;i++){Part("Seat slat",b,V(0,.48f,-.2f+i*.12f),V(1.8f,.065f,.1f),Wood);Part("Back slat",b,V(0,.65f+i*.12f,.29f),V(1.8f,.09f,.07f),Wood);}
            foreach(int i in new[]{-1,1}){Rod("Leg",b,V(i*.7f,0,-.2f),V(i*.7f,.5f,-.2f),.08f,Metal);Rod("Back support",b,V(i*.7f,0,.24f),V(i*.7f,1.1f,.29f),.08f,Metal);}
        }
        static void Lamp(Transform root,Vector3 p)
        {
            var b=Node("Street lamp",root,p).transform;Rod("Post",b,Vector3.zero,V(0,4,0),.15f,Metal);Rod("Arm",b,V(0,4,0),V(.75f,4,0),.09f,Metal);Form("Shade",b,V(.75f,3.93f,0),V(.48f,.2f,.35f),Roof);Form("Glass",b,V(.75f,3.84f,0),V(.35f,.13f,.25f),Gold);
        }
        static DistrictSpot Spot(Transform root,string ru,string en,SpotKind kind,Vector3 p,int story)
        {
            var g=Node(en,root,p);var s=g.AddComponent<DistrictSpot>();s.kind=kind;s.russian=ru;s.english=en;s.requiredStory=story;
            s.standPoint=Node("Stand",g.transform,V(0,.12f,0)).transform;
            Form("Painted marker",g.transform,V(0,.09f,0),V(.7f,.08f,.7f),Gold,"tube");
            var label=Node("World marker",g.transform,V(0,2.35f,0));var tm=label.AddComponent<TextMesh>();tm.text=ru;tm.font=UiFont;tm.fontSize=64;tm.characterSize=.055f;tm.anchor=TextAnchor.MiddleCenter;tm.color=Color.white;label.GetComponent<MeshRenderer>().sharedMaterial=UiFont.material;label.AddComponent<DistrictBillboard>();return s;
        }
        static void Sign(Transform p,string text,Vector3 pos,Material material,float size,float yaw=180)
        {
            var g=Node("Sign "+text,p,pos);g.transform.localRotation=Quaternion.Euler(0,yaw,0);
            var mesh=g.AddComponent<TextMesh>();mesh.text=text;mesh.font=D78Art.UiFont;mesh.fontSize=64;mesh.characterSize=size;mesh.anchor=TextAnchor.MiddleCenter;mesh.alignment=TextAlignment.Center;mesh.color=material.color;
            g.GetComponent<MeshRenderer>().sharedMaterial=D78Art.UiFont.material;
        }
    }
}
