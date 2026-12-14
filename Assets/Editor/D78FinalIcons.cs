using UnityEngine;
using UnityEngine.UI;
namespace District78.Editor
{
    internal static class D78FinalIcons
    {
        internal static Sprite[] Generate()
        {
            var icons=new Sprite[58];for(int i=0;i<icons.Length;i++)icons[i]=Draw(i);return icons;
        }
        static Sprite Draw(int id)
        {
            const int size=64;var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
            var pixels=new Color32[size*size];
            Color32 ink=new Color32(31,43,59,255),gold=new Color32(255,195,53,255),red=new Color32(242,80,54,255),blue=new Color32(74,164,235,255),green=new Color32(102,206,113,255),cream=new Color32(255,241,199,255),gray=new Color32(135,157,177,255);
            void Pixel(int x,int y,Color32 c){if(x>=0&&x<size&&y>=0&&y<size)pixels[y*size+x]=c;}
            void Box(int x,int y,int w,int h,Color32 c){for(int a=x;a<x+w;a++)for(int b=y;b<y+h;b++)Pixel(a,b,c);}
            void Disc(int x,int y,int radius,Color32 c){for(int a=x-radius;a<=x+radius;a++)for(int b=y-radius;b<=y+radius;b++)if((a-x)*(a-x)+(b-y)*(b-y)<=radius*radius)Pixel(a,b,c);}
            void Line(int ax,int ay,int bx,int by,int width,Color32 c){int n=Mathf.Max(1,Mathf.Max(Mathf.Abs(bx-ax),Mathf.Abs(by-ay)));for(int j=0;j<=n;j++)Disc(Mathf.RoundToInt(Mathf.Lerp(ax,bx,j/(float)n)),Mathf.RoundToInt(Mathf.Lerp(ay,by,j/(float)n)),width,c);}
            void Tile(int x,int y,int w,int h,Color32 c){Box(x-2,y-2,w+4,h+4,ink);Box(x,y,w,h,c);Box(x+2,y+h-4,w-4,2,cream);}
            void Ring(int x,int y,int r,Color32 c){Disc(x,y,r+2,ink);Disc(x,y,r,c);Disc(x,y,r-5,ink);Disc(x,y,r-7,new Color32(0,0,0,0));}
            void Star(int x,int y,Color32 c){for(int k=0;k<5;k++){float a=k*Mathf.PI*2/5;Line(x,y,x+Mathf.RoundToInt(Mathf.Sin(a)*15),y+Mathf.RoundToInt(Mathf.Cos(a)*15),4,c);}}
            if(id<5){Disc(32,32,25,ink);Disc(32,32,22,id%2==0?gold:red);Disc(32,32,16,id%2==0?red:gold);if(id==4)Tile(25,49,14,9,blue);if(id==2||id==0)Star(32,32,cream);else{Tile(22,25,20,13,cream);Line(20,32,44,32,2,ink);}}
            else if(id<8){Tile(7,20,50,21,id==5?blue:id==6?red:green);Tile(id==7?12:19,41,id==5?38:24,10,cream);for(int x=17;x<55;x+=28){Disc(x,17,9,ink);Disc(x,17,4,gray);}if(id==7)Tile(41,42,7,9,ink);}
            else if(id==8){Disc(32,30,22,ink);Disc(32,30,19,red);Box(12,29,40,5,gold);Line(32,9,32,52,3,cream);}
            else if(id==9){Tile(12,12,40,40,blue);Tile(20,20,24,24,gold);Disc(32,32,6,red);}
            else if(id<15){Tile(8,12,48,40,cream);Box(13,17,38,30,id%2==0?blue:green);if(id==10){Line(23,22,39,42,5,cream);Line(23,22,19,17,3,red);}else if(id==11){Line(17,34,47,34,4,cream);Line(23,20,23,34,3,cream);Line(41,20,41,34,3,cream);}else if(id==12){Line(16,31,31,23,3,cream);Line(31,23,48,36,3,cream);}else{Line(18,37,44,37,2,ink);Line(18,27,40,27,2,ink);}}
            else if(id==15){Disc(32,29,24,ink);Disc(32,35,20,gray);Disc(32,36,16,ink);}
            else if(id==16){Disc(32,32,24,ink);Disc(32,32,21,green);Line(17,48,28,34,2,cream);Line(28,34,25,13,2,cream);Line(47,48,36,34,2,cream);Line(36,34,39,13,2,cream);}
            else if(id==17){Tile(11,23,42,20,gray);Disc(42,33,6,ink);Ring(10,32,7,gold);}
            else if(id==18||id==25){if(id==25){Tile(9,12,46,30,gold);Tile(7,38,50,13,red);Tile(28,24,8,16,cream);}else{Disc(32,41,20,ink);Disc(32,41,17,gold);Line(32,37,32,13,5,gold);Tile(15,9,34,10,red);}}
            else if(id==19){Ring(32,35,20,blue);Line(19,18,11,7,4,red);Line(45,18,53,7,4,red);}
            else if(id==20){Tile(10,8,44,48,blue);for(int j=0;j<3;j++){Disc(19,45-j*13,3,gold);Line(28,45-j*13,46,45-j*13,2,cream);}}
            else if(id==21){Disc(32,32,26,ink);Disc(32,32,23,gold);Box(28,24,8,24,ink);Disc(32,15,4,ink);}
            else if(id==22){Tile(14,9,36,31,cream);Line(7,36,32,55,5,red);Line(32,55,57,36,5,red);Box(27,10,11,20,blue);}
            else if(id==23){Line(12,32,52,32,5,gray);Tile(8,17,11,30,gold);Tile(45,17,11,30,gold);}
            else if(id==24){Ring(14,21,12,gray);Ring(50,21,12,gray);Line(14,21,26,43,3,red);Line(26,43,36,21,3,red);Line(36,21,14,21,3,red);Line(36,21,45,43,3,red);Line(45,43,50,21,3,red);Line(20,43,31,43,3,ink);Line(43,45,51,45,2,ink);}
            else if(id==26){Disc(32,32,25,ink);Disc(32,32,22,gold);Disc(32,32,16,red);Line(28,19,28,44,3,cream);Line(28,43,39,43,3,cream);Line(39,43,39,33,3,cream);Line(28,33,39,33,3,cream);}
            else if(id==27){Line(12,32,46,32,6,ink);Line(13,32,28,47,6,ink);Line(13,32,28,17,6,ink);Line(12,32,46,32,3,cream);Line(13,32,28,47,3,cream);Line(13,32,28,17,3,cream);}
            else if(id==28){Disc(32,32,23,ink);for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Disc(32+Mathf.RoundToInt(Mathf.Cos(a)*21),32+Mathf.RoundToInt(Mathf.Sin(a)*21),6,gray);}Disc(32,32,19,gray);Disc(32,32,9,ink);}
            else if(id==29){Tile(7,15,50,34,red);Line(25,23,25,41,3,cream);Line(25,41,43,32,3,cream);Line(43,32,25,23,3,cream);}
            else if(id==30){Disc(32,32,25,ink);Disc(32,32,21,blue);Disc(23,36,6,red);Disc(41,36,6,gold);Disc(32,20,6,green);}
            else if(id==31){Tile(14,5,36,54,cream);Line(15,32,49,32,2,ink);foreach(int x in new[]{24,40})foreach(int y in new[]{15,25,42,52})Disc(x,y,3,ink);}
            else if(id==56||id==57)
            {
                Disc(32,32,31,ink);Disc(32,32,27,id==56?new Color32(35,153,75,255):gray);Disc(32,32,23,id==56?new Color32(47,183,91,255):new Color32(90,110,132,255));
                if(id==56){Line(18,31,28,21,6,Color.white);Line(28,21,47,44,6,Color.white);}
                else{Line(23,43,32,47,4,Color.white);Line(32,47,42,42,4,Color.white);Line(42,42,40,33,4,Color.white);Line(40,33,32,27,4,Color.white);Disc(32,16,5,Color.white);}
            }
            else
            {
                int n=id-32;
                if(n==0||n==6){Tile(7,15,50,18,blue);Tile(9,33,46,17,n==0?cream:green);Box(7,8,6,9,ink);Box(51,8,6,9,ink);}
                else if(n==1||n==7||n==10||n==12||n==20){Tile(13,7,38,50,n==10?cream:gold);Line(32,9,32,55,2,ink);Disc(27,32,2,ink);Disc(37,32,2,ink);}
                else if(n==2||n==4){Tile(8,15,48,35,gray);Tile(13,20,32,23,n==2?blue:cream);Disc(50,31,3,red);}
                else if(n==3||n==16||n==17||n==22){Tile(9,12,46,40,n==3?red:cream);Line(16,18,48,46,4,blue);Line(16,46,48,18,4,gold);}
                else if(n==5||n==14||n==19){Tile(7,33,50,12,gold);Box(13,8,7,25,ink);Box(44,8,7,25,ink);}
                else if(n==8){Line(32,8,32,38,4,gray);Tile(20,7,24,6,ink);Tile(15,37,34,17,gold);}
                else if(n==9){Disc(32,43,17,gold);Line(32,40,32,16,4,gold);Tile(17,8,30,10,red);}
                else if(n==11||n==13){Tile(9,12,46,38,cream);Disc(22,37,7,ink);Disc(42,37,7,ink);Box(16,20,32,7,gray);}
                else if(n==15){Tile(18,25,28,12,green);Tile(18,37,10,17,green);Box(20,8,6,17,ink);Box(38,8,6,17,ink);}
                else if(n==18||n==23){Line(12,32,52,32,4,gray);Tile(8,17,11,30,gold);Tile(45,17,11,30,gold);}
                else if(n==21){Disc(32,32,24,ink);Disc(32,32,21,cream);Line(32,32,32,47,3,ink);Line(32,32,43,27,3,ink);}
                else Tile(10,10,44,44,blue);
            }
            tex.SetPixels32(pixels);return D78CommercialArt.Save("final_icon_"+id,tex,Vector4.zero);
        }
        internal static void Hud(DistrictGame game,RectTransform hud)
        {
            RectTransform Rect(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size)
            {var g=new GameObject(name,typeof(RectTransform));var r=(RectTransform)g.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=anchor;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
            Image Icon(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size,Sprite sprite)
            {var image=Rect(name,parent,anchor,pos,size).gameObject.AddComponent<Image>();image.sprite=sprite;image.raycastTarget=false;image.preserveAspect=true;return image;}
            game.radarRoot=Rect("Icon radar",hud,new Vector2(1,1),new Vector2(-142,-345),new Vector2(194,194));
            var bg=game.radarRoot.gameObject.AddComponent<Image>();bg.sprite=D78CommercialArt.DarkPanel;bg.type=Image.Type.Sliced;bg.color=new Color(1,1,1,.88f);bg.raycastTarget=false;
            Icon("You",game.radarRoot,new Vector2(.5f,.5f),Vector2.zero,new Vector2(22,27),D78CommercialArt.CompassArrow);
            game.radarBlips=new Image[13];for(int i=0;i<game.radarBlips.Length;i++)game.radarBlips[i]=Icon("Radar marker "+i,game.radarRoot,new Vector2(.5f,.5f),Vector2.zero,new Vector2(i==0?38:26,i==0?38:26),game.finalIcons[21]);
            game.navigationGold=D78Art.Gold;game.navigationEdge=D78Art.Ochre;
            game.goalIcon=Icon("Goal icon",game.objectivePointer,new Vector2(0,.5f),new Vector2(34,0),new Vector2(42,42),game.finalIcons[21]);
            game.objectiveDistance.rectTransform.sizeDelta=new Vector2(306,54);
            game.interactionIcon=Icon("Action icon",game.interact.transform,new Vector2(0,.5f),new Vector2(61,0),new Vector2(62,62),game.finalIcons[23]);
            game.interactLabel.rectTransform.offsetMin=new Vector2(100,4);game.interactLabel.rectTransform.offsetMax=new Vector2(-16,-4);
            Icon("Album icon",game.collectionButton.transform,new Vector2(0,.5f),new Vector2(30,0),new Vector2(42,42),game.finalIcons[20]);game.collectionLabel.rectTransform.offsetMin=new Vector2(48,4);
            Icon("Map icon",game.mapButton.transform,new Vector2(0,.5f),new Vector2(26,0),new Vector2(40,40),game.finalIcons[22]);game.mapLabel.rectTransform.offsetMin=new Vector2(44,4);
            foreach(var spot in game.spots)if(spot&&(spot.kind==SpotKind.AlbumItem||spot.kind==SpotKind.DailyCache||spot.kind==SpotKind.Bicycle||spot.kind==SpotKind.Entrance))
            {
                var marker=spot.transform.Find("World marker");if(!marker)continue;var billboard=marker.GetComponent<DistrictBillboard>();if(billboard){billboard.worldIcon=game.finalIcons[spot.kind==SpotKind.AlbumItem?Mathf.Clamp(spot.contentId,0,19):spot.kind==SpotKind.DailyCache?25:spot.kind==SpotKind.Bicycle?24:22];billboard.showWhenDistant=true;}
            }
            Icon("Journal icon",game.journalButton.transform,new Vector2(0,.5f),new Vector2(26,0),new Vector2(40,40),game.finalIcons[21]);game.journalLabel.rectTransform.offsetMin=new Vector2(44,4);
        }
    }
}
