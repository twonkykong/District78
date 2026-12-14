using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78CartoonPeople
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static Material material;
        static Material AvatarMaterial()
        {
            if(material)return material;
            const string path="Assets/Materials/cartoon_people.mat";
            var shader=Shader.Find("District78/CartoonAvatar");
            if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException("Cartoon shader unavailable");
            material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!material){material=new Material(shader);AssetDatabase.CreateAsset(material,path);}
            material.shader=shader;material.color=Color.white;EditorUtility.SetDirty(material);return material;
        }
        // One mesh per segment with baked vertex colours, no separate face/accessory draw calls.
        sealed class Geometry
        {
            readonly List<Vector3> vertices=new List<Vector3>(),normals=new List<Vector3>();
            readonly List<Color> colors=new List<Color>();readonly List<int> indices=new List<int>();
            static readonly float[] grid={-1,-.72f,.72f,1};
            public void Box(Vector3 center,Vector3 size,Color color,float radius=.35f,float tilt=0)
            {
                Quaternion rotation=Quaternion.Euler(0,0,tilt);Vector3 half=size*.5f;
                float bevel=Mathf.Min(half.x,Mathf.Min(half.y,half.z))*Mathf.Clamp01(radius);
                Vector3 core=half-Vector3.one*bevel;
                foreach(Vector3 n in new[]{Vector3.forward,Vector3.back,Vector3.right,Vector3.left,Vector3.up,Vector3.down})
                {
                    Vector3 u=Mathf.Abs(n.y)>.9f?Vector3.right:Vector3.Cross(Vector3.up,n);
                    Vector3 v=Vector3.Cross(n,u);int start=vertices.Count;
                    for(int y=0;y<4;y++)for(int x=0;x<4;x++)
                    {
                        Vector3 q=Vector3.Scale(n+u*grid[x]+v*grid[y],half);
                        Vector3 c=V(Mathf.Clamp(q.x,-core.x,core.x),Mathf.Clamp(q.y,-core.y,core.y),Mathf.Clamp(q.z,-core.z,core.z));
                        Vector3 normal=(q-c).normalized;if(normal.sqrMagnitude<.01f)normal=n;
                        vertices.Add(center+rotation*(c+normal*bevel));normals.Add(rotation*normal);colors.Add(color);
                    }
                    for(int y=0;y<3;y++)for(int x=0;x<3;x++){int a=start+y*4+x,b=a+1,c=a+4,d=c+1;indices.AddRange(new[]{a,b,d,a,d,c});}
                }
            }
            public Mesh Save(string path)
            {
                var m=new Mesh{name="Rounded cartoon geometry",indexFormat=IndexFormat.UInt32};
                m.SetVertices(vertices);m.SetNormals(normals);m.SetColors(colors);m.SetTriangles(indices,0);m.RecalculateBounds();
                var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(old){EditorUtility.CopySerialized(m,old);UnityEngine.Object.DestroyImmediate(m);EditorUtility.SetDirty(old);return old;}
                AssetDatabase.CreateAsset(m,path);return m;
            }
        }
        static int Hash(string s){unchecked{int h=17;foreach(char c in s)h=h*31+c;return h&int.MaxValue;}}
        internal static void Build(DistrictActor a,Transform model,int id,string name,Material requested)
        {
            var root=a.transform;int seed=Hash(name);bool hero=name=="Player",coach=name.Contains("Coach"),rival=name=="Rival",female=id>=4;
            Color navy=C(0x23334e),white=C(0xfff1d7),skin=C(new[]{0xf5bd85,0xe8a776,0xf3c397,0xd99868}[seed%4]);
            Color hair=C(new[]{0x49302a,0x714527,0x2d292b,0xb47d38}[seed%4]);
            Color outfit=hero?new Color(1,1,1,0):coach?C(0x38647b):rival?C(0xa73536):requested.color;
            if(!hero&&!coach&&!rival)outfit=C(new[]{0x387fb6,0xc45c35,0x669944,0xa43f48,0xb88a43,0x458c84}[seed%6]);
            Color lower=female?C(0x445174):rival?C(0x702d42):navy;
            var growth=new List<Transform>();var rest=new List<Vector3>();var clothes=new List<Renderer>();
            var head=model.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name.Equals("Head",StringComparison.OrdinalIgnoreCase)||t.name.EndsWith(":Head",StringComparison.OrdinalIgnoreCase));
            if(!head)head=a.torso;
            string prefix="Assets/Meshes/Cartoon_"+name.Replace(" ","_")+"_"+id+"_";int index=0;
            Transform Segment(string label,Transform parent,Vector3 center,Quaternion rotation,Geometry geometry,bool grow=false,bool clothing=false)
            {
                var go=new GameObject(label);var t=go.transform;t.position=center;t.rotation=rotation;t.SetParent(parent,true);
                go.AddComponent<MeshFilter>().sharedMesh=geometry.Save(prefix+(index++)+".asset");
                var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=AvatarMaterial();renderer.shadowCastingMode=ShadowCastingMode.On;
                if(grow){growth.Add(t);rest.Add(t.localScale);}if(clothing)clothes.Add(renderer);return t;
            }
            var g=new Geometry();
            Vector3 shoulder=(a.leftArm.position+a.rightArm.position)*.5f,waist=a.hips.position;
            float bodyHeight=.54f;
            float width=.40f;
            Vector3 chest=Vector3.Lerp(waist,shoulder,.54f);
            g.Box(V(0,.025f,0),V(width,bodyHeight*.86f,.29f),outfit,.40f);
            g.Box(V(0,-bodyHeight*.40f,0),V(width*.87f,.12f,.27f),outfit*.79f);
            g.Box(V(0,bodyHeight*.46f,0),V(.21f,.09f,.20f),outfit*.78f);
            g.Box(V(0,.025f,.151f),V(.022f,bodyHeight*.82f,.022f),white);
            g.Box(V(0,bodyHeight*.25f,.168f),V(.044f,.058f,.024f),white);
            g.Box(V(-width*.24f,-.07f,.151f),V(.10f,.025f,.012f),outfit*.66f,.2f,-20);
            g.Box(V(width*.24f,-.07f,.151f),V(.10f,.025f,.012f),outfit*.66f,.2f,20);
            a.jacket=Segment("Cartoon jacket",a.torso,chest,root.rotation,g,true,true).GetComponent<Renderer>();
            g=new Geometry();g.Box(Vector3.zero,V(.36f,.22f,.28f),lower);Segment("Cartoon waist",a.hips,waist,root.rotation,g,true);
            void Limb(Transform first,Transform second,string label,float w,float depth,Color col,bool grow,bool sleeve,bool stripe)
            {
                Vector3 dir=second.position-first.position;float length=Mathf.Max(.08f,dir.magnitude);
                Quaternion rot=dir.sqrMagnitude>.00001f?Quaternion.FromToRotation(root.up,dir.normalized)*root.rotation:root.rotation;
                var geo=new Geometry();geo.Box(Vector3.zero,V(w,length+.072f,depth),col,.48f);
                if(stripe)
                {
                    float sign=first.position.x<root.position.x?-1:1;
                    geo.Box(V(sign*w*.48f,0,.005f),V(.022f,length*.88f,depth*.68f),white,.17f);
                    geo.Box(V(sign*w*.48f,0,-depth*.30f),V(.022f,length*.88f,.022f),white,.12f);
                }
                if(sleeve)geo.Box(V(0,length*.44f,0),V(w*.94f,.07f,depth*.96f),col*.80f);
                Segment(label,first,(first.position+second.position)*.5f,rot,geo,grow,sleeve);
            }
            for(int i=0;i<2;i++)
            {
                bool left=i==0;Transform arm=left?a.leftArm:a.rightArm,fore=left?a.leftForearm:a.rightForearm,hand=left?a.leftHand:a.rightHand;
                Transform thigh=left?a.leftLeg:a.rightLeg,shin=left?a.leftShin:a.rightShin,foot=left?a.leftFoot:a.rightFoot;
                bool bare=rival||(!hero&&!coach&&!female&&(id==2||seed%4==0));
                Limb(arm,fore,"Upper sleeve "+i,.17f,.20f,bare?skin:outfit,true,!bare,!bare);
                Limb(fore,hand,"Forearm "+i,.155f,.18f,bare?skin:outfit,true,!bare,!bare);
                g=new Geometry();g.Box(Vector3.zero,V(.145f,.16f,.14f),skin,.48f);g.Box(V(left ? .061f : -.061f,-.014f,.035f),V(.055f,.095f,.06f),skin,.42f);
                Segment("Cartoon hand "+i,hand,hand.position,root.rotation,g);
                Limb(thigh,shin,"Trouser upper "+i,.205f,.245f,lower,true,false,true);
                Limb(shin,foot,"Trouser lower "+i,.18f,.21f,lower,true,false,true);
                g=new Geometry();g.Box(V(0,-.015f,.06f),V(.205f,.135f,.32f),white,.28f);g.Box(V(0,-.073f,.06f),V(.213f,.045f,.33f),C(0xe0d2b8));
                for(int s=0;s<3;s++)g.Box(V(0,.054f,.015f+s*.039f),V(.14f,.018f,.018f),navy,.2f);
                Segment("Sneaker "+i,foot,foot.position,root.rotation,g);
            }
            Vector3 faceCenter=head.position+root.up*.025f;
            g=new Geometry();g.Box(Vector3.zero,V(.43f,.43f,.37f),skin,.5f);g.Box(V(0,-.15f,.012f),V(.34f,.14f,.34f),skin,.55f);
            foreach(int s in new[]{-1,1})
            {
                g.Box(V(s*.224f,-.016f,-.01f),V(.075f,.125f,.10f),skin,.55f);
                g.Box(V(s*.089f,.032f,.181f),V(.091f,.109f,.032f),Color.white,.92f);
                g.Box(V(s*.083f,.028f,.203f),V(.049f,.073f,.023f),C(0x352f35),.85f);
                g.Box(V(s*.083f-.009f,.052f,.217f),V(.016f,.020f,.010f),Color.white,.45f);
                g.Box(V(s*.091f,.118f,.182f),V(.115f,.028f,.025f),hair,.40f,s*7);
            }
            g.Box(V(0,-.027f,.204f),V(.066f,.067f,.054f),skin,.55f);
            g.Box(V(0,-.105f,.189f),V(seed%3==0 ? .09f:.114f,.024f,.025f),C(0x844b3a),.65f);
            g.Box(V(0,-.105f,.205f),V(.071f,.015f,.009f),white,.3f);
            Geometry face=g; if(hero)g=new Geometry();
            g.Box(V(0,.142f,-.017f),V(.46f,.21f,.40f),hair,.46f);g.Box(V(0,.031f,-.135f),V(.44f,.24f,.18f),hair,.32f);
            if(coach||(!hero&&!rival&&seed%4==0))
            {
                g.Box(V(0,.216f,0),V(.48f,.12f,.40f),coach?navy:C(0x775345),.34f);g.Box(V(0,.179f,.19f),V(.34f,.045f,.19f),navy);
                if(coach){g.Box(V(-.045f,-.081f,.196f),V(.09f,.036f,.028f),hair,.4f,-7);g.Box(V(.045f,-.081f,.196f),V(.09f,.036f,.028f),hair,.4f,7);}
            }
            else
            {
                for(int i=0;i<5;i++){float x=(i-2)*.082f;g.Box(V(x,.19f+Mathf.Sin(i*.9f)*.04f,.105f),V(.125f,.14f,.20f),hair,.60f,-17+i*7);}
                if(female){g.Box(V(-.18f,-.11f,-.06f),V(.13f,.32f,.22f),hair,.48f);g.Box(V(.18f,-.11f,-.06f),V(.13f,.32f,.22f),hair,.48f);}
            }
            if(hero)
            {
                Segment("Expressive cartoon head",head,faceCenter,root.rotation,face);
                var styles=new List<GameObject>();
                styles.Add(Segment("Hair classic",head,faceCenter,root.rotation,g).gameObject);
                g=new Geometry();g.Box(V(0,.15f,0),V(.445f,.14f,.38f),C(0x5c4235),.40f);styles.Add(Segment("Hair crop",head,faceCenter,root.rotation,g).gameObject);
                g=new Geometry();g.Box(V(0,.15f,-.02f),V(.46f,.19f,.40f),C(0xa66c36),.48f);for(int k=0;k<4;k++)g.Box(V(-.13f+k*.085f,.20f,.12f),V(.12f,.12f,.18f),C(0xb77b42),.55f,-15+k*10);styles.Add(Segment("Hair ginger",head,faceCenter,root.rotation,g).gameObject);
                g=new Geometry();g.Box(V(0,.15f,0),V(.47f,.20f,.41f),navy,.46f);g.Box(V(0,.15f,.19f),V(.37f,.055f,.23f),navy,.30f);styles.Add(Segment("Hair cap",head,faceCenter,root.rotation,g).gameObject);
                a.hairStyles=styles.ToArray();for(int k=1;k<styles.Count;k++)styles[k].SetActive(false);
            }
            else Segment("Expressive cartoon head",head,faceCenter,root.rotation,g);
            a.cartoonGrowth=growth.ToArray();a.cartoonRestScale=rest.ToArray();a.cartoonClothing=clothes.ToArray();
            float initial=a.baseBuild*.01f;
            for(int i=0;i<growth.Count;i++)growth[i].localScale=Vector3.Scale(rest[i],V(1+initial*.32f,1,1+initial*.34f));
        }
    }
}
