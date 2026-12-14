using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78VisualDirection
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static void ContactShadow(Transform actor)
        {
            var shader=Shader.Find("District78/ContactShadow");
            if(!shader||!shader.isSupported)return;
            const string matPath="Assets/Materials/character_contact.mat",meshPath="Assets/Meshes/contact_shadow.asset";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,matPath);}mat.shader=shader;mat.color=new Color(.13f,.15f,.12f,.43f);EditorUtility.SetDirty(mat);
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if(!mesh)
            {
                mesh=new Mesh{name="Soft contact quad"};
                mesh.vertices=new[]{V(-.5f,0,-.5f),V(-.5f,0,.5f),V(.5f,0,.5f),V(.5f,0,-.5f)};
                mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,meshPath);
            }
            var go=Node("Ground contact shadow",actor,V(0,.01f,0));go.transform.localScale=V(1.12f,1,.90f);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            go.AddComponent<DistrictGroundShadow>().actor=actor;
        }
        internal static void Dress(Transform world)
        {
            var root=Node("1978 courtyard stories",world,Vector3.zero).transform;
            // Keep paths and all gameplay targets clear. Original meshes, no external asset download.
            Laundry(root,V(-19,0,-4),20);
            Laundry(root,V(22,0,-8),90);
            Bike(root,V(5.1f,.10f,14.2f),90,Teal);
            Bike(root,V(-5.4f,.10f,18.3f),-12,Rust);
            Notice(root,V(4.6f,0,-11.8f));
            Notice(root,V(-8.1f,0,19));
            Planters(root,V(-18,0,5.6f));
            Planters(root,V(22,0,5.8f));
            // Weathered paving repair patches and visible sewer lids, all flat/nonblocking.
            for(int i=0;i<6;i++)
            {
                float z=-17+i*7.0f;
                Part("Paving repair",root,V(-1.6f,.078f,z),V(.52f,.008f,.72f),Concrete);
                var lid=Form("Cast iron manhole",root,V(1.55f,.08f,z+.75f),V(.55f,.025f,.55f),Roof,"tube");
                for(int j=0;j<3;j++)Part("Manhole rib",lid.transform,V(0,.52f,(j-1)*.22f),V(.62f,.08f,.055f),Metal);
            }
            BatchDecor(root);
        }
        static void Laundry(Transform parent,Vector3 p,float yaw)
        {
            var g=Node("Laundry drying yard",parent,p).transform;g.localRotation=Quaternion.Euler(0,yaw,0);
            foreach(float x in new[]{-2.2f,2.2f})
            {
                Rod("Laundry pole",g,V(x,0,0),V(x,2.35f,0),.095f,Metal).AddComponent<BoxCollider>();
                Rod("Laundry crossbar",g,V(x,2.25f,-.5f),V(x,2.25f,.5f),.055f,Metal);
            }
            Material[] cloth={Cream,Teal,Rust,Curtain,Ochre};
            for(int row=0;row<2;row++)
            {
                float z=row==0?-.38f:.38f;
                Rod("Clothesline",g,V(-2.2f,2.25f,z),V(2.2f,2.25f,z),.018f,Wood);
                for(int i=0;i<4;i++)
                {
                    float x=-1.60f+i*1.04f;float h=.66f+(i%3)*.17f;
                    var piece=Node("Hanging household linen",g,V(x,2.23f,z)).transform;
                    for(int k=0;k<4;k++)
                    {
                        float xx=(k-1.5f)*.19f;float fold=Mathf.Sin(k*1.8f)*.035f;
                        Part("Fabric fold",piece,V(xx,-h*.5f,fold),V(.195f,h,.035f),cloth[(i+row*2)%cloth.Length]);
                    }
                    Part("Clothespin A",piece,V(-.27f,.005f,0),V(.04f,.10f,.05f),Wood);
                    Part("Clothespin B",piece,V(.27f,.005f,0),V(.04f,.10f,.05f),Wood);
                }
            }
        }
        static void Bike(Transform parent,Vector3 p,float yaw,Material paint)
        {
            var b=Node("1970s steel bicycle",parent,p).transform;b.localRotation=Quaternion.Euler(0,yaw,0);
            foreach(float x in new[]{-.63f,.63f})
            {
                Vector3 c=V(x,.34f,0);
                for(int i=0;i<16;i++)
                {
                    float a=i*Mathf.PI/8,aa=(i+1)*Mathf.PI/8;
                    Vector3 u=c+V(Mathf.Cos(a)*.32f,Mathf.Sin(a)*.32f,0);
                    Vector3 v=c+V(Mathf.Cos(aa)*.32f,Mathf.Sin(aa)*.32f,0);
                    Rod("Rubber tyre",b,u,v,.045f,Roof);if(i%2==0)Rod("Spoke",b,c,u,.009f,Frame);
                }
                Form("Wheel hub",b,c,V(.075f,.075f,.11f),Metal);
            }
            Vector3 rear=V(-.63f,.34f,0),front=V(.63f,.34f,0),pedal=V(-.10f,.37f,0),seat=V(-.29f,.83f,0),head=V(.42f,.80f,0);
            foreach(var pair in new[]{new[]{rear,pedal},new[]{rear,seat},new[]{seat,pedal},new[]{seat,head},new[]{pedal,head},new[]{head,front}})
                Rod("Painted frame tube",b,pair[0],pair[1],.046f,paint);
            Rod("Seat post",b,seat,seat+Vector3.up*.11f,.039f,Metal);
            Part("Leather saddle",b,seat+Vector3.up*.13f,V(.26f,.075f,.13f),Roof);
            Rod("Handlebar stem",b,head,V(.39f,1.06f,0),.04f,Metal);
            Rod("Handlebar",b,V(.39f,1.06f,-.24f),V(.39f,1.06f,.24f),.035f,Metal);
            Form("Chain ring",b,pedal,V(.19f,.19f,.045f),Roof);
            var collider=b.gameObject.AddComponent<BoxCollider>();collider.center=V(0,.51f,0);collider.size=V(1.83f,1.02f,.40f);
        }
        static void Notice(Transform parent,Vector3 p)
        {
            var b=Node("Community notice stand",parent,p).transform;
            Rod("Notice post",b,V(0,0,0),V(0,1.9f,0),.11f,Metal).AddComponent<BoxCollider>();
            Part("Notice frame",b,V(0,1.62f,0),V(1.45f,.85f,.10f),Wood,true);
            Part("Notice paper",b,V(0,1.62f,-.065f),V(1.30f,.72f,.035f),Cream);
            D78World.Sign(b,"ОБЪЯВЛЕНИЯ",V(0,1.85f,-.09f),Rust,.016f);
            for(int i=0;i<3;i++)for(int j=0;j<4;j++)Part("Printed line",b,V(-.43f+i*.41f,1.65f-j*.07f,-.09f),V(.28f-j*.035f,.018f,.012f),Concrete);
        }
        static void Planters(Transform parent,Vector3 p)
        {
            var b=Node("Courtyard planting",parent,p).transform;
            for(int i=0;i<3;i++)
            {
                Vector3 c=V(0,0,i*1.25f);
                Part("Concrete planter",b,c+V(0,.16f,0),V(1.05f,.32f,.92f),Concrete,true);
                Part("Planting soil",b,c+V(0,.33f,0),V(.90f,.045f,.76f),Wood);
                for(int j=0;j<4;j++)Form("Autumn perennial",b,c+V((j-1.5f)*.18f,.50f,Mathf.Sin(j*2)*.13f),V(.33f,.36f,.36f),j%2==0?Olive:Ochre);
            }
        }
        static void BatchDecor(Transform root)
        {
            // Batch stationary decoration per material. Keep collider-bearing objects and text independent.
            var batches=new Dictionary<Material,List<CombineInstance>>();var objects=new List<GameObject>();
            foreach(var mf in root.GetComponentsInChildren<MeshFilter>())
            {
                var mr=mf.GetComponent<MeshRenderer>();if(!mr||!mf.sharedMesh||!mr.sharedMaterial||mf.GetComponent<Collider>()||mf.transform.childCount>0)continue;
                if(!batches.TryGetValue(mr.sharedMaterial,out var items)){items=new List<CombineInstance>();batches.Add(mr.sharedMaterial,items);}
                items.Add(new CombineInstance{mesh=mf.sharedMesh,transform=root.worldToLocalMatrix*mf.transform.localToWorldMatrix});objects.Add(mf.gameObject);
            }
            foreach(var batch in batches)
            {
                var mesh=new Mesh{name="1978 "+batch.Key.name,indexFormat=IndexFormat.UInt32};mesh.CombineMeshes(batch.Value.ToArray(),true,true);
                string path="Assets/Meshes/1978_detail_"+batch.Key.name+".asset";
                var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(old){EditorUtility.CopySerialized(mesh,old);UnityEngine.Object.DestroyImmediate(mesh);mesh=old;EditorUtility.SetDirty(mesh);}
                else AssetDatabase.CreateAsset(mesh,path);
                var g=Node("Batched "+batch.Key.name,root,Vector3.zero);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=batch.Key;
            }
            foreach(var go in objects)UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
