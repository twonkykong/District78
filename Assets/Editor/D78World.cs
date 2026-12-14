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
            Part("Ground",root,V(0,-.22f,0),V(240,.4f,240),Grass,true);
            Part("Main asphalt",root,V(0,.005f,-22),V(124,.07f,7),Asphalt,true);
            Part("Walkway",root,V(0,.02f,0),V(5,.1f,38),Path,true);
            Part("Crossing",root,V(0,.025f,5),V(59,.1f,4),Path,true);
            Part("Sports yard",root,V(15,.02f,13),V(20,.12f,19),Asphalt,true);
            for(int i=-3;i<=3;i++)Part("Road stripe",root,V(i*8,.05f,-22),V(3,.015f,.12f),Cream);
            Building(root,V(-34,0,9),28,10,5);Building(root,V(23,0,35),30,9,5);Building(root,V(-31,0,-13),29,8,5);
            Building(root,V(43,0,-8),10,32,5);Building(root,V(35,0,-39),38,10,5);Building(root,V(-25,0,-43),32,10,5);
            Building(root,V(-49,0,23),10,34,5);Building(root,V(0,0,48),35,10,5);
            // The exterior is a backdrop, not a walkable void. Rows screen the actual boundary.
            for(int i=-2;i<=2;i++){Building(root,V(i*43,0,108),32,11,7,false);Building(root,V(i*43,0,-108),32,11,6,false);}
            for(int i=-1;i<=1;i++){Building(root,V(-108,0,i*55),12,33,7,false);Building(root,V(108,0,i*55),12,33,7,false);}
            Part("South pavement",root,V(0,.035f,-29),V(110,.10f,3.8f),Path,true);
            Part("East lane",root,V(30,.015f,0),V(6,.08f,62),Asphalt,true);
            Part("East pavement",root,V(35,.04f,0),V(2.8f,.1f,62),Path,true);
            Part("North walk",root,V(0,.035f,28),V(48,.10f,3.6f),Path,true);
            for(int i=0;i<15;i++)
            {
                float x=(i%2==0?-1:1)*(9+i%3*3);float z=-16+i*3.1f;
                Tree(root,V(x,0,z),3.7f+i%4*.55f,i);
            }
            // Explicit fence geometry and collision sizes. Leave a 5 m central opening
            // and a second 3.5 m opening on the east approach to the playground.
            var playgroundFence=Node("Playground fence with entrances",root,V(0,0,24)).transform;
            void FenceSection(float left,float right)
            {
                float width=right-left;
                var section=Node("Fence section",playgroundFence,V((left+right)*.5f,0,0)).transform;
                Part("Fence lower rail",section,V(0,.27f,0),V(width,.16f,.12f),Blue);
                Part("Fence upper rail",section,V(0,.81f,0),V(width,.13f,.12f),Blue);
                int count=Mathf.Max(2,Mathf.CeilToInt(width/.55f)+1);
                for(int k=0;k<count;k++)
                    Part("Fence picket",section,V(Mathf.Lerp(-width*.5f,width*.5f,k/(float)(count-1)),.49f,0),V(.11f,.98f,.15f),Blue);
                var solid=section.gameObject.AddComponent<BoxCollider>();solid.center=V(0,.50f,0);solid.size=V(width+.12f,1f,.18f);
            }
            FenceSection(-9.0f,-2.5f);
            FenceSection(2.5f,3.5f);
            FenceSection(7.0f,10.5f);
            for(int i=0;i<5;i++){Bench(root,V(-5,0,-12+i*7));Lamp(root,V(4,0,-16+i*9));}
            DressCourtyard(root);
            D78DistrictExpansion.Build(root);
            var entrance=Node("Courtyard welcome",root,V(-3.8f,0,3.8f)).transform;
            Part("Noticeboard post",entrance,V(-.65f,.92f,0),V(.12f,1.84f,.12f),Metal);Part("Noticeboard post",entrance,V(.65f,.92f,0),V(.12f,1.84f,.12f),Metal);
            Part("Noticeboard frame",entrance,V(0,1.7f,0),V(1.7f,1.0f,.12f),Wood,true);Part("Noticeboard paper",entrance,V(0,1.7f,-.08f),V(1.52f,.83f,.04f),Cream);
            Sign(entrance,"ОБЪЯВЛЕНИЯ",V(0,1.99f,-.12f),Red,.016f);
            for(int i=0;i<3;i++){Part("Pinned paper",entrance,V(-.47f+i*.47f,1.62f,-.115f),V(.37f,.49f,.025f),White);for(int j=0;j<4;j++)Part("Printed line",entrance,V(-.47f+i*.47f,1.76f-j*.065f,-.135f),V(.26f,.015f,.009f),Concrete);}
            for(int i=0;i<5;i++){float x=9+i*2.5f;Part("Court boundary",root,V(x,.09f,22.0f),V(2.15f,.02f,.08f),Cream);}
            for(int i=0;i<12;i++){float z=-15+i*2.7f;for(int j=0;j<3;j++){var leaf=Part("Fallen leaf",root,V(-4.4f-j*.55f,.015f,z+Mathf.Sin(i+j)*.5f),V(.12f,.013f,.18f),j%2==0?Gold:Brick);leaf.transform.localRotation=Quaternion.Euler(0,i*41+j*68,0);}}
            // Outdoor training equipment.
            var bar=Node("Pull-up station",root,V(8,0,9)).transform;
            Rod("Upright L",bar,V(-.85f,0,0),V(-.85f,2.15f,0),.13f,Metal);
            Rod("Upright R",bar,V(.85f,0,0),V(.85f,2.15f,0),.13f,Metal);
            Rod("Crossbar",bar,V(-.91f,2.15f,0),V(.91f,2.15f,0),.09f,Red);
            var pull=Spot(root,"ТУРНИК","PULL-UP BAR",SpotKind.Pullups,V(8,0,8.0f),1);pull.standPoint.position=V(8,.12f,8.72f);pull.leftGrip=Node("Left grip",bar,V(-.32f,2.15f,0)).transform;pull.rightGrip=Node("Right grip",bar,V(.32f,2.15f,0)).transform;spots.Add(pull);
            var gym=Node("District sports club",root,V(-12,0,10)).transform;
            Part("Gym floor",gym,V(0,.05f,0),V(10,.1f,9),Path,true);
            Part("Back wall",gym,V(0,1.7f,4.5f),V(10,3.4f,.25f),Brick,true);
            Part("Left wall",gym,V(-5,1.7f,1.8f),V(.25f,3.4f,5.5f),Wall,true);
            Part("Right wall",gym,V(5,1.7f,1.8f),V(.25f,3.4f,5.5f),Wall,true);
            Part("Painted lower wall",gym,V(0,.73f,4.32f),V(9.7f,1.38f,.06f),Blue);
            Part("Club sign board",gym,V(0,2.8f,4.28f),V(4.7f,.63f,.08f),Red);
            Sign(gym,"СПОРТКЛУБ",V(0,2.8f,4.2f),Cream,.037f);
            for(int i=0;i<3;i++){Part("Roof support",gym,V(-3.7f+i*3.7f,3.35f,1.3f),V(.18f,.18f,6.1f),Metal);}
            Part("Club roof",gym,V(0,3.55f,0),V(10.3f,.18f,9.3f),Roof);
            Part("Front left",gym,V(-3.45f,1.7f,-4.5f),V(3.1f,3.4f,.25f),Brick,true);Part("Front right",gym,V(3.45f,1.7f,-4.5f),V(3.1f,3.4f,.25f),Brick,true);Part("Front lintel",gym,V(0,2.95f,-4.5f),V(3.8f,.9f,.25f),Wall,true);
            Part("Door jamb L",gym,V(-1.85f,1.1f,-4.65f),V(.14f,2.2f,.19f),Metal,true);Part("Door jamb R",gym,V(1.85f,1.1f,-4.65f),V(.14f,2.2f,.19f),Metal,true);
            Part("Club exterior sign",gym,V(0,2.98f,-4.68f),V(3.5f,.62f,.1f),Red);Sign(gym,"СПОРТКЛУБ",V(0,2.98f,-4.75f),Cream,.029f);
            Part("Left front infill",gym,V(-5,1.7f,-2.55f),V(.25f,3.4f,3.2f),Brick,true);Part("Right front infill",gym,V(5,1.7f,-2.55f),V(.25f,3.4f,3.2f),Brick,true);
            for(int i=0;i<3;i++){Part("Ceiling fixture",gym,V(-3+i*3,3.39f,0),V(1.2f,.1f,.32f),Cream);}
            for(int i=0;i<4;i++){Part("Locker",gym,V(-4.3f+i*.65f,1.03f,3.95f),V(.59f,1.82f,.66f),Metal);Part("Locker handle",gym,V(-4.12f+i*.65f,1.02f,3.58f),V(.045f,.18f,.06f),Cream);}
            Part("Notice board",gym,V(3.2f,2.02f,4.15f),V(2.1f,1.12f,.08f),Wood);for(int i=0;i<3;i++)Part("Training notes",gym,V(2.6f+i*.55f,2.02f,4.09f),V(.4f,.68f,.03f),Cream);
            for(int i=0;i<3;i++){Part("Rubber mat",gym,V(-3+i*3,.13f,1),V(2.2f,.04f,2.5f),Roof);}
            var weightRoot=Node("Barbell",gym,V(-2,.96f,1.5f)).transform;
            Rod("Barbell shaft",weightRoot,V(-1.05f,0,0),V(1.05f,0,0),.045f,Metal);
            foreach(float x in new[]{-.88f,.88f}){var weight=Form("Iron plate",weightRoot,V(x,0,0),V(.46f,.14f,.46f),Roof,"tube");weight.transform.localRotation=Quaternion.Euler(0,0,90);}
            var weights=Spot(root,"ШТАНГА","WEIGHTS",SpotKind.Weights,V(-14,0,10.6f),1);weights.standPoint.position=V(-14,.12f,10.72f);weights.equipment=weightRoot;weights.leftGrip=Node("Left grip",weightRoot,V(-.30f,0,0)).transform;weights.rightGrip=Node("Right grip",weightRoot,V(.30f,0,0)).transform;spots.Add(weights);
            Rod("Bag rack",gym,V(2,0,2.8f),V(2,2.9f,2.8f),.13f,Metal);
            Rod("Bag hanger",gym,V(2,2.9f,2.8f),V(2,2.9f,1.5f),.09f,Metal);
            Rod("Chain",gym,V(2,2.9f,1.5f),V(2,2.35f,1.5f),.035f,Metal);
            var bagRoot=Node("Swing pivot",gym,V(2,2.35f,1.5f)).transform;
            Form("Leather punching bag",bagRoot,V(0,-.65f,0),V(.45f,1.25f,.45f),Red,"limb");
            var bag=Spot(root,"ГРУША","PUNCHING BAG",SpotKind.Bag,V(-10,0,10.3f),2);bag.standPoint.position=V(-10,.12f,10.72f);bag.equipment=bagRoot;spots.Add(bag);
            var rope=Spot(root,"СКАКАЛКА","JUMP ROPE",SpotKind.Rope,V(9,0,17),2);var ropeLine=Node("Skipping rope",rope.transform,Vector3.zero).AddComponent<LineRenderer>();ropeLine.sharedMaterial=Metal;ropeLine.useWorldSpace=true;ropeLine.startWidth=ropeLine.endWidth=.027f;ropeLine.positionCount=25;ropeLine.enabled=false;rope.rope=ropeLine;spots.Add(rope);
            var ring=Node("Training ring",root,V(19,0,14)).transform;
            Part("Ring mat",ring,V(0,.13f,0),V(8,.26f,8),Blue,true);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Rod("Corner post",ring,V(i*3.9f,.2f,j*3.9f),V(i*3.9f,1.75f,j*3.9f),.22f,i==j?Red:Blue);
            for(int i=0;i<3;i++){float y=.65f+i*.45f;Rod("Rope",ring,V(-3.9f,y,3.9f),V(3.9f,y,3.9f),.075f,Cream);Rod("Rope",ring,V(-3.9f,y,-3.9f),V(-3.9f,y,3.9f),.075f,Cream);Rod("Rope",ring,V(3.9f,y,-3.9f),V(3.9f,y,3.9f),.075f,Cream);Rod("Rope",ring,V(-3.9f,y,-3.9f),V(3.9f,y,-3.9f),.075f,Cream);}
            // Invisible collision perimeter. The entrance is handled by the tournament prompt.
            for(int i=-1;i<=1;i+=2){var w=Node("Ring barrier",ring,V(i*4,1,0));var c=w.AddComponent<BoxCollider>();c.size=V(.2f,2,8);w=Node("Ring barrier",ring,V(0,1,i*4));c=w.AddComponent<BoxCollider>();c.size=V(8,2,.2f);}
            spots.Add(Spot(root,"ТУРНИР","TOURNAMENT",SpotKind.Arena,V(19,0,8.7f),2));
            arenaPlayer=Node("Player start",ring,V(0,.27f,-1.7f)).transform;arenaRival=Node("Rival start",ring,V(0,.27f,1.7f)).transform;
            var coach=Person("Coach Mikhalych",Teal);coach.transform.SetParent(root,false);coach.transform.localPosition=V(2,0,4);coach.transform.rotation=Quaternion.Euler(0,180,0);
            spots.Add(Spot(root,"ТРЕНЕР МИХАЛЫЧ","COACH MIKHALYCH",SpotKind.Trainer,V(2,0,2.8f),0));
            var shop=Node("Kiosk",root,V(6,0,-8)).transform;
            Part("Shop back",shop,V(0,1.5f,1.4f),V(4,3,.18f),Wall,true);Part("Shop left",shop,V(-2,1.5f,0),V(.18f,3,2.8f),Wall,true);Part("Shop right",shop,V(2,1.5f,0),V(.18f,3,2.8f),Wall,true);Part("Shop roof",shop,V(0,3.05f,0),V(4.3f,.18f,3),Roof);Part("Shop front",shop,V(-.65f,1.5f,-1.4f),V(2.7f,3,.18f),Wall,true);Part("Awning",shop,V(0,2.7f,-1.7f),V(4.5f,.15f,1.1f),Red);Part("Window",shop,V(-.65f,1.55f,-1.52f),V(2.1f,1.2f,.08f),Glass);
            Part("Shop sign plate",shop,V(0,2.35f,-1.52f),V(3.2f,.45f,.08f),Red);Sign(shop,"ПРОДУКТЫ",V(0,2.35f,-1.58f),Cream,.025f);
            spots.Add(Spot(root,"МАГАЗИН","SHOP",SpotKind.Shop,V(5.3f,0,-7.3f),1));
            spots.Add(Spot(root,"ДОМ","HOME",SpotKind.Home,V(-6.2f,0,-13),1));
            var neighbor=Person("Neighbor",Green);neighbor.transform.SetParent(root,false);neighbor.transform.localPosition=V(-7,0,-3);
            var job=Spot(root,"ПОДРАБОТКА","ODD JOB",SpotKind.Job,V(-7,0,-1.9f),1);D78DistrictExpansion.SetupJob(root,job);spots.Add(job);
            D78ExtraActivities.Build(root,spots,job,gym,shop);
            spots.Add(Spot(root,"УЛУЧШИТЬ ЗАЛ","RESTORE GYM",SpotKind.Upgrade,V(-12,0,6.6f),2));
            var upgradeList=new List<Renderer>();
            upgradeList.Add(Part("New wall panel",gym,V(0,1.3f,4.32f),V(4,1.9f,.07f),Cream).GetComponent<Renderer>());
            upgradeList.Add(Form("New kettlebell",gym,V(-1,.35f,2.7f),V(.5f,.5f,.5f),Gold).GetComponent<Renderer>());
            upgradeList.Add(Part("New floor mat",gym,V(0,.15f,-1),V(3,.05f,2.3f),Blue).GetComponent<Renderer>());
            upgrades=upgradeList.ToArray();
            for(int i=-1;i<=1;i+=2){var w=Node("Boundary fence",root,V(i*99,1,0));Part("Fence wall",w.transform,Vector3.zero,V(.3f,2,198),Brick,true);w=Node("Boundary fence",root,V(0,1,i*99));Part("Fence wall",w.transform,Vector3.zero,V(198,2,.3f),Brick,true);}
            spawn=Node("Spawn",root,V(0,.15f,-2.5f)).transform;
            return spots.ToArray();
        }
        internal static void Tree(Transform root,Vector3 p,float h,int seed)
        {
            D78ExtraActivities.Tree(root,p,h,seed);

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
            // No fabricated car: use marked parking bays until a suitable licensed period model is imported.
            for(int i=0;i<5;i++){Part("Parking bay",root,V(7+i*2.7f,.053f,-25.1f),V(.075f,.012f,4.8f),Cream);}

        }
        static void ColliderFor(GameObject go)
        {
            var r=go.GetComponentsInChildren<Renderer>();Bounds b=r[0].bounds;foreach(var item in r)b.Encapsulate(item.bounds);
            var c=go.AddComponent<BoxCollider>();c.center=go.transform.InverseTransformPoint(b.center);c.size=b.size;
        }
        internal static void Building(Transform root,Vector3 pos,float width,float depth,int floors,bool detailed=true)
        {
            var b=Node("Panel apartment block",root,pos).transform;float h=floors*2.7f;
            Part("Foundation",b,V(0,.32f,0),V(width+.04f,.64f,depth+.04f),Brick,true);
            Part("Plaster structure",b,V(0,h*.5f+.64f,0),V(width,h,depth),Wall,true);
            if(detailed)for(int side=-1;side<=1;side+=2)
            {
                Part("Weathered concrete plinth",b,V(0,.82f,side*(depth*.5f+.04f)),V(width,.36f,.10f),Concrete);
                for(int k=1;k<floors;k++)Part("Panel band",b,V(0,k*2.7f+.64f,side*(depth*.5f+.06f)),V(width,.12f,.09f),Concrete);
            }
            for(int end=-1;end<=1;end+=2){Part("End wall cladding",b,V(end*(width*.5f+.04f),h*.5f+.64f,0),V(.045f,h-.15f,depth-.18f),Brick);for(int floor=1;floor<floors;floor++)Part("End seam",b,V(end*(width*.5f+.08f),floor*2.7f+.64f,0),V(.04f,.08f,depth),Frame);}
            Part("Roof cornice",b,V(0,h+.70f,0),V(width+.4f,.35f,depth+.4f),Roof);
            int cols=Mathf.FloorToInt(width/(detailed?2.5f:3.2f));
            for(int side=-1;side<=1;side+=2)
            {
                float z=side*(depth*.5f+.085f);
                for(int floor=0;floor<floors;floor++)
                {
                    float y=2.0f+floor*2.7f;
                    Part("Horizontal seam",b,V(0,y+1.25f,z),V(width,.055f,.09f),Brick);
                    for(int i=0;i<cols;i++)
                    {
                        float x=(i-(cols-1)*.5f)*(detailed?2.5f:3.2f);
                        Part("Window surround",b,V(x,y,z),V(1.47f,1.55f,.13f),Frame);
                        int variation=Mathf.Abs(Mathf.RoundToInt(pos.x)*17+Mathf.RoundToInt(pos.z)*31+i*11+floor*7+side*3)%11;
                        Part("Recessed glazing",b,V(x,y,z+side*.08f),V(1.23f,1.3f,.04f),variation<3?DarkGlass:Glass);
                        if(detailed&&variation%3==0)
                        {
                            float curtainX=x+(variation%2==0?-.30f:.30f);
                            Part("Window curtain",b,V(curtainX,y,z+side*.106f),V(.51f,1.24f,.025f),variation==0?Cream:Curtain);
                        }
                        if(detailed){Part("Mullion",b,V(x,y,z+side*.115f),V(.07f,1.36f,.045f),Frame);
                        Part("Sill",b,V(x,y-.79f,z+side*.12f),V(1.54f,.095f,.3f),Cream);}
                        if(detailed&&floor>0&&i%3==1){Part("Balcony slab",b,V(x,y-.77f,z+side*.52f),V(1.9f,.15f,1.15f),Roof);Part("Balcony rail",b,V(x,y-.33f,z+side*1.02f),V(1.86f,.75f,.08f),Metal);for(int k=-1;k<=1;k+=2)Part("Balcony side",b,V(x+k*.93f,y-.33f,z+side*.53f),V(.08f,.75f,1.03f),Metal);}
                    }
                }
                for(int i=-1;i<=1;i+=2)
                {
                    Part("Entrance recess",b,V(i*width*.24f,1.25f,z+side*.15f),V(1.4f,2.45f,.12f),Metal);
                    Part("Entrance canopy",b,V(i*width*.24f,2.6f,z+side*.7f),V(2,.18f,1.5f),Roof);
                    if(detailed)
                    {
                        float x=i*width*.24f;
                        Part("Painted entrance door",b,V(x,1.25f,z+side*.22f),V(1.18f,2.12f,.06f),i==1?Teal:Wood);
                        Part("Door glass",b,V(x,1.75f,z+side*.265f),V(.66f,.55f,.025f),DarkGlass);
                        Part("Door pull",b,V(x+.43f,1.06f,z+side*.30f),V(.055f,.29f,.07f),Metal);
                        Part("Entrance light",b,V(x,2.41f,z+side*.25f),V(.28f,.14f,.12f),Cream);
                        Part("Concrete step",b,V(x,.11f,z+side*.51f),V(1.72f,.20f,.68f),Concrete,true);
                    }
                }
            }
            // Merge static facade mesh per material, while retaining collider objects.
            var groups=new Dictionary<Material,List<CombineInstance>>();var merged=new List<GameObject>();
            foreach(var mf in b.GetComponentsInChildren<MeshFilter>())
            {
                var mr=mf.GetComponent<MeshRenderer>();if(mf.GetComponent<Collider>())continue;
                if(!groups.TryGetValue(mr.sharedMaterial,out var list)){list=new List<CombineInstance>();groups[mr.sharedMaterial]=list;}
                list.Add(new CombineInstance{mesh=mf.sharedMesh,transform=b.worldToLocalMatrix*mf.transform.localToWorldMatrix});merged.Add(mf.gameObject);mr.enabled=false;
            }
            foreach(var pair in groups){var mesh=new Mesh(){name="Facade "+pair.Key.name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(pair.Value.ToArray(),true,true);string path=Root+"/Meshes/Facade_"+Mathf.RoundToInt(pos.x)+"_"+Mathf.RoundToInt(pos.z)+"_"+pair.Key.name+".asset";var previous=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(previous){EditorUtility.CopySerialized(mesh,previous);UnityEngine.Object.DestroyImmediate(mesh);mesh=previous;EditorUtility.SetDirty(mesh);}else AssetDatabase.CreateAsset(mesh,path);var g=Node("Batched "+pair.Key.name,b,Vector3.zero);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;}
            foreach(var item in merged)UnityEngine.Object.DestroyImmediate(item);
        }
        internal static void Bench(Transform root,Vector3 p)
        {
            var b=Node("Slatted bench",root,p).transform;
            for(int i=0;i<4;i++){Part("Seat slat",b,V(0,.48f,-.2f+i*.12f),V(1.8f,.065f,.1f),Wood);Part("Back slat",b,V(0,.65f+i*.12f,.29f),V(1.8f,.09f,.07f),Wood);}
            foreach(int i in new[]{-1,1}){Rod("Leg",b,V(i*.7f,0,-.2f),V(i*.7f,.5f,-.2f),.08f,Metal);Rod("Back support",b,V(i*.7f,0,.24f),V(i*.7f,1.1f,.29f),.08f,Metal);}
        }
        internal static void Lamp(Transform root,Vector3 p)
        {
            var b=Node("Street lamp",root,p).transform;Rod("Post",b,Vector3.zero,V(0,4,0),.15f,Metal);Rod("Arm",b,V(0,4,0),V(.75f,4,0),.09f,Metal);Form("Shade",b,V(.75f,3.93f,0),V(.48f,.2f,.35f),Roof);Form("Glass",b,V(.75f,3.84f,0),V(.35f,.13f,.25f),Gold);
        }
        internal static DistrictSpot Spot(Transform root,string ru,string en,SpotKind kind,Vector3 p,int story)
        {
            var g=Node(en,root,p);var s=g.AddComponent<DistrictSpot>();s.kind=kind;s.russian=ru;s.english=en;s.requiredStory=story;
            s.standPoint=Node("Stand",g.transform,V(0,.12f,0)).transform;
            Form("Painted marker",g.transform,V(0,.09f,0),V(.7f,.08f,.7f),Gold,"tube");
            var label=Node("World marker",g.transform,V(0,2.35f,0));var tm=label.AddComponent<TextMesh>();tm.text=ru;tm.font=UiFont;tm.fontSize=64;tm.characterSize=.018f;tm.anchor=TextAnchor.MiddleCenter;tm.color=Color.white;label.GetComponent<MeshRenderer>().sharedMaterial=WorldFont();label.AddComponent<DistrictBillboard>();return s;
        }
        internal static void Sign(Transform p,string text,Vector3 pos,Material material,float size,float yaw=0)
        {
            var g=Node("Sign "+text,p,pos);g.transform.localRotation=Quaternion.Euler(0,yaw,0);
            var mesh=g.AddComponent<TextMesh>();mesh.text=text;mesh.font=D78Art.UiFont;mesh.fontSize=64;mesh.characterSize=size;mesh.anchor=TextAnchor.MiddleCenter;mesh.alignment=TextAlignment.Center;mesh.color=material.color;
            g.GetComponent<MeshRenderer>().sharedMaterial=WorldFont();g.AddComponent<DistrictSign>();
        }
    }
}
