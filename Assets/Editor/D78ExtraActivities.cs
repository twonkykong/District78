using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78ExtraActivities
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static GameObject Tree(Transform root,Vector3 position,float height,int seed)
        {
            return D78CartoonYard.Tree(root,position,height,seed);
        }
        public static void Build(Transform root,List<DistrictSpot> spots,DistrictSpot job,Transform gym,Transform shop)
        {
            // Door leaf on a real hinge, with a matching moving collider.
            var hinge=Node("Shop door hinge",shop,V(.72f,0,-1.42f));var door=hinge.AddComponent<DistrictDoor>();door.panel=Node("Door pivot",hinge.transform,Vector3.zero).transform;
            Part("Door leaf",door.panel,V(.57f,1.05f,0),V(1.14f,2.1f,.10f),Wood,true);Part("Door window",door.panel,V(.57f,1.54f,-.058f),V(.84f,.71f,.03f),Glass);Part("Handle",door.panel,V(1.02f,.99f,-.09f),V(.08f,.18f,.08f),Metal);
            var ds=D78World.Spot(root,"ДВЕРЬ","DOOR",SpotKind.Door,V(7.25f,0,-10.0f),1);ds.door=door;spots.Add(ds);
            Part("Counter",shop,V(-.55f,.5f,.50f),V(1.65f,1,.65f),Wood,true);
            for(int i=0;i<3;i++){Part("Shelf frame",shop,V(-1.6f,.45f+i*.54f,.80f),V(.55f,.10f,.85f),Wood,true);for(int j=0;j<3;j++)Part("Product package",shop,V(-1.6f,.62f+i*.54f,.52f+j*.25f),V(.25f,.24f,.18f),j%2==0?Cream:Red);}
            // Multiple job destinations with physical visual targets.
            job.cleaning=new Transform[7];
            for(int i=0;i<job.cleaning.Length;i++){var item=Node("Litter "+i,root,V(-4.2f+(i%2)*8.5f,.07f,-15+i*4.3f)).transform;Part("Crumpled paper",item,Vector3.zero,V(.27f,.10f,.21f),Cream);Form("Discarded tin",item,V(.22f,.03f,.12f),V(.13f,.19f,.13f),Metal,"tube");job.cleaning[i]=item;}
            job.repair=new Transform[4];
            for(int i=0;i<4;i++){var item=Node("Loose equipment "+i,root,V(-15.4f+i*2.2f,.17f,8.0f)).transform;Part("Toolbox",item,Vector3.zero,V(.58f,.28f,.35f),Red);Part("Tool handle",item,V(0,.17f,0),V(.23f,.08f,.08f),Metal);job.repair[i]=item;}
            var parcel=Node("Delivery parcel",root,V(-6.7f,.22f,-6.2f)).transform;Part("Paper parcel",parcel,Vector3.zero,V(.44f,.38f,.36f),Frame);Part("Twine",parcel,V(0,.20f,0),V(.46f,.025f,.045f),Wood);
            job.parcel=new[]{parcel};job.parcelDestination=Node("Bus stop delivery",root,V(13,.12f,-26.4f)).transform;
            spots.Add(D78World.Spot(root,"ДОСКА ОБЪЯВЛЕНИЙ","NOTICE BOARD",SpotKind.Board,V(-3.8f,0,2.75f),1));
            spots.Add(D78World.Spot(root,"ЛАВОЧКА","BENCH",SpotKind.Bench,V(-4.1f,0,-5),0));
            spots.Add(D78World.Spot(root,"ГАЗЕТА","NEWSPAPER",SpotKind.Newspaper,V(15,0,-26.3f),1));
            var radio=Node("Club radio",gym,V(-3.5f,1.35f,3.6f));Part("Radio case",radio.transform,Vector3.zero,V(.65f,.34f,.23f),Wood);Part("Radio grille",radio.transform,V(0,0,-.12f),V(.42f,.22f,.03f),Metal);
            spots.Add(D78World.Spot(root,"РАДИО","RADIO",SpotKind.Radio,V(-15.5f,0,12.6f),1));
            var water=Node("Drinking fountain",gym,V(3.9f,0,-2.5f));Part("Fountain body",water.transform,V(0,.55f,0),V(.65f,1.1f,.56f),Blue,true);Form("Basin",water.transform,V(0,1.12f,0),V(.70f,.18f,.62f),Metal);
            spots.Add(D78World.Spot(root,"ВОДА","WATER",SpotKind.Water,V(-8.9f,0,7.3f),1));
            var ball=Form("Football",root,V(2,.27f,25.5f),V(.42f,.42f,.42f),Cream);
            var bc=ball.AddComponent<SphereCollider>();bc.radius=.5f;var rb=ball.AddComponent<Rigidbody>();rb.mass=.43f;rb.drag=.4f;rb.angularDrag=.25f;
            var football=D78World.Spot(root,"ФУТБОЛ","FOOTBALL",SpotKind.Football,V(2,0,25.5f),1);football.ball=rb;football.gameObject.AddComponent<DistrictBallSpot>().ball=rb;spots.Add(football);
            for(int i=-1;i<=1;i+=2){Rod("Goal post",root,V(i*2,0,30),V(i*2,2.2f,30),.11f,White);}
            Rod("Goal crossbar",root,V(-2,2.2f,30),V(2,2.2f,30),.11f,White);
        }
    }

    internal static class D78CartoonYard
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static GameObject Tree(Transform root,Vector3 position,float h,int seed)
        {
            var go=Node("Autumn tree "+seed,root,position);var t=go.transform;
            Rod("Tree trunk",t,V(0,0,0),V(.08f,h*.70f,0),h*.085f,Wood);
            var coll=go.AddComponent<CapsuleCollider>();coll.center=V(0,h*.22f,0);coll.height=h*.44f;coll.radius=h*.045f;
            var rng=new System.Random(seed+78);float Rand(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
            Material[] palette=seed%5==0?new[]{Olive,Green,Gold}:new[]{Gold,Ochre,Gold,Rust};
            for(int i=0;i<5;i++)
            {
                float angle=i*2.39996f+seed;Vector3 p=V(Mathf.Cos(angle)*h*.18f,h*(.58f+i*.057f),Mathf.Sin(angle)*h*.18f);
                Rod("Woody branch",t,V(0,h*.38f,0),p,h*.032f,Wood);
                for(int j=0;j<3;j++)
                {
                    Vector3 off=V(Rand(-.13f,.13f)*h,Rand(-.02f,.13f)*h,Rand(-.13f,.13f)*h);float radius=Rand(.23f,.32f)*h;
                    var crown=Form("Golden leaf cluster",t,p+off,V(radius,radius*.80f,radius),palette[(i+j)%palette.Length]);crown.transform.localRotation=Quaternion.Euler(Rand(-20,20),Rand(0,360),Rand(-15,15));
                }
            }
            Form("Crown top",t,V(0,h*.90f,0),V(h*.36f,h*.25f,h*.36f),Gold);return go;
        }
        internal static void Dress(Transform world)
        {
            var root=Node("Colorful courtyard landmarks",world,Vector3.zero).transform;
            for(int j=0;j<3;j++)
            {
                Vector3 center=V(6.7f+j*.88f,.01f,19.5f);Material paint=j==0?Red:j==1?Gold:Green;
                for(int i=0;i<12;i++)
                {
                    float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                    Rod("Painted playground tyre",root,center+V(Mathf.Cos(a)*.36f,Mathf.Sin(a)*.36f,0),center+V(Mathf.Cos(b)*.36f,Mathf.Sin(b)*.36f,0),.16f,paint);
                }
            }
            for(int i=0;i<6;i++)
            {
                float z=-9.2f+i*.58f;float x=-1.05f;
                Part("Chalk horizontal",root,V(x,.075f,z),V(.65f,.006f,.025f),White);
                Part("Chalk left",root,V(x-.325f,.075f,z+.27f),V(.025f,.006f,.56f),White);Part("Chalk right",root,V(x+.325f,.075f,z+.27f),V(.025f,.006f,.56f),White);
            }
            Part("Chalk end",root,V(-1.05f,.075f,-5.72f),V(.65f,.006f,.025f),White);
            var random=new System.Random(78);Material[] petal={White,Gold,Red,Teal};
            for(int b=0;b<6;b++)
            {
                if(b==1||b==2||b==3)continue;
                Vector3 p=V(-6.1f,0,-17+b*6.6f);
                Part("Low flower border",root,p+V(0,.08f,0),V(1.5f,.16f,.83f),Concrete);Part("Flower soil",root,p+V(0,.18f,0),V(1.38f,.06f,.71f),Wood);
                for(int j=0;j<6;j++)
                {
                    float x=(float)random.NextDouble()*1.08f-.54f,z=(float)random.NextDouble()*.48f-.24f;
                    Vector3 stem=p+V(x,.22f,z);float height=.16f+(float)random.NextDouble()*.18f;
                    Rod("Flower stem",root,stem,stem+V(0,height,0),.035f,Green);
                    for(int k=0;k<4;k++){float a=k*Mathf.PI*.5f;Form("Flower petal",root,stem+V(Mathf.Cos(a)*.055f,height,Mathf.Sin(a)*.055f),V(.12f,.08f,.12f),petal[(b+j)%4]);}
                    Form("Flower centre",root,stem+V(0,height+.035f,0),V(.09f,.065f,.09f),Gold);
                }
            }
            var shed=world.Find("Equipment storage");
            if(shed)
            {
                var sign=shed.Find("Storage sign");if(sign)sign.localScale=V(3.35f,.48f,.09f);
                var signText=shed.Find("Sign СКЛАД");if(signText){var tm=signText.GetComponent<TextMesh>();if(tm){tm.text="ПОДРАБОТКА";tm.color=C(0xb92f22);tm.characterSize=.023f;}}
            }
            for(int i=0;i<2;i++)
            {
                var milk=Node("Milk churn "+i,root,V(-4.75f+i*.42f,0,-7.2f)).transform;
                Form("Churn body",milk,V(0,.29f,0),V(.35f,.58f,.35f),Frame,"tube");Form("Churn neck",milk,V(0,.61f,0),V(.22f,.13f,.22f),Frame,"tube");Form("Churn lid",milk,V(0,.69f,0),V(.26f,.05f,.26f),Metal,"tube");
            }
        }
    }
}
