using System.Collections.Generic;
using UnityEngine;
using static District78.Editor.D78Art;
namespace District78.Editor
{
    internal static class D78FinalWorld
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static DistrictFinalFeatures Build(Transform world,ref DistrictSpot[] original)
        {
            var list=new List<DistrictSpot>(original);
            var root=Node("Final district features",world,Vector3.zero).transform;var data=root.gameObject.AddComponent<DistrictFinalFeatures>();
            DistrictSpot Add(string ru,string en,SpotKind kind,Vector3 pos){var s=D78World.Spot(root,ru,en,kind,pos,0);list.Add(s);return s;}
            data.bicycle=Add("ВЕЛОСИПЕД","BICYCLE",SpotKind.Bicycle,V(3.4f,0,-13.6f));
            var bike=Node("Arcade bicycle",data.bicycle.transform,Vector3.zero).transform;data.bikeModel=bike;
            Transform Wheel(string name,float z)
            {
                var w=Node(name,bike,V(0,.37f,z)).transform;
                for(int i=0;i<16;i++){float a=i*Mathf.PI/8,b=(i+1)*Mathf.PI/8;Rod("Tyre",w,V(0,Mathf.Cos(a)*.35f,Mathf.Sin(a)*.35f),V(0,Mathf.Cos(b)*.35f,Mathf.Sin(b)*.35f),.075f,Roof);if(i%2==0)Rod("Spoke",w,Vector3.zero,V(0,Mathf.Cos(a)*.32f,Mathf.Sin(a)*.32f),.018f,Metal);}
                Rod("Axle",w,V(-.12f,0,0),V(.12f,0,0),.08f,Metal);return w;
            }
            data.frontWheel=Wheel("Front wheel",.73f);data.backWheel=Wheel("Rear wheel",-.73f);
            Vector3 seat=V(0,.88f,-.28f),crank=V(0,.39f,.10f),front=V(0,.84f,.53f);
            Rod("Frame top",bike,seat,front,.09f,Red);Rod("Frame down",bike,front,crank,.10f,Red);Rod("Seat tube",bike,crank,seat,.09f,Red);
            Rod("Rear stay",bike,V(0,.37f,-.73f),seat,.07f,Red);Rod("Chain stay",bike,V(0,.37f,-.73f),crank,.07f,Red);Rod("Fork",bike,V(0,.37f,.73f),front,.09f,Metal);
            Rod("Steering",bike,front,V(0,1.10f,.58f),.085f,Metal);Rod("Handlebar",bike,V(-.32f,1.10f,.58f),V(.32f,1.10f,.58f),.07f,Metal);
            Part("Saddle",bike,seat+V(0,.03f,0),V(.25f,.10f,.37f),Roof);
            data.crank=Node("Pedal crank",bike,crank).transform;Rod("Crank left",data.crank,V(-.15f,0,0),V(-.15f,.16f,0),.05f,Metal);Rod("Crank right",data.crank,V(.15f,0,0),V(.15f,-.16f,0),.05f,Metal);
            Part("Pedal",data.crank,V(-.15f,.16f,0),V(.17f,.055f,.13f),Roof);Part("Pedal",data.crank,V(.15f,-.16f,0),V(.17f,.055f,.13f),Roof);
            var door=Node("Accessible entrance door",root,V(-16.42f,0,-13)).transform;door.localRotation=Quaternion.Euler(0,90,0);
            Part("Entrance frame",door,V(0,1.18f,0),V(1.95f,2.36f,.15f),Cream);
            Part("Entrance door",door,V(0,1.10f,.11f),V(1.60f,2.19f,.14f),Blue);
            Part("Door handle",door,V(.53f,1.1f,.21f),V(.16f,.07f,.06f),Gold);
            Part("Entrance canopy",door,V(0,2.46f,.40f),V(2.4f,.16f,1.1f),Metal);
            D78World.Sign(door,"ПОДЪЕЗД 1",V(0,2.75f,.19f),Cream,.025f,180);
            data.entranceOutside=Node("Entrance outside",root,V(-14.8f,.12f,-13)).transform;
            Add("ПОДЪЕЗД 1","ENTRANCE 1",SpotKind.Entrance,data.entranceOutside.position);
            // Separate enclosed interior avoids cutting the existing solid building geometry.
            var inside=Node("Entrance interior",root,V(-31,16,-13)).transform;
            Part("Entrance floor",inside,V(0,0,0),V(7,.20f,6),Concrete,true);
            Part("Entrance back wall",inside,V(0,1.55f,3),V(7,3.1f,.20f),Wall,true);
            foreach(float x in new[]{-3.5f,3.5f})Part("Entrance side wall",inside,V(x,1.55f,0),V(.2f,3.1f,6),Wall,true);
            Part("Entrance front wall",inside,V(0,1.55f,-3),V(7,3.1f,.2f),Wall,true);
            Part("Exit door",inside,V(0,1.10f,-2.87f),V(1.50f,2.20f,.1f),Blue);
            for(int i=0;i<6;i++){float x=-2.4f+(i%3)*.65f,y=1.05f+(i/3)*.42f;Part("Mailbox",inside,V(x,y,2.80f),V(.59f,.38f,.25f),Teal);Part("Slot",inside,V(x,y+.06f,2.65f),V(.38f,.055f,.03f),Roof);}
            Part("Notice board",inside,V(1.8f,1.65f,2.83f),V(1.8f,1.1f,.14f),Wood);for(int i=0;i<3;i++)Part("Notice",inside,V(1.25f+i*.55f,1.65f,2.73f),V(.42f,.66f,.02f),Cream);
            for(int i=0;i<5;i++)Part("Stair step",inside,V(2.4f,.10f+i*.17f,.5f+i*.32f),V(1.35f,.2f+i*.34f,.33f),Concrete,true);
            D78World.Sign(inside,"ПОЧТА",V(-1.75f,2.05f,2.62f),Blue,.023f);
            data.entranceInside=Node("Entry landing",inside,V(0,.13f,-1.7f)).transform;
            Add("ВЫХОД","EXIT",SpotKind.EntranceExit,inside.position+V(0,.12f,-2.15f));
            Add("ПОЧТОВЫЕ ЯЩИКИ","MAILBOXES",SpotKind.Mailboxes,inside.position+V(-1.75f,.12f,1.55f));
            var caches=new List<DistrictSpot>();
            foreach(var s in original)
            {
                if(!s||s.kind!=SpotKind.AlbumItem||s.contentId%5!=0)continue;
                var c=Add("ТАЙНИК ДНЯ","DAILY CACHE",SpotKind.DailyCache,s.transform.position+V(.65f,0,0));
                var g=Node("Cache box",c.transform,V(0,.25f,0)).transform;
                Part("Cache",g,V(0,0,0),V(.62f,.42f,.43f),Wood);Part("Cache lid",g,V(0,.24f,0),V(.66f,.10f,.46f),Gold);Part("Cache clasp",g,V(0,.08f,-.23f),V(.13f,.18f,.04f),Metal);
                caches.Add(c);c.gameObject.SetActive(false);
            }
            data.caches=caches.ToArray();original=list.ToArray();return data;
        }
    }
}
