using System;
using System.Collections.Generic;
using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    // All placement is editor-only. No runtime search, additional textures or external assets.
    internal static class D78DistrictFiller
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static bool IsTree(Transform t)
        {
            for(;t;t=t.parent)if(t.name.StartsWith("Autumn tree ",StringComparison.Ordinal)||t.name.StartsWith("Street tree ",StringComparison.Ordinal))return true;
            return false;
        }
        static bool TreeRoot(Transform t)=>t.name.StartsWith("Autumn tree ",StringComparison.Ordinal)||t.name.StartsWith("Street tree ",StringComparison.Ordinal);
        static Bounds Flat(Vector3 p,float x,float z)=>new Bounds(new Vector3(p.x,0,p.z),new Vector3(x,1,z));
        static Bounds Flatten(Bounds b)=>Flat(b.center,b.size.x,b.size.z);
        static Bounds Expand(Bounds b,float margin){b.Expand(new Vector3(margin*2,0,margin*2));return b;}
        static bool Overlap(Bounds a,Bounds b)=>a.min.x<b.max.x&&a.max.x>b.min.x&&a.min.z<b.max.z&&a.max.z>b.min.z;
        static Bounds VisualBounds(Transform t)
        {
            var rr=t.GetComponentsInChildren<Renderer>(true);
            if(rr.Length==0)return Flat(t.position,1,1);
            Bounds b=rr[0].bounds;foreach(var renderer in rr)b.Encapsulate(renderer.bounds);
            return Flatten(b);
        }
        static bool Fits(Bounds b,List<Bounds> blocked)
        {
            if(b.min.x< -96||b.max.x>96||b.min.z< -96||b.max.z>96)return false;
            foreach(var o in blocked)if(Overlap(b,o))return false;
            return true;
        }
        static bool Find(Bounds footprint,Vector3 original,List<Bounds> blocked,float radius,out Vector3 position)
        {
            position=original;if(Fits(footprint,blocked))return true;
            for(float distance=1;distance<=radius;distance+=1)
            for(int i=0;i<16;i++)
            {
                float angle=i*Mathf.PI/8;Vector3 offset=V(Mathf.Cos(angle)*distance,0,Mathf.Sin(angle)*distance);
                Bounds next=footprint;next.center+=offset;
                if(Fits(next,blocked)){position=original+offset;return true;}
            }
            return false;
        }
        internal static void Build(Transform world,ref DistrictSpot[] original)
        {
            var spots=new List<DistrictSpot>(original);
            var blocked=new List<Bounds>();
            var trees=new List<Transform>();
            // Bounds are projected onto XZ, so crowns cannot clip a wall or overhang a road.
            foreach(var t in world.GetComponentsInChildren<Transform>(true))
            {
                if(TreeRoot(t)){trees.Add(t);continue;}
                if(IsTree(t)||t.GetComponentInParent<DistrictActor>())continue;
                if(t.name=="Panel apartment block"||t.name=="Apartment interior"||t.name=="Tycoon club"||t.name=="District sports club"||t.name=="Sports club annex")
                    blocked.Add(Expand(VisualBounds(t),.45f));
            }
            foreach(var c in world.GetComponentsInChildren<Collider>(true))
            {
                if(!c||!c.enabled||c.isTrigger||c.name=="Ground"||IsTree(c.transform)||c.GetComponentInParent<DistrictActor>()||c.GetComponentInParent<DistrictSpot>()?.kind==SpotKind.Checkpoint)continue;
                var b=c.bounds;
                if(b.size.x>.01f&&b.size.z>.01f)blocked.Add(Expand(Flatten(b),.35f));
            }
            // Some cosmetic paving and street markings have no collider.
            foreach(var mr in world.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n=mr.name.ToLowerInvariant();
                if(IsTree(mr.transform)||mr.GetComponentInParent<DistrictActor>())continue;
                if(n.Contains("road")||n.Contains("asphalt")||n.Contains("walkway")||n.Contains("pavement")||n.Contains("avenue")||n.Contains("crossing")||n.Contains(" lane")||n.Contains("court")||n.Contains("north walk"))
                {
                    Bounds b=mr.bounds;
                    if(b.size.x>.8f&&b.size.z>.8f&&b.size.y<.55f)blocked.Add(Expand(Flatten(b),.45f));
                }
            }
            foreach(var s in spots)if(s)
            {
                blocked.Add(Flat(s.transform.position,4.2f,4.2f));
                if(s.standPoint)blocked.Add(Flat(s.standPoint.position,2.4f,2.4f));
            }
            foreach(var actor in world.GetComponentsInChildren<DistrictActor>(true))
            {
                blocked.Add(Flat(actor.transform.position,2.8f,2.8f));
                var resident=actor.GetComponent<DistrictResident>();if(!resident||resident.route==null)continue;
                foreach(var p in resident.route)blocked.Add(Flat(p,2.8f,2.8f));
            }
            int moved=0,removed=0;
            foreach(var t in trees)
            {
                if(!t)continue;Bounds b=Expand(VisualBounds(t),.35f);
                if(!Find(b,t.position,blocked,9,out Vector3 next))
                {UnityEngine.Object.DestroyImmediate(t.gameObject);removed++;continue;}
                if((next-t.position).sqrMagnitude>.001f){t.position=next;moved++;}
                blocked.Add(Expand(VisualBounds(t),.35f));
            }
            var root=Node("Outer district landscaping",world,Vector3.zero).transform;
            // Deliberately distribute landmarks in the empty west/east/south/north pockets.
            Vector3[] centers={V(-80,0,-66),V(-79,0,-9),V(-76,0,57),V(-45,0,72),V(43,0,70),V(79,0,58),
                V(80,0,-8),V(79,0,-55),V(27,0,-74),V(-27,0,-74),V(-16,0,85),V(15,0,-86)};
            int pockets=0;
            for(int i=0;i<centers.Length;i++)
            {
                // A 7×7 m reserved pocket includes the approach and avoids all interaction points.
                if(!Find(Flat(centers[i],7,7),centers[i],blocked,8,out Vector3 p))continue;
                var g=Node("Neighborhood pocket "+i,root,p).transform;
                Part("Local square paving",g,V(0,.01f,0),V(5.4f,.08f,5.4f),Path,true);
                D78World.Bench(g,V(0,0,1.9f));D78World.Lamp(g,V(-2.2f,0,2.1f));
                var bin=Node("Litter bin",g,V(2.1f,0,1.9f)).transform;
                Form("Bin body",bin,V(0,.4f,0),V(.42f,.8f,.42f),Teal,"tube");
                Form("Bin rim",bin,V(0,.82f,0),V(.47f,.06f,.47f),Metal,"tube");
                if(i%3==0)
                {
                    // A small fountain landmark, no expensive water simulation.
                    Form("Fountain basin",g,V(0,.19f,-.7f),V(1.7f,.38f,1.7f),Concrete,"tube").AddComponent<BoxCollider>();
                    Form("Fountain blue water",g,V(0,.40f,-.7f),V(1.48f,.05f,1.48f),Teal,"tube");
                    Rod("Fountain center",g,V(0,.38f,-.7f),V(0,.91f,-.7f),.15f,Metal);
                    Form("Fountain cap",g,V(0,.91f,-.7f),V(.42f,.12f,.42f),Blue);
                }
                else if(i%3==1)
                {
                    foreach(float x in new[]{-1.6f,1.6f})
                    {
                        Part("Planter base",g,V(x,.18f,-1.15f),V(1.25f,.36f,1.25f),Brick,true);
                        for(int j=0;j<3;j++)Form("Planter flowers",g,V(x+(j-1)*.31f,.43f,-1.15f),V(.37f,.42f,.37f),j==1?Gold:Green);
                    }
                }
                else
                {
                    foreach(float x in new[]{-1.55f,1.55f})Rod("Drying pole",g,V(x,0,-1.4f),V(x,2.05f,-1.4f),.11f,Metal);
                    Rod("Laundry line",g,V(-1.55f,2.02f,-1.4f),V(1.55f,2.02f,-1.4f),.025f,Wood);
                    for(int j=0;j<3;j++)Part("Laundry",g,V(-.88f+j*.88f,1.65f,-1.4f),V(.64f,.7f,.045f),j==0?Cream:j==1?Blue:Red);
                }
                // Rest is an actual existing activity, not just a label.
                var spot=D78World.Spot(root,"ЛАВОЧКА","BENCH",SpotKind.Bench,p+V(0,0,.7f),0);
                spots.Add(spot);blocked.Add(Flat(p,7,7));pockets++;
            }
            // Compact street-tree meshes: a trunk, three crowns, one capsule. Shared resources.
            Vector3[] candidates={V(-79,0,-78),V(-75,0,-48),V(-80,0,-28),V(-79,0,8),V(-77,0,47),V(-75,0,75),
                V(-53,0,72),V(-30,0,82),V(-6,0,87),V(9,0,88),V(29,0,77),V(52,0,70),
                V(79,0,78),V(79,0,48),V(80,0,7),V(80,0,-23),V(79,0,-48),V(77,0,-77),
                V(47,0,-73),V(15,0,-73),V(-14,0,-76),V(-42,0,-74),V(-19,0,-58),V(28,0,-55),
                V(-53,0,-7),V(48,0,52),V(-41,0,55),V(51,0,-47)};
            int planted=0;
            for(int i=0;i<candidates.Length;i++)
            {
                if(!Find(Flat(candidates[i],4.6f,4.6f),candidates[i],blocked,5,out Vector3 p))continue;
                var t=Node("Street tree "+i,root,p).transform;
                float h=3.7f+(i%3)*.35f;
                Rod("Tree trunk",t,V(0,0,0),V(0,h*.75f,0),.28f,Wood);
                var capsule=t.gameObject.AddComponent<CapsuleCollider>();capsule.radius=.16f;capsule.height=h*.68f;capsule.center=V(0,h*.34f,0);
                Form("Street crown A",t,V(-.55f,h*.73f,0),V(1.75f,1.35f,1.6f),i%3==0?Green:Gold);
                Form("Street crown B",t,V(.58f,h*.78f,.15f),V(1.55f,1.45f,1.65f),i%3==0?Olive:Ochre);
                Form("Street crown C",t,V(0,h*.93f,-.1f),V(1.65f,1.30f,1.5f),i%3==0?Green:Gold);
                Bounds actual=Expand(VisualBounds(t),.35f);
                if(!Fits(actual,blocked)){UnityEngine.Object.DestroyImmediate(t.gameObject);continue;}
                blocked.Add(actual);planted++;
            }
            D78CollectibleWorld.Build(root,spots,(position)=>Find(Flat(position,1.6f,1.6f),position,blocked,16,out Vector3 found)?(Vector3?)found:null,(position)=>blocked.Add(Flat(position,2.4f,2.4f)));
            original=spots.ToArray();
            Debug.Log("[District78] Landscape placement: "+moved+" trees relocated, "+removed+" removed, "+planted+" new trees, "+pockets+" local plazas. No additional runtime placement.");
        }
    }
}
