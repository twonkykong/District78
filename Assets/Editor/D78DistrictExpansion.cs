using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78DistrictExpansion
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        public static void Build(Transform root)
        {
            var stop=Node("Bus stop",root,V(15,0,-27.5f)).transform;
            Part("Pavement",stop,V(0,.08f,0),V(7,.16f,2.5f),Path,true);
            for(int i=-1;i<=1;i++)Rod("Shelter column",stop,V(i*2.4f,.12f,.8f),V(i*2.4f,2.7f,.8f),.12f,Metal);
            Part("Shelter back",stop,V(0,1.5f,.88f),V(5.1f,2.3f,.09f),Blue,true);
            Part("Shelter roof",stop,V(0,2.75f,0),V(5.5f,.17f,2.4f),Roof);
            D78World.Bench(stop,V(0,.12f,.15f));
            Part("Stop board",stop,V(0,2.38f,.76f),V(3.5f,.5f,.07f),Cream);
            D78World.Sign(stop,"АВТОБУСНАЯ ОСТАНОВКА",V(0,2.38f,.71f),Blue,.018f);
            var playground=Node("Playground",root,V(0,0,20)).transform;
            Part("Sand",playground,V(0,.015f,0),V(10,.08f,7),Wall,true);
            for(int i=-1;i<=1;i+=2){Rod("Swing frame",playground,V(i*2.4f,0,-1.6f),V(i*2.4f,2.7f,0),.13f,Blue);Rod("Swing frame",playground,V(i*2.4f,0,1.6f),V(i*2.4f,2.7f,0),.13f,Blue);}
            Rod("Swing beam",playground,V(-2.5f,2.7f,0),V(2.5f,2.7f,0),.12f,Red);
            for(int j=-1;j<=1;j+=2){foreach(float k in new[]{-.3f,.3f})Rod("Swing chain",playground,V(j*1.1f+k,2.7f,0),V(j*1.1f+k,.63f,0),.026f,Metal);Part("Swing seat",playground,V(j*1.1f,.61f,0),V(.68f,.09f,.35f),Wood);}
            for(int i=0;i<6;i++){D78World.Tree(root,V(7+i*7,0,-34),4.4f+i%2,i+30);D78World.Lamp(root,V(7+i*7,0,-29));D78World.Bench(root,V(8+i*7,0,-31));}
            // NPC paths use short, unobstructed segments, not arbitrary destinations through buildings.
            for(int i=0;i<12;i++)
            {
                float x=i%2==0?1.5f:-3.8f,z=-17+(i/2)*6f;
                var actor=Person("Resident "+(i+1),i%3==0?Green:i%3==1?Blue:Red,i%4==1,i%6);
                actor.transform.SetParent(root,false);actor.transform.position=V(x,.12f,z);
                var npc=actor.gameObject.AddComponent<DistrictResident>();npc.actor=actor;npc.route=new[]{V(x,.12f,z),V(1.5f,.12f,1),V(3.2f,.12f,5),V(3.2f,.12f,-18),V(-3.8f,.12f,-18),V(-3.8f,.12f,13)};npc.role=i%4;npc.delay=i*.7f;npc.speed=1.20f+i%3*.19f;
            }
        }
        public static void SetupJob(Transform root,DistrictSpot spot)
        {
            var shed=Node("Equipment storage",root,V(-7,0,-8)).transform;
            Part("Storage floor",shed,V(0,.03f,0),V(4,.07f,3),Path,true);
            Part("Storage back",shed,V(0,1.25f,-1.5f),V(4,2.5f,.15f),Brick,true);
            for(int i=-1;i<=1;i+=2)Part("Storage side",shed,V(i*2,1.25f,0),V(.15f,2.5f,3),Metal,true);
            Part("Storage roof",shed,V(0,2.55f,0),V(4.2f,.15f,3.2f),Roof);
            Part("Storage sign",shed,V(0,2.35f,1.58f),V(2.8f,.40f,.08f),Cream);
            D78World.Sign(shed,"СКЛАД",V(0,2.35f,1.65f),Red,.024f,180);
            spot.cargo=new Transform[4];
            for(int i=0;i<4;i++){var crate=Node("Sports crate "+i,root,V(-8.1f+(i%2)*1.3f,.31f,-6.8f+(i/2)*1.1f)).transform;Part("Wood sides",crate,Vector3.zero,V(.63f,.58f,.52f),Wood);for(int j=-1;j<=1;j+=2){Part("Reinforcement",crate,V(j*.21f,0,-.27f),V(.09f,.59f,.04f),Frame);Part("Reinforcement",crate,V(j*.21f,0,.27f),V(.09f,.59f,.04f),Frame);}spot.cargo[i]=crate;}
            spot.delivery=Node("Delivery point",root,V(-11.5f,.15f,3.8f)).transform;
            Part("Delivery pallet",spot.delivery,V(0,-.07f,0),V(2.1f,.15f,1.4f),Wood);
        }
    }
}
