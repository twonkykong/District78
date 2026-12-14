using System;
using System.Collections.Generic;
using UnityEngine;
using static District78.Editor.D78Art;
namespace District78.Editor
{
    internal static class D78CollectibleWorld
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static void Build(Transform root,List<DistrictSpot> spots,Func<Vector3,Vector3?> find,Action<Vector3> reserve)
        {
            Vector3[] positions={V(-75,0,-12),V(75,0,55),V(14,0,80),V(-31,0,-63),V(43,0,51),V(-75,0,24),V(76,0,-15),V(-42,0,73),V(12,0,-80),V(74,0,11),V(-73,0,-52),V(32,0,-70),V(-16,0,74),V(54,0,52),V(-71,0,70),V(79,0,-51),V(20,0,66),V(-56,0,-48),V(47,0,-54),V(-29,0,68)};
            int count=0;
            for(int i=0;i<positions.Length;i++)
            {
                Vector3? point=find(positions[i]);
                if(!point.HasValue)
                {
                    // Deterministic fallback across the outer ring; preserve stable IDs.
                    for(int j=0;j<36&&!point.HasValue;j++){float angle=(i*17+j)*Mathf.PI/18;point=find(V(Mathf.Cos(angle)*78,0,Mathf.Sin(angle)*78));}
                }
                if(!point.HasValue){Debug.LogError("[District78] No safe location for album item "+i);continue;}
                Vector3 p=point.Value;reserve(p);
                var s=D78World.Spot(root,"НАХОДКА","COLLECTIBLE",SpotKind.AlbumItem,p,0);s.contentId=i;
                var model=Node("Album collectible "+i,s.transform,V(0,.35f,0)).transform;
                Material paint=i%3==0?Gold:i%3==1?Red:Blue;
                if(i<5)
                {
                    Form("Badge",model,V(0,0,0),V(.40f,.085f,.40f),paint,"tube");
                    Form("Badge emblem",model,V(0,.07f,0),V(.21f,.09f,.21f),Cream,"tube");
                }
                else if(i<10)
                {
                    Part("Toy body",model,V(0,0,0),V(.48f,.23f,.31f),paint);
                    Part("Toy roof",model,V(0,.17f,0),V(.30f,.13f,.26f),Cream);
                    for(int j=0;j<4;j++)Form("Toy wheel",model,V(j%2==0?-.17f:.17f,-.09f,j<2?-.15f:.15f),V(.13f,.13f,.08f),Roof);
                }
                else if(i<15)
                {
                    Part("Collectible paper",model,V(0,0,0),V(.43f,.04f,.31f),Cream);
                    Part("Printed emblem",model,V(-.08f,.028f,0),V(.15f,.012f,.18f),paint);
                }
                else
                {
                    Form("Sports souvenir",model,V(0,0,0),V(.35f,.31f,.35f),paint,i==15?"tube":"round");
                    if(i==18)Part("Trophy stand",model,V(0,-.17f,0),V(.30f,.09f,.30f),Wood);
                }
                Form("Collectible glow base",s.transform,V(0,.08f,0),V(.75f,.025f,.75f),Gold,"tube");
                var label=s.transform.Find("World marker");if(label){var billboard=label.GetComponent<DistrictBillboard>();if(billboard)billboard.showWhenDistant=true;}
                foreach(var c in s.GetComponentsInChildren<Collider>(true))c.enabled=false;
                spots.Add(s);count++;
            }
            Debug.Log("[District78] Album items placed: "+count+"/20");
            // Four small ambient birds, no physics or NavMesh agents.
            for(int i=0;i<4;i++)
            {
                Vector3? p=find(positions[(i*5+2)%positions.Length]);if(!p.HasValue)continue;reserve(p.Value);
                var bird=Node("Courtyard pigeon "+i,root,p.Value).transform;
                Form("Pigeon body",bird,V(0,.20f,0),V(.24f,.24f,.39f),Concrete);
                Form("Pigeon head",bird,V(0,.36f,.15f),V(.16f,.17f,.16f),Frame);
                Form("Pigeon beak",bird,V(0,.34f,.24f),V(.07f,.06f,.10f),Gold);
                foreach(float x in new[]{-.065f,.065f})Rod("Pigeon foot",bird,V(x,.02f,0),V(x,.11f,0),.025f,Red);
                var ambient=bird.gameObject.AddComponent<DistrictBird>();ambient.phase=i*1.7f;
            }
        }
    }
}
