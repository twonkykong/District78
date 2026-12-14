using System.IO;
using UnityEditor;
using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78CommercialArt
    {
        internal static Sprite DarkPanel,CreamPanel,RedButton,Badge,Star,RedStar,Bolt,Dumbbell,CompassArrow;
        internal static Sprite[] Activities;
        internal static void Generate()
        {
            DarkPanel=PanelArt("commercial_dark",0x182535,0x30435a,0xc5d5e0,0x101924);
            CreamPanel=PanelArt("commercial_cream",0xf4dab3,0xfffaeb,0xfff5df,0xb88f62);
            RedButton=PanelArt("commercial_action",0xc72d22,0xff5938,0xffedb5,0x8d211e);
            Badge=PanelArt("commercial_badge",0xe5a526,0xffdf6c,0xfff4bd,0x996c22,false);
            Star=IconArt("commercial_star",0xffc53b,0);RedStar=IconArt("commercial_red_star",0xe84a35,0);Bolt=IconArt("commercial_bolt",0xffc53b,1);Dumbbell=IconArt("commercial_dumbbell",0xffc53b,2);CompassArrow=IconArt("commercial_compass",0xffd75a,3);
            Activities=new[]{IconArt("club_coin",0xffc33c,4),IconArt("club_home",0xffb76b,5),IconArt("club_staff",0x75d5ff,6),IconArt("club_clothes",0x70cfff,7),IconArt("club_hair",0xed99ef,8),Dumbbell,IconArt("club_market",0x8cdf72,9),IconArt("club_quest",0xffd86b,10)};
        }
        static float Rounded(float x,float y,float w,float h,float radius)
        {
            Vector2 q=new Vector2(Mathf.Abs(x)-w+radius,Mathf.Abs(y)-h+radius);
            return radius-new Vector2(Mathf.Max(0,q.x),Mathf.Max(0,q.y)).magnitude-Mathf.Min(Mathf.Max(q.x,q.y),0);
        }
        static Sprite PanelArt(string name,int bottom,int top,int edge,int depth,bool slice=true)
        {
            const int size=128;var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float xx=x+.5f-size*.5f,yy=y+.5f-size*.5f;
                float shadow=Rounded(xx,yy+4,61,58,20),body=Rounded(xx,yy-2,60,55,18);
                Color color=C(depth);float alpha=Mathf.Clamp01(shadow+.5f);
                if(body>-.5f)
                {
                    Color inner=Color.Lerp(C(bottom),C(top),Mathf.Clamp01((yy+42)/92));
                    if(body>6&&yy>34)inner=Color.Lerp(inner,Color.white,.12f);
                    color=Color.Lerp(C(edge),inner,Mathf.SmoothStep(0,1,Mathf.Clamp01((body-2)/2)));alpha=Mathf.Max(alpha,Mathf.Clamp01(body+.5f));
                }
                color.a=alpha;tex.SetPixel(x,y,color);
            }
            return Save(name,tex,slice?new Vector4(25,27,25,25):Vector4.zero);
        }
        static Sprite IconArt(string name,int tint,int type)
        {
            const int size=64;var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float xx=(x+.5f-32)/32,yy=(y+.5f-32)/32,d;
                if(type==0)
                {
                    float angle=Mathf.Atan2(yy,xx)-Mathf.PI*.5f,sector=Mathf.Repeat(angle+Mathf.PI/5,Mathf.PI*2/5)-Mathf.PI/5;
                    d=Mathf.Lerp(.48f,.87f,1-Mathf.Abs(sector)/(Mathf.PI/5))-new Vector2(xx,yy).magnitude;
                }
                else if(type==1)
                {
                    float upper=Mathf.Min(yy+.06f,Mathf.Min(.89f-yy,.32f-Mathf.Abs(xx-yy*.40f)));
                    float lower=Mathf.Min(.12f-yy,Mathf.Min(yy+.90f,.30f-Mathf.Abs(xx-yy*.48f)));d=Mathf.Max(upper,lower);
                }
                else if(type==3)
                {
                    float tip=Mathf.Min(.87f-yy,Mathf.Min(yy+.16f,(.87f-yy)*.73f-Mathf.Abs(xx)));
                    float tail=Rounded(xx,yy+.27f,.19f,.57f,.10f);d=Mathf.Max(tip,tail);
                }
                else if(type>=4)
                {
                    float disc(float a,float b,float radius)=>radius-new Vector2(xx-a,yy-b).magnitude;
                    float rect(float a,float b,float w,float h,float rad)=>Rounded(xx-a,yy-b,w,h,rad);
                    float roof=Mathf.Min(yy-.05f,Mathf.Min(.82f-yy,(.82f-yy)*1.12f-Mathf.Abs(xx)));
                    if(type==4)d=Mathf.Min(disc(0,0,.83f),Mathf.Max(disc(0,0,.68f),.06f));
                    else if(type==5)d=Mathf.Max(roof,rect(0,-.28f,.58f,.38f,.06f));
                    else if(type==6)d=Mathf.Max(disc(0,.38f,.32f),rect(0,-.34f,.65f,.38f,.32f));
                    else if(type==7)d=Mathf.Max(rect(0,-.10f,.46f,.68f,.12f),rect(0,.30f,.84f,.26f,.13f));
                    else if(type==8)d=Mathf.Max(Mathf.Min(disc(-.40f,-.43f,.27f),-disc(-.40f,-.43f,.13f)),Mathf.Max(Mathf.Min(disc(.40f,-.43f,.27f),-disc(.40f,-.43f,.13f)),Mathf.Min(.86f-Mathf.Abs(yy),.10f-Mathf.Abs(Mathf.Abs(xx)-Mathf.Abs(yy)*.48f))));
                    else if(type==9)d=Mathf.Max(rect(0,-.22f,.66f,.55f,.13f),Mathf.Min(disc(0,.38f,.40f),-disc(0,.38f,.24f)));
                    else d=Mathf.Max(rect(0,-.05f,.60f,.76f,.11f),rect(0,.68f,.30f,.16f,.06f));
                }
                else
                {
                    d=Mathf.Max(Rounded(xx,yy,.53f,.12f,.08f),Mathf.Max(Rounded(xx-.54f,yy,.16f,.56f,.08f),Rounded(xx+.54f,yy,.16f,.56f,.08f)));
                    d=Mathf.Max(d,Mathf.Max(Rounded(xx-.82f,yy,.10f,.37f,.07f),Rounded(xx+.82f,yy,.10f,.37f,.07f)));
                }
                Color col=Color.Lerp(C(tint)*.75f,C(tint),Mathf.Clamp01(yy+.5f));col.a=Mathf.Clamp01(d*32+.5f);tex.SetPixel(x,y,col);
            }
            return Save(name,tex,Vector4.zero);
        }
        internal static Sprite Save(string name,Texture2D tex,Vector4 border)
        {
            string path="Assets/Sprites/"+name+".png";tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spriteBorder=border;
            importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
