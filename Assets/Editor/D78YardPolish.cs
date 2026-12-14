using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78YardPolish
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static Transform Broom(Transform parent)
        {
            var broom=Node("Working broom",parent,Vector3.zero).transform;
            Rod("Wooden handle",broom,V(0,-.74f,0),V(0,.55f,0),.035f,Wood);
            Part("Brush collar",broom,V(0,-.77f,0),V(.18f,.08f,.09f),Metal);
            for(int i=0;i<7;i++)
            {
                var bristle=Rod("Straw bundle",broom,V((i-3)*.019f,-.79f,0),V((i-3)*.045f,-.97f,0),.037f,i%2==0?Gold:Wood);
            }
            broom.gameObject.SetActive(false);return broom;
        }
        internal static void Build(Transform world)
        {
            var root=Node("Courtyard detail and wind",world,Vector3.zero).transform;
            var random=new System.Random(1978);
            float Rand(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());
            // Detail strips are off the main footpaths and clear of job targets.
            for(int i=0;i<10;i++)
            {
                float z=-17+i*3.6f;
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*5.9f;
                    if(side<0&&z>-11&&z<14||side>0&&z>-12&&z<0)continue;
                    for(int k=0;k<4;k++)
                    {
                        float xx=x+Rand(-.35f,.35f),zz=z+Rand(-.55f,.55f);
                        float h=Rand(.11f,.23f);
                        var grass=Part("Grass tuft",root,V(xx,h*.5f-.02f,zz),V(.035f,h,.07f),Green);
                        grass.transform.localRotation=Quaternion.Euler(Rand(-22,22),Rand(0,360),Rand(-20,20));
                        var leaf=Part("Scattered autumn leaf",root,V(xx+.25f,.012f,zz),V(.10f,.012f,.18f),k%3==0?Brick:Gold);
                        leaf.transform.localRotation=Quaternion.Euler(0,Rand(0,360),0);
                    }
                }
            }
            // Small flower clusters and painted rubbish bins near the north walk.
            for(int i=0;i<5;i++)
            {
                float x=-11+i*5.0f;
                var bed=Node("Flower border",root,V(x,0,26.2f)).transform;
                Part("Soil border",bed,V(0,.04f,0),V(1.7f,.10f,.52f),Wood);
                for(int j=0;j<6;j++)
                {
                    float xx=-.68f+j*.27f;
                    Rod("Flower stem",bed,V(xx,.08f,0),V(xx,.24f,0),.025f,Green);
                    Form("Flower head",bed,V(xx,.27f,0),V(.17f,.12f,.17f),j%3==0?Red:j%3==1?Gold:Cream);
                }
            }
            foreach(Vector3 pos in new[]{V(4.5f,0,6.6f),V(-5.4f,0,-15.8f),V(11.5f,0,-29.9f)})
            {
                var bin=Node("Painted street bin",root,pos).transform;
                Form("Bin body",bin,V(0,.35f,0),V(.43f,.68f,.43f),Blue,"tube");
                Part("Bin opening",bin,V(0,.70f,0),V(.28f,.035f,.25f),Roof);
                bin.gameObject.AddComponent<BoxCollider>().size=V(.43f,.72f,.43f);
                bin.GetComponent<BoxCollider>().center=V(0,.36f,0);
            }
            // A tiny original, double-sided leaf mesh, used by all three bounded emitters.
            const string path="Assets/Meshes/wind_leaf.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh){mesh=new Mesh{name="Wind leaf"};AssetDatabase.CreateAsset(mesh,path);}
            mesh.Clear();
            var points=new[]{V(0,0,-.55f),V(-.34f,0,0),V(0,.10f,.55f),V(.34f,0,0),V(0,.13f,0)};
            var uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right,new Vector2(.5f,.5f)};
            var vertices=new Vector3[10];var uvBoth=new Vector2[10];
            for(int i=0;i<5;i++){vertices[i]=vertices[i+5]=points[i];uvBoth[i]=uvBoth[i+5]=uv[i];}
            mesh.vertices=vertices;mesh.uv=uvBoth;
            // Separate back-face vertices so opposite normals do not cancel.
            mesh.triangles=new[]{0,1,4,1,2,4,2,3,4,3,0,4,9,6,5,9,7,6,9,8,7,9,5,8};
            mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
            Wind(root,mesh,V(-6,2.8f,-12),Gold);
            Wind(root,mesh,V(5,2.8f,4),Brick);
            Wind(root,mesh,V(-4,3.2f,20),Gold);
        }
        static void Wind(Transform root,Mesh mesh,Vector3 p,Material material)
        {
            var go=Node("Drifting autumn leaves",root,p);
            var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.loop=true;main.duration=8;main.startLifetime=new ParticleSystem.MinMaxCurve(5,8);
            main.startSpeed=0;main.startSize=new ParticleSystem.MinMaxCurve(.12f,.23f);main.gravityModifier=.025f;
            main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=28;main.startRotation3D=true;
            main.startRotationX=new ParticleSystem.MinMaxCurve(0,6.28f);main.startRotationY=new ParticleSystem.MinMaxCurve(0,6.28f);
            main.startRotationZ=new ParticleSystem.MinMaxCurve(0,6.28f);main.playOnAwake=true;
            var emission=ps.emission;emission.rateOverTime=2.3f;
            var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=V(7,1,8);
            var vel=ps.velocityOverLifetime;vel.enabled=true;vel.space=ParticleSystemSimulationSpace.World;
            vel.x=new ParticleSystem.MinMaxCurve(.30f,.65f);vel.y=new ParticleSystem.MinMaxCurve(-.12f,-.04f);vel.z=new ParticleSystem.MinMaxCurve(-.12f,.15f);
            var noise=ps.noise;noise.enabled=true;noise.strength=.22f;noise.frequency=.5f;noise.scrollSpeed=.2f;
            var spin=ps.rotationOverLifetime;spin.enabled=true;spin.separateAxes=true;spin.x=new ParticleSystem.MinMaxCurve(-1.3f,1.3f);spin.y=new ParticleSystem.MinMaxCurve(-1.5f,1.5f);spin.z=new ParticleSystem.MinMaxCurve(-1.1f,1.1f);
            var renderer=go.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Mesh;renderer.mesh=mesh;renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        }
    }
}
