using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78CartoonYard
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        internal static GameObject Tree(Transform root,Vector3 position,float h,int seed)
        {
            var go=Node("Autumn tree "+seed,root,position);var t=go.transform;
            Rod("Tree trunk",t,V(0,0,0),V(.08f,h*.70f,0),h*.085f,Wood);
            var coll=go.AddComponent<CapsuleCollider>();coll.center=V(0,h*.22f,0);coll.height=h*.44f;coll.radius=h*.045f;
            var rng=new System.Random(seed+78);float Rand(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
            Material[] palette=seed%5==0?new[]{Olive,Green,Gold}:new[]{Gold,Ochre,Gold,Rust};
            for(int i=0;i<5;i++)
            {
                float angle=i*2.39996f+seed;Vector3 p=V(Mathf.Cos(angle)*h*.18f,h*(.58f+i*.057f),Mathf.Sin(angle)*h*.18f);
                Rod("Woody branch",t,V(0,h*.38f,0),p,h*.032f,Wood);
                for(int j=0;j<3;j++)
                {
                    Vector3 off=V(Rand(-.13f,.13f)*h,Rand(-.02f,.13f)*h,Rand(-.13f,.13f)*h);float radius=Rand(.23f,.32f)*h;
                    var crown=Form("Golden leaf cluster",t,p+off,V(radius,radius*.80f,radius),palette[(i+j)%palette.Length]);crown.transform.localRotation=Quaternion.Euler(Rand(-20,20),Rand(0,360),Rand(-15,15));
                }
            }
            Form("Crown top",t,V(0,h*.90f,0),V(h*.36f,h*.25f,h*.36f),Gold);return go;
        }
        internal static void Dress(Transform world)
        {
            var root=Node("Colorful courtyard landmarks",world,Vector3.zero).transform;
            for(int j=0;j<3;j++)
            {
                Vector3 center=V(6.7f+j*.88f,.01f,19.5f);Material paint=j==0?Red:j==1?Gold:Green;
                for(int i=0;i<12;i++)
                {
                    float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                    Rod("Painted playground tyre",root,center+V(Mathf.Cos(a)*.36f,Mathf.Sin(a)*.36f,0),center+V(Mathf.Cos(b)*.36f,Mathf.Sin(b)*.36f,0),.16f,paint);
                }
            }
            for(int i=0;i<6;i++)
            {
                float z=-9.2f+i*.58f;float x=-1.05f;
                Part("Chalk horizontal",root,V(x,.075f,z),V(.65f,.006f,.025f),White);
                Part("Chalk left",root,V(x-.325f,.075f,z+.27f),V(.025f,.006f,.56f),White);Part("Chalk right",root,V(x+.325f,.075f,z+.27f),V(.025f,.006f,.56f),White);
            }
            Part("Chalk end",root,V(-1.05f,.075f,-5.72f),V(.65f,.006f,.025f),White);
            var random=new System.Random(78);Material[] petal={White,Gold,Red,Teal};
            for(int b=0;b<6;b++)
            {
                if(b==1||b==2||b==3)continue;
                Vector3 p=V(-6.1f,0,-17+b*6.6f);
                Part("Low flower border",root,p+V(0,.08f,0),V(1.5f,.16f,.83f),Concrete);Part("Flower soil",root,p+V(0,.18f,0),V(1.38f,.06f,.71f),Wood);
                for(int j=0;j<6;j++)
                {
                    float x=(float)random.NextDouble()*1.08f-.54f,z=(float)random.NextDouble()*.48f-.24f;
                    Vector3 stem=p+V(x,.22f,z);float height=.16f+(float)random.NextDouble()*.18f;
                    Rod("Flower stem",root,stem,stem+V(0,height,0),.035f,Green);
                    for(int k=0;k<4;k++){float a=k*Mathf.PI*.5f;Form("Flower petal",root,stem+V(Mathf.Cos(a)*.055f,height,Mathf.Sin(a)*.055f),V(.12f,.08f,.12f),petal[(b+j)%4]);}
                    Form("Flower centre",root,stem+V(0,height+.035f,0),V(.09f,.065f,.09f),Gold);
                }
            }
            var shed=world.Find("Equipment storage");
            if(shed)
            {
                var sign=shed.Find("Storage sign");if(sign)sign.localScale=V(3.35f,.48f,.09f);
                var signText=shed.Find("Sign СКЛАД");if(signText){var tm=signText.GetComponent<TextMesh>();if(tm){tm.text="ПОДРАБОТКА";tm.color=C(0xb92f22);tm.characterSize=.023f;}}
            }
            for(int i=0;i<2;i++)
            {
                var milk=Node("Milk churn "+i,root,V(-4.75f+i*.42f,0,-7.2f)).transform;
                Form("Churn body",milk,V(0,.29f,0),V(.35f,.58f,.35f),Frame,"tube");Form("Churn neck",milk,V(0,.61f,0),V(.22f,.13f,.22f),Frame,"tube");Form("Churn lid",milk,V(0,.69f,0),V(.26f,.05f,.26f),Metal,"tube");
            }
        }
    }
}
