using System.Collections.Generic;
using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78LivingBlocks
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static void Build(Transform world,ref DistrictSpot[] original)
        {
            var spots=new List<DistrictSpot>(original);
            var root=Node("Living outer districts",world,Vector3.zero).transform;
            // Small neighborhood loops: no shared center destination.
            Vector3[][] loops={
                new[]{V(-74,0,22),V(-68,0,19),V(-60,0,19),V(-60,0,32),V(-73,0,31)},
                new[]{V(53,0,17),V(59,0,19),V(64,0,23),V(73,0,22),V(76,0,15)},
                new[]{V(-19,0,67),V(-9,0,69),V(3,0,71),V(14,0,68),V(24,0,65)},
                new[]{V(-16,0,-57),V(-6,0,-57),V(5,0,-57),V(18,0,-57),V(21,0,-66),V(-9,0,-66)},
                new[]{V(-61,0,-43),V(-55,0,-35),V(-46,0,-34),V(-46,0,-25),V(-58,0,-25)},
                new[]{V(58,0,-38),V(63,0,-30),V(70,0,-21),V(70,0,-34),V(63,0,-44)}
            };
            // Clone existing resident geometry, skeletons and shared animation controllers.
            var templates=world.GetComponentsInChildren<DistrictResident>(true);
            for(int zone=0;zone<loops.Length;zone++)
            {
                var group=Node("Residents district "+zone,root,Vector3.zero).transform;
                for(int i=0;i<4;i++)
                {
                    if(templates.Length==0)break;
                    var source=templates[(zone*3+i)%templates.Length];
                    var npc=UnityEngine.Object.Instantiate(source.gameObject,group).GetComponent<DistrictResident>();
                    npc.name="Local resident "+zone+"-"+i;npc.route=loops[zone];
                    npc.transform.position=loops[zone][(i+zone)%loops[zone].Length]+V(i*.38f,.12f,0);
                    npc.transform.rotation=Quaternion.Euler(0,zone*45+i*72,0);
                    npc.delay=.2f+i*1.3f;npc.speed=1.35f+(i%3)*.18f;npc.role=(zone+i)%4;
                }
            }
            // Two smaller residents on pedestrian loops; no new model or animation assets.
            if(templates.Length>0)for(int i=0;i<2;i++)
            {
                int zone=i==0?0:2;
                var kid=UnityEngine.Object.Instantiate(templates[(i+2)%templates.Length].gameObject,root).GetComponent<DistrictResident>();
                kid.name="Young resident "+i;kid.transform.localScale=Vector3.one*.73f;
                kid.route=loops[zone];kid.transform.position=loops[zone][1]+V(.5f,.12f,.4f);
                kid.delay=1.5f+i;kid.speed=1.65f;kid.role=0;
            }
            // Small recognizable service/meeting points rather than more empty blocks.
            var garage=Node("Southwest garage yard",root,V(-48,0,-39)).transform;
            for(int i=0;i<3;i++)
            {
                float x=(i-1)*3.2f;
                Part("Garage back",garage,V(x,1.25f,-2),V(3,2.5f,.2f),Brick,true);
                Part("Garage door",garage,V(x,1.15f,-1.85f),V(2.65f,2.2f,.15f),i==1?Blue:Teal,true);
                Part("Garage roof",garage,V(x,2.55f,-2.25f),V(3.2f,.15f,1.2f),Roof);
            }
            D78World.Sign(garage,"ГАРАЖИ",V(0,2.83f,-1.7f),Cream,.032f,180);
            var post=Node("South meeting point",root,V(0,0,-55)).transform;
            Part("Shelter roof",post,V(0,2.4f,0),V(5,.18f,2.2f),Blue);
            foreach(float x in new[]{-2.2f,2.2f})Rod("Shelter column",post,V(x,0,.7f),V(x,2.4f,.7f),.12f,Metal);
            D78World.Bench(post,V(0,0,.4f));D78World.Sign(post,"ОСТАНОВКА",V(0,2.65f,-.5f),Cream,.026f,180);
            for(int i=0;i<6;i++)
            {
                var p=loops[i][0]+V(2,0,3);
                D78World.Lamp(root,p);
                D78World.Bench(root,p+V(2,0,0));
                var bin=Node("Neighborhood bin "+i,root,p+V(-1,0,0)).transform;
                Form("Bin body",bin,V(0,.42f,0),V(.44f,.84f,.44f),Teal,"tube");
                Form("Bin rim",bin,V(0,.85f,0),V(.49f,.07f,.49f),Metal,"tube");
            }
            // Bright ground signs and dedicated old-style mechanical running trainers.
            SpeedStation(root,spots,V(23,0,70),"БЕГОВАЯ ДОРОЖКА","RUNNING MACHINE");
            SpeedStation(root,spots,V(52,0,42),"ТРЕНИРОВКА СКОРОСТИ","SPEED TRAINING");
            SpeedStation(root,spots,V(-58,0,-48),"БЕГОВАЯ ДОРОЖКА","RUNNING MACHINE");
            original=spots.ToArray();
        }
        static void SpeedStation(Transform root,List<DistrictSpot> all,Vector3 position,string ru,string en)
        {
            var t=Node("Mechanical running trainer",root,position).transform;
            Part("Running platform",t,V(0,.10f,0),V(1.65f,.2f,2.65f),Metal,true);
            Part("Running belt",t,V(0,.215f,0),V(1.28f,.055f,2.35f),Roof);
            for(int i=0;i<10;i++)Part("Belt tread",t,V(0,.248f,-1.02f+i*.22f),V(1.25f,.014f,.045f),Blue);
            foreach(float x in new[]{-.82f,.82f})
            {
                Rod("Upright",t,V(x,.2f,.98f),V(x,1.24f,.98f),.12f,Metal);
                Rod("Hand rail",t,V(x,1.24f,.98f),V(x,1.24f,.1f),.09f,Blue);
            }
            Part("Speed board",t,V(0,1.42f,1.02f),V(1.65f,.50f,.12f),Red);
            D78World.Sign(t,"СКОРОСТЬ",V(0,1.42f,.94f),Cream,.020f,180);
            var s=D78World.Spot(t,ru,en,SpotKind.Speed,V(0,0,-1.95f),0);
            s.standPoint.position=t.TransformPoint(V(0,.27f,-.15f));
            s.standPoint.rotation=t.rotation;
            var label=s.transform.Find("World marker");if(label){var b=label.GetComponent<DistrictBillboard>();if(b)b.showWhenDistant=true;}
            all.Add(s);
        }
    }
}
