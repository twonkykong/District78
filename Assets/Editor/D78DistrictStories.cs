using System.Collections.Generic;
using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78DistrictStories
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static void Build(Transform world,ref DistrictSpot[] original,ref Renderer[] oldUpgrades)
        {
            var spots=new List<DistrictSpot>(original);
            var upgrades=new List<Renderer>(oldUpgrades);
            var root=Node("Living neighborhood",world,Vector3.zero).transform;
            string[] ru={"Славка","Ренат","Лена","Аркадий","Гена","Вера","Саныч","Костя","Нина Петровна","Дядя Федя","Кладовщик Игорь","Тренер Олег"};
            string[] en={"Slava","Renat","Lena","Arkady","Gena","Vera","Sanych","Kostya","Nina","Uncle Fedya","Igor","Coach Oleg"};
            // Each quest giver stands next to their actual activity/landmark, not in an arbitrary field.
            Vector3[] positions={V(-3.9f,0,1.1f),V(-48,0,-35),V(31,0,56),V(-59.7f,0,24),V(20,0,68),V(5,0,67),V(61,0,24),V(23.5f,0,7.8f),V(-70,0,29),V(2.6f,0,-57),V(-9.8f,0,-5.7f),V(50,0,45)};
            Material[] outfits={Blue,Red,Teal,Wood,Ochre,Green,Blue,Red,Olive,Wood,Teal,Blue};
            for(int i=0;i<ru.Length;i++)
            {
                var a=Person("Quest resident "+i,outfits[i],i==2||i==5||i==8,i==2||i==5||i==8?4:i%4);
                a.transform.SetParent(root,false);a.transform.position=positions[i];a.transform.rotation=Quaternion.Euler(0,i%2==0?90:270,0);
                var s=D78World.Spot(root,ru[i],en[i],SpotKind.Quest,positions[i]+V(i%2==0?1:-1,0,0),0);s.contentId=i;
                // One label per quest NPC. Keep interaction position separate from visual name.
                var label=s.transform.Find("World marker");
                label.SetParent(a.transform,false);
                label.localPosition=V(0,2.48f,0);
                var billboard=label.GetComponent<DistrictBillboard>();billboard.owner=s;
                s.contentMarker=label.gameObject;
                spots.Add(s);
            }
            DistrictSpot Add(string r,string e,SpotKind kind,Vector3 p,int id=0)
            {
                var s=D78World.Spot(root,r,e,kind,p,0);s.contentId=id;spots.Add(s);return s;
            }
            Add("ЖУРНАЛ","JOURNAL",SpotKind.Journal,V(-3.4f,0,4.2f));
            Add("ДЕЛА ДНЯ","DAILY TASKS",SpotKind.Contract,V(4.5f,0,-3.0f));
            Add("ВЫБОР КОМПАНИИ","CHOOSE CREW",SpotKind.Crew,V(5,0,69));
            var north=Node("North meeting place",root,V(-48,0,-33)).transform;
            Part("Crew board",north,V(0,1.55f,0),V(1.7f,.52f,.09f),Blue,true);Rod("Crew board support",north,V(0,0,0),V(0,1.55f,0),.09f,Metal);
            D78World.Sign(north,"СЕВЕРНЫЕ",V(0,1.55f,-.065f),Cream,.024f);
            var factory=Node("Factory meeting place",root,V(20,0,70)).transform;
            Part("Crew board",factory,V(0,1.55f,0),V(1.7f,.52f,.09f),Red,true);Rod("Crew board support",factory,V(0,0,0),V(0,1.55f,0),.09f,Metal);
            D78World.Sign(factory,"ЗАВОДСКИЕ",V(0,1.55f,-.065f),Cream,.022f);
            Add("ЗАБЕГ","RACE",SpotKind.Race,V(0,0,15));
            // Central pedestrian axis and the main asphalt road: no fenced playground or sports-ring barriers.
            Vector3[] course={V(0,0,10),V(0,0,3),V(0,0,-5),V(0,0,-13),V(0,0,-21),V(8,0,-22),V(16,0,-22),V(24,0,-22)};
            for(int i=0;i<course.Length;i++)
            {
                var cp=Add("ОТМЕТКА "+(i+1),"CHECKPOINT "+(i+1),SpotKind.Checkpoint,course[i],i);
                var ring=Form("Race checkpoint",cp.transform,V(0,.12f,0),V(2.6f,.035f,2.6f),Gold,"tube");
                Rod("Checkpoint flag",cp.transform,V(1.15f,0,0),V(1.15f,1.8f,0),.075f,Blue);
                Part("Race pennant",cp.transform,V(1.38f,1.67f,0),V(.46f,.30f,.055f),Red);
                foreach(var collider in cp.GetComponentsInChildren<Collider>(true))collider.enabled=false;
                cp.gameObject.SetActive(false);
            }
            Vector3[] items={V(-60,0,27),V(6,0,-57),V(-15,0,70),V(42,0,-59)};
            string[] ir={"ПИСЬМО","КЛЮЧ","КНИГА","ГРАМОТА"},ie={"LETTER","KEY","BOOK","CERTIFICATE"};
            for(int i=0;i<items.Length;i++)
            {
                var s=Add(ir[i],ie[i],SpotKind.Collectible,items[i],i);
                Part("Quest object",s.transform,V(0,.20f,0),V(.34f,.18f,.24f),i==1?Gold:i==2?Red:Cream);
                Part("Quest object seal",s.transform,V(0,.30f,0),V(.12f,.025f,.12f),i==1?Metal:Red);s.gameObject.SetActive(false);
            }
            // Social table: actual tile geometry and accessible interaction point.
            var table=Node("Domino courtyard table",root,V(-57,0,24)).transform;
            Part("Table top",table,V(0,.82f,0),V(1.32f,.11f,.88f),Wood,true);
            foreach(float x in new[]{-.48f,.48f})foreach(float z in new[]{-.30f,.30f})Part("Table leg",table,V(x,.41f,z),V(.10f,.82f,.10f),Metal);
            for(int i=0;i<7;i++)
            {
                float x=(i-3)*.14f;Part("Domino tile",table,V(x,.895f,0),V(.12f,.035f,.25f),Cream);
                for(int j=0;j<i%4;j++)Part("Domino dot",table,V(x+(j%2-.5f)*.05f,.917f,(j/2-.5f)*.08f),V(.022f,.009f,.022f),Roof);
            }
            D78World.Bench(root,V(-57,0,25.2f));
            Add("ДОМИНО","DOMINO",SpotKind.Domino,V(-58.3f,0,24));
            // Gym annex contains two genuinely different activities, not reskins of the timing bar.
            var annex=Node("Sports club annex",root,V(54,0,48)).transform;
            Part("Annex floor",annex,V(-2.2f,.055f,0),V(4.1f,.11f,5.3f),Path,true);
            Part("Annex back wall",annex,V(-2.2f,1.4f,2.7f),V(4.2f,2.8f,.17f),Brick,true);
            Part("Annex side wall",annex,V(-4.3f,1.4f,0),V(.17f,2.8f,5.5f),Wall,true);
            Part("Annex sign",annex,V(-2.2f,2.4f,2.58f),V(3.5f,.47f,.08f),Red);
            D78World.Sign(annex,"ПАМЯТЬ И РЕАКЦИЯ",V(-2.2f,2.4f,2.52f),Cream,.023f);
            for(int i=0;i<2;i++)
            {
                float x=-3.25f+i*2.15f;
                var board=Node(i==0?"Memory station":"Reaction station",annex,V(x,0,1.4f)).transform;
                Part("Station base",board,V(0,.35f,0),V(1.12f,.70f,.68f),Blue,true);
                Part("Station panel",board,V(0,1.12f,.25f),V(1.12f,.86f,.14f),Wood,true);
                for(int j=0;j<3;j++)Form("Signal lamp",board,V((j-1)*.31f,1.2f,.13f),V(.22f,.22f,.10f),j==0?Red:j==1?Gold:Green);
                D78World.Sign(board,i==0?"ПАМЯТЬ":"РЕАКЦИЯ",V(0,1.47f,.14f),Cream,.014f);
                Add(i==0?"ПАМЯТЬ":"РЕАКЦИЯ",i==0?"MEMORY":"REACTION",i==0?SpotKind.Memory:SpotKind.Reaction,board.position+V(0,0,-1.8f));
            }
            // Gym set dressing and unlockable tiers. Each group has a root renderer solely for the existing upgrade API.
            var gym=world.Find("District sports club");
            if(gym)
            {
                Part("Gym trophy shelf",gym,V(3.5f,1.05f,4.0f),V(2.1f,.12f,.48f),Wood,true);
                for(int i=0;i<3;i++){Form("Trophy cup",gym,V(2.8f+i*.65f,1.31f,4.0f),V(.31f,.36f,.31f),Gold,"tube");Part("Trophy base",gym,V(2.8f+i*.65f,1.16f,4.0f),V(.30f,.10f,.30f),Roof);}
                Part("Training poster",gym,V(-3.3f,2.04f,4.26f),V(1.28f,1.02f,.045f),Cream);
                D78World.Sign(gym,"СПОРТ — СИЛА",V(-3.3f,2.20f,4.22f),Red,.014f);
                Part("Equipment rack",gym,V(4.3f,.62f,.4f),V(.85f,1.24f,.45f),Wood,true);
                for(int i=0;i<3;i++)for(int j=0;j<2;j++){float x=4.05f+j*.48f,y=.35f+i*.36f;Rod("Dumbbell handle",gym,V(x-.14f,y,.13f),V(x+.14f,y,.13f),.055f,Metal);Form("Iron dumbbell",gym,V(x-.15f,y,.13f),V(.15f,.18f,.18f),Roof);Form("Iron dumbbell",gym,V(x+.15f,y,.13f),V(.15f,.18f,.18f),Roof);}
                for(int i=0;i<3;i++)
                {
                    var g=Node("Gym tier "+(i+4),gym,Vector3.zero);var marker=g.AddComponent<MeshRenderer>();marker.enabled=false;upgrades.Add(marker);
                    if(i==0)
                    {
                        Part("Fresh wall paint",g.transform,V(0,2.3f,4.29f),V(4.8f,1.4f,.04f),Cream);
                        D78World.Sign(g.transform,"РАЙОН 78",V(0,2.31f,4.24f),Red,.039f);
                    }
                    else if(i==1)
                    {
                        for(int j=0;j<3;j++){Part("New club flag",g.transform,V(-4.82f,2.0f,-1+j*1.4f),V(.035f,.90f,.65f),j%2==0?Red:Blue);}
                        Part("Champions board",g.transform,V(3.6f,2.52f,4.22f),V(1.9f,.45f,.04f),Gold);
                    }
                    else
                    {
                        Part("Champion banner",g.transform,V(0,3.04f,-4.76f),V(3.3f,.55f,.06f),Gold);
                        D78World.Sign(g.transform,"КЛУБ ЧЕМПИОНОВ",V(0,3.04f,-4.81f),Red,.026f);
                        for(int j=0;j<4;j++)Form("Champion medal",g.transform,V(-1.3f+j*.87f,2.4f,4.19f),V(.36f,.36f,.08f),Gold);
                    }
                    g.SetActive(false);
                }
            }
            // Period-inspired parked sedan, original low-poly mesh pieces.
            Car(root,V(10.0f,0,-24.8f),90,Teal);
            Car(root,V(18.5f,0,-24.8f),90,Cream);
            original=spots.ToArray();oldUpgrades=upgrades.ToArray();
        }
        static void Car(Transform root,Vector3 p,float yaw,Material paint)
        {
            var car=Node("1970s sedan",root,p).transform;car.localRotation=Quaternion.Euler(0,yaw,0);
            Part("Car body",car,V(0,.60f,0),V(1.58f,.67f,3.35f),paint,true);
            Part("Car roof",car,V(0,1.18f,-.15f),V(1.33f,.23f,1.62f),paint);
            Part("Car cabin",car,V(0,.97f,-.15f),V(1.30f,.40f,1.58f),DarkGlass,true);
            foreach(float x in new[]{-.69f,.69f})foreach(float z in new[]{-1.10f,1.10f})
            {var w=Form("Tyre",car,V(x,.35f,z),V(.65f,.24f,.65f),Roof,"tube");w.transform.localRotation=Quaternion.Euler(0,0,90);var hub=Form("Hubcap",car,V(x+Mathf.Sign(x)*.13f,.35f,z),V(.31f,.05f,.31f),Frame,"tube");hub.transform.localRotation=Quaternion.Euler(0,0,90);}
            foreach(float z in new[]{-1.70f,1.70f})Part("Chrome bumper",car,V(0,.49f,z),V(1.54f,.13f,.12f),Frame);
            foreach(float x in new[]{-.53f,.53f}){Part("Headlight",car,V(x,.72f,1.69f),V(.31f,.19f,.07f),Cream);Part("Tail light",car,V(x,.70f,-1.69f),V(.31f,.17f,.07f),Red);}
        }
    }
}
