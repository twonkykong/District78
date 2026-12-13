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
                Imported(i%3==0?"tree-small":"tree-large",root,V(x,0,z),3.7f+i%4*.55f,i%2==0?Green:Grass);
            }
            for(int i=0;i<9;i++){var fence=Imported("fence-low",root,V(-8+i*2.3f,0,24),.95f,Metal);fence.transform.rotation=Quaternion.Euler(0,90,0);}
            for(int i=0;i<5;i++){Bench(root,V(-5,0,-12+i*7));Lamp(root,V(4,0,-16+i*9));}
            // Outdoor training equipment.
            var bar=Node("Pull-up station",root,V(8,0,9)).transform;
            Rod("Upright L",bar,V(-.85f,0,0),V(-.85f,2.4f,0),.13f,Metal);
            Rod("Upright R",bar,V(.85f,0,0),V(.85f,2.4f,0),.13f,Metal);
            Rod("Crossbar",bar,V(-.91f,2.4f,0),V(.91f,2.4f,0),.09f,Red);
            spots.Add(Spot(root,"ТУРНИК","PULL-UP BAR",SpotKind.Pullups,V(8,0,7.6f),1));
            var gym=Node("Open-air gym",root,V(-12,0,10)).transform;
            Part("Gym floor",gym,V(0,.05f,0),V(10,.1f,9),Path,true);
            Part("Back wall",gym,V(0,1.7f,4.5f),V(10,3.4f,.25f),Brick,true);
            Part("Left wall",gym,V(-5,1.7f,1.8f),V(.25f,3.4f,5.5f),Wall,true);
            Part("Right wall",gym,V(5,1.7f,1.8f),V(.25f,3.4f,5.5f),Wall,true);
            Sign(gym,"СПОРТКЛУБ",V(0,2.8f,4.32f),Cream,0.22f);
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
            spawn=Node("Spawn",root,V(0,.15f,-5)).transform;
            return spots.ToArray();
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
            foreach(var pair in groups){var mesh=new Mesh(){name="Facade "+pair.Key.name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(pair.Value.ToArray(),true,true);string path=AssetDatabase.GenerateUniqueAssetPath(Root+"/Meshes/Facade_"+pair.Key.name+".asset");AssetDatabase.CreateAsset(mesh,path);var g=Node("Batched "+pair.Key.name,b,Vector3.zero);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;}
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
            Sign(g.transform,ru,V(0,2.3f,0),Cream,.13f,180);return s;
        }
        static void Sign(Transform p,string text,Vector3 pos,Material material,float size,float yaw=180)
        {
            var g=Node("Sign "+text,p,pos);g.transform.localRotation=Quaternion.Euler(0,yaw,0);
            var mesh=g.AddComponent<TextMesh>();mesh.text=text;mesh.font=D78Art.UiFont;mesh.fontSize=64;mesh.characterSize=size;mesh.anchor=TextAnchor.MiddleCenter;mesh.alignment=TextAlignment.Center;mesh.color=material.color;
            g.GetComponent<MeshRenderer>().sharedMaterial=D78Art.UiFont.material;
        }
    }
}
