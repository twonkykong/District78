using System.Collections.Generic;
using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78EntranceInterior
    {
        const float Height=3.4f,HalfRun=3.4f;
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static void Build(Transform root,DistrictFinalFeatures data,List<DistrictSpot> list)
        {
            // Completely beyond the yard camera's 180 m far plane; inactive until entering.
            var hall=Node("Entrance 1 - four storeys",root,V(420,0,0)).transform;
            data.entranceInterior=hall.gameObject;
            DistrictSpot Add(string ru,string en,SpotKind kind,Vector3 local)
            {
                var s=D78World.Spot(hall,ru,en,kind,local,0);list.Add(s);return s;
            }
            void Slab(string name,float x,float y,float z,float w,float d)
            {Part(name,hall,V(x,y-.10f,z),V(w,.20f,d),Concrete,true);}
            void Rail(string name,float x,float y,float z,float width,float depth)
            {
                Part(name,hall,V(x,y+.51f,z),V(width,1.02f,depth),Metal,true).GetComponent<MeshRenderer>().enabled=false;
                Part("Handrail",hall,V(x,y+1.02f,z),V(width,.075f,depth),Wood);
                Part("Lower rail",hall,V(x,y+.22f,z),V(width,.065f,depth),Metal);
                int count=Mathf.Max(2,Mathf.CeilToInt(Mathf.Max(width,depth)/.55f));
                for(int i=0;i<=count;i++){float t=i/(float)count-.5f;Part("Railing spindle",hall,V(x+t*(width>depth?width:0),y+.59f,z+t*(depth>width?depth:0)),V(.065f,.86f,.065f),Metal);}
            }
            // Continuous enclosed shell, plaster upper walls and painted lower dado per floor.
            foreach(float x in new[]{-6f,6f})Part("Exterior side wall",hall,V(x,Height*2,0),V(.23f,Height*4,12),Wall,true);
            foreach(float z in new[]{-6f,6f})Part("Exterior end wall",hall,V(0,Height*2,z),V(12,Height*4,.23f),Wall,true);
            Slab("Ground slab",0,0,0,12,12);
            Slab("Closed roof",0,Height*4,0,12,12);
            for(int floor=0;floor<4;floor++)
            {
                float y=floor*Height;
                if(floor>0)
                {
                    Slab("Apartment corridor floor",-3,y,0,6,12);
                    foreach(float z in new[]{-4.7f,4.7f})Slab("Stair landing",3,y,z,6,2.6f);
                    Rail("Stairwell safety barrier",0,y,0,.13f,6.8f);
                    float closedEnd=floor%2==1?-HalfRun:HalfRun;
                    Rail("Landing edge barrier",3,y,closedEnd,5.8f,.14f);
                    if(floor==3)Rail("Unused upper stair opening",4.35f,y,HalfRun,2.75f,.14f);
                }
                foreach(float x in new[]{-5.86f,5.86f})
                {
                    Part("Painted wall dado",hall,V(x,y+.62f,0),V(.045f,1.24f,11.75f),Teal);
                    Part("Dado trim",hall,V(x,y+1.27f,0),V(.07f,.07f,11.75f),Cream);
                }
                foreach(float z in new[]{-5.86f,5.86f})Part("Painted end dado",hall,V(0,y+.62f,z),V(11.75f,1.24f,.045f),Teal);
                for(int room=0;room<3;room++)
                {
                    int number=floor*3+room+1;
                    float z=-2.9f+room*2.9f;
                    Part("Apartment door frame",hall,V(-5.78f,y+1.13f,z),V(.16f,2.26f,1.52f),Wood);
                    Part("Apartment door",hall,V(-5.66f,y+1.08f,z),V(.12f,2.10f,1.30f),number==7?Blue:Wood);
                    Part("Door inset panel",hall,V(-5.58f,y+1.24f,z),V(.045f,1.28f,1.02f),number==7?Metal:Ochre);
                    Part("Door handle",hall,V(-5.49f,y+1.02f,z+.46f),V(.13f,.065f,.16f),Gold);
                    Part("Apartment number plate",hall,V(-5.49f,y+1.84f,z),V(.065f,.28f,.42f),Roof);
                    D78World.Sign(hall,number.ToString(),V(-5.44f,y+1.84f,z),Cream,.020f,90);
                    Part("Door mat",hall,V(-4.92f,y+.018f,z),V(.85f,.035f,1.12f),Roof);
                }
                // Visible ceiling fixtures, stairwell window recess and radiator on each level.
                foreach(float z in new[]{-3.6f,2.9f})
                {
                    Part("Ceiling lamp base",hall,V(-3,y+3.16f,z),V(.72f,.14f,.38f),Metal);
                    Part("Ceiling lamp diffuser",hall,V(-3,y+3.05f,z),V(.58f,.13f,.27f),White);
                }
                Part("Window frame",hall,V(-2.6f,y+1.91f,5.74f),V(1.9f,1.55f,.15f),Cream);
                Part("Blue frosted window",hall,V(-2.6f,y+1.91f,5.63f),V(1.68f,1.32f,.06f),Glass);
                Part("Window mullion",hall,V(-2.6f,y+1.91f,5.57f),V(.08f,1.38f,.06f),White);
                Part("Window sill",hall,V(-2.6f,y+1.13f,5.55f),V(2.03f,.12f,.42f),Cream);
                for(int j=0;j<7;j++)Part("Radiator rib",hall,V(-3.2f+j*.20f,y+.48f,5.55f),V(.13f,.65f,.25f),White);
                D78World.Sign(hall,"ЭТАЖ / FLOOR "+(floor+1),V(2.9f,y+2.55f,floor%2==0?-5.7f:5.7f),Gold,.033f,floor%2==0?0:180);
                Part("Landing bench seat",hall,V(-1.3f,y+.47f,5.15f),V(1.25f,.13f,.46f),Wood,true);
                foreach(float x in new[]{-1.8f,-.8f})Part("Bench leg",hall,V(x,y+.23f,5.15f),V(.10f,.46f,.36f),Metal);
            }
            data.entranceStairs=new DistrictSpot[6];
            for(int flight=0;flight<3;flight++)
            {
                float y=flight*Height,sign=flight%2==0?1:-1,x=flight%2==0?1.5f:4.35f;
                float z0=-HalfRun*sign,z1=HalfRun*sign;
                // Solid sloped collision under 20 visual steps; smooth on a CharacterController.
                float length=2*HalfRun;float angle=Mathf.Atan2(Height,length)*Mathf.Rad2Deg;
                var ramp=Part("Stair flight collision",hall,V(x,y+Height*.5f,0),V(2.38f,.18f,Mathf.Sqrt(length*length+Height*Height)),Concrete,true);
                ramp.transform.localRotation=Quaternion.Euler(-sign*angle,0,0);
                ramp.transform.localPosition-=ramp.transform.up*.09f;
                ramp.GetComponent<MeshRenderer>().enabled=false;
                for(int j=0;j<20;j++)
                {
                    float t=(j+.5f)/20f,top=(j+1)*Height/20f;
                    Part("Concrete stair tread",hall,V(x,y+top-.10f,Mathf.Lerp(z0,z1,t)),V(2.38f,.20f,length/20f+.013f),Concrete);
                    Part("Stair nosing",hall,V(x,y+top-.025f,Mathf.Lerp(z0,z1,t)-sign*length/40f),V(2.38f,.05f,.06f),Cream);
                }
                foreach(float side in new[]{-1f,1f})
                {
                    float rx=x+side*1.20f;
                    Rod("Sloped wooden handrail",hall,V(rx,y+1.02f,z0),V(rx,y+Height+1.02f,z1),.10f,Wood);
                    var guard=Part("Sloped stair guard collision",hall,V(rx,y+Height*.5f+.51f,0),V(.12f,.97f,Mathf.Sqrt(length*length+Height*Height)),Metal,true);
                    guard.transform.localRotation=Quaternion.Euler(-sign*angle,0,0);guard.GetComponent<MeshRenderer>().enabled=false;
                    for(int j=0;j<=10;j++){float t=j/10f;Rod("Stair baluster",hall,V(rx,y+t*Height,Mathf.Lerp(z0,z1,t)),V(rx,y+t*Height+1.02f,Mathf.Lerp(z0,z1,t)),.055f,Metal);}
                }
                data.entranceStairs[flight*2]=Add("ЛЕСТНИЦА ВВЕРХ","STAIRS UP",SpotKind.EntranceStair,V(x,y+.06f,z0-sign*.8f));
                data.entranceStairs[flight*2+1]=Add("ЛЕСТНИЦА ВНИЗ","STAIRS DOWN",SpotKind.EntranceStair,V(x,y+Height+.06f,z1+sign*.8f));
            }
            Part("Entry door frame",hall,V(-3,1.19f,-5.78f),V(1.95f,2.38f,.18f),Wood);
            Part("Entry door",hall,V(-3,1.10f,-5.64f),V(1.67f,2.18f,.12f),Blue);
            Part("Entry handle",hall,V(-2.42f,1.02f,-5.55f),V(.15f,.08f,.10f),Gold);
            data.entranceInside=Node("Entry landing",hall,V(-3,.045f,-4.40f)).transform;
            data.entranceExit=Add("ВЫХОД ВО ДВОР","EXIT TO YARD",SpotKind.EntranceExit,V(-3,.045f,-4.85f));
            for(int i=0;i<12;i++)
            {
                float x=-4.85f+(i%4)*.68f,y=1.05f+(i/4)*.40f;
                Part("Mailbox",hall,V(x,y,5.65f),V(.62f,.35f,.29f),Teal);
                Part("Mailbox slot",hall,V(x,y+.06f,5.48f),V(.41f,.045f,.035f),Roof);
                Part("Mailbox number",hall,V(x+.20f,y-.07f,5.47f),V(.12f,.12f,.025f),Cream);
            }
            Part("Notice board frame",hall,V(-.95f,1.83f,-5.70f),V(1.62f,1.24f,.12f),Wood);
            Part("Notice cork",hall,V(-.95f,1.83f,-5.62f),V(1.47f,1.08f,.04f),Cream);
            for(int i=0;i<4;i++)Part("Paper notice",hall,V(-1.49f+(i%2)*.61f,1.56f+(i/2)*.51f,-5.58f),V(.43f,.42f,.02f),i==0?White:Gold);
            data.entranceMail=Add("ПОЧТОВЫЕ ЯЩИКИ","MAILBOXES",SpotKind.Mailboxes,V(-4.3f,.045f,4.15f));
            data.entranceNeighbor=Add("КВАРТИРА 7","APARTMENT 7",SpotKind.EntranceNeighbor,V(-4.65f,Height*2+.045f,-2.9f));
            data.entranceAttic=Add("ТАЙНИК СОСЕДЕЙ","NEIGHBORS' CACHE",SpotKind.EntranceAttic,V(-3.6f,Height*3+.045f,3.8f));
            Part("Small wooden box",data.entranceAttic.transform,V(0,.23f,.65f),V(.62f,.46f,.48f),Wood);
            Part("Box lid",data.entranceAttic.transform,V(0,.48f,.65f),V(.65f,.09f,.51f),Gold);
            hall.gameObject.SetActive(false);
        }
    }
}
