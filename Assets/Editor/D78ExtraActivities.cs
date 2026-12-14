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
            string path="Assets/Models/Vegetation/Tree"+(1+seed%4)+".fbx";
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(!asset)throw new System.InvalidOperationException("Missing tree: "+path);
            var wrapper=Node("Tree "+seed,root,position);
            var model=(GameObject)PrefabUtility.InstantiatePrefab(asset,wrapper.transform);
            var renderers=model.GetComponentsInChildren<Renderer>(true);if(renderers.Length==0)throw new System.InvalidOperationException("Tree renderer missing");
            var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            model.transform.localScale*=height/Mathf.Max(.01f,bounds.size.y);
            bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            model.transform.position+=position-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            wrapper.transform.localRotation=Quaternion.Euler(0,seed*71,0);
            foreach(var renderer in renderers)
            {
                var slots=renderer.sharedMaterials;
                for(int i=0;i<slots.Length;i++)
                {
                    var src=slots[i];string n=src?src.name.ToLowerInvariant():"";
                    Color color=src&&src.HasProperty("_Color")?src.color:Color.green;
                    bool leaves=n.Contains("leaf")||n.Contains("leav")||n.Contains("foli")||color.g>color.r*1.12f;
                    Material[] canopy={Olive,Green,Ochre,Gold,Rust};
                    slots[i]=leaves?canopy[Mathf.Abs(seed*7+i*3)%canopy.Length]:Wood;
                }
                renderer.sharedMaterials=slots;
            }
            var capsule=wrapper.AddComponent<CapsuleCollider>();capsule.center=V(0,height*.22f,0);capsule.height=height*.44f;capsule.radius=.25f;
            return wrapper;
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
}
