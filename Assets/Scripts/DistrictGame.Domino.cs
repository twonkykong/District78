using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace District78
{
    public sealed partial class DistrictGame
    {
        public Sprite dominoDot,dominoTileSprite;
        struct Tile
        {
            public int a,b;public Tile(int x,int y){a=x;b=y;}
            public int Sum=>a+b;
            public bool Fits(int n)=>a==n||b==n;
            public Tile Flip()=>new Tile(b,a);
        }
        readonly List<Tile> dominoStock=new List<Tile>(),dominoHand=new List<Tile>(),dominoBot=new List<Tile>(),dominoChain=new List<Tile>();
        RectTransform dominoPanel;int dominoSelected=-1,dominoPage,dominoPasses;
        int LeftEnd=>dominoChain.Count==0?-1:dominoChain[0].a;
        int RightEnd=>dominoChain.Count==0?-1:dominoChain[dominoChain.Count-1].b;
        void StartRealDomino()
        {
            dominoStock.Clear();dominoHand.Clear();dominoBot.Clear();dominoChain.Clear();dominoSelected=-1;dominoPage=dominoPasses=0;
            for(int a=0;a<=6;a++)for(int b=a;b<=6;b++)dominoStock.Add(new Tile(a,b));
            for(int i=dominoStock.Count-1;i>0;i--){int j=UnityEngine.Random.Range(0,i+1);Tile t=dominoStock[i];dominoStock[i]=dominoStock[j];dominoStock[j]=t;}
            for(int i=0;i<7;i++){DrawTile(dominoHand);DrawTile(dominoBot);}
            ShowDomino();
        }
        void DrawTile(List<Tile> hand){if(dominoStock.Count==0)return;int n=dominoStock.Count-1;hand.Add(dominoStock[n]);dominoStock.RemoveAt(n);}
        bool CanPlay(Tile t)=>dominoChain.Count==0||t.Fits(LeftEnd)||t.Fits(RightEnd);
        bool AnyPlay(List<Tile> list){foreach(var t in list)if(CanPlay(t))return true;return false;}
        bool PlaceTile(Tile t,bool left)
        {
            if(dominoChain.Count==0){dominoChain.Add(t);return true;}
            if(left){if(!t.Fits(LeftEnd))return false;if(t.b!=LeftEnd)t=t.Flip();dominoChain.Insert(0,t);}
            else{if(!t.Fits(RightEnd))return false;if(t.a!=RightEnd)t=t.Flip();dominoChain.Add(t);}
            return true;
        }
        void DominoMove(bool left)
        {
            if(tableGame!=TableGame.Domino||dominoSelected<0||dominoSelected>=dominoHand.Count)return;
            if(!PlaceTile(dominoHand[dominoSelected],left)){Notify(L("Не подходит к этому краю","Does not fit this end"));return;}
            dominoHand.RemoveAt(dominoSelected);dominoSelected=-1;dominoPasses=0;
            audioBus.At(DistrictAudio.Sound.Domino,motor.transform.position);
            if(dominoHand.Count==0){EndTable(true);return;}BotTurn();
        }
        void DominoDrawOrPass()
        {
            if(AnyPlay(dominoHand)){Notify(L("У тебя есть ход","You have a move"));return;}
            if(dominoStock.Count>0){DrawTile(dominoHand);dominoPage=(dominoHand.Count-1)/7;dominoSelected=-1;ShowDomino();return;}
            dominoPasses++;if(dominoPasses>=2){BlockedDomino();return;}BotTurn();
        }
        void BotTurn()
        {
            while(!AnyPlay(dominoBot)&&dominoStock.Count>0)DrawTile(dominoBot);
            int best=-1,points=-1;for(int i=0;i<dominoBot.Count;i++)if(CanPlay(dominoBot[i])&&dominoBot[i].Sum>points){best=i;points=dominoBot[i].Sum;}
            if(best<0){dominoPasses++;if(dominoPasses>=2){BlockedDomino();return;}}
            else{Tile t=dominoBot[best];PlaceTile(t,dominoChain.Count==0||t.Fits(LeftEnd));dominoBot.RemoveAt(best);dominoPasses=0;if(dominoBot.Count==0){EndTable(false);return;}}
            dominoSelected=-1;dominoPage=Mathf.Clamp(dominoPage,0,Mathf.Max(0,(dominoHand.Count-1)/7));ShowDomino();
        }
        void BlockedDomino()
        {
            int player=0,bot=0;foreach(var t in dominoHand)player+=t.Sum;foreach(var t in dominoBot)bot+=t.Sum;
            if(player==bot){CancelTableActivity();Window(L("НИЧЬЯ","DRAW"),player+" : "+bot,(L("ЕЩЁ РАЗ","REPLAY"),()=>BeginTable(TableGame.Domino)),(L("ВЫХОД","EXIT"),World));return;}
            EndTable(player<bot);
        }
        void HideDominoBoard(){if(dominoPanel)dominoPanel.gameObject.SetActive(false);}
        RectTransform DominoRect(string name,Transform parent,Vector2 pos,Vector2 size)
        {
            var g=new GameObject(name,typeof(RectTransform));var rt=(RectTransform)g.transform;rt.SetParent(parent,false);rt.anchorMin=rt.anchorMax=new Vector2(.5f,1);rt.pivot=new Vector2(.5f,1);rt.anchoredPosition=pos;rt.sizeDelta=size;return rt;
        }
        Text DominoText(Transform parent,string message,Vector2 pos,Vector2 size,int font,Color col)
        {
            var t=DominoRect("Text",parent,pos,size).gameObject.AddComponent<Text>();t.font=title.font;t.fontStyle=FontStyle.Bold;t.fontSize=font;t.color=col;t.alignment=TextAnchor.MiddleCenter;t.text=message;t.raycastTarget=false;return t;
        }
        void DrawDominoTile(Transform parent,Tile tile,Vector2 pos,Vector2 size,bool interactive,int index=-1)
        {
            var rt=DominoRect("Domino tile",parent,pos,size);var image=rt.gameObject.AddComponent<Image>();image.sprite=dominoTileSprite;image.type=Image.Type.Sliced;image.color=index>=0&&dominoSelected==index?new Color(.55f,1f,.52f):Color.white;image.raycastTarget=interactive;
            var divider=DominoRect("Divider",rt,new Vector2(0,-size.y*.12f),new Vector2(2,size.y*.76f)).gameObject.AddComponent<Image>();divider.color=new Color(.21f,.23f,.23f);divider.raycastTarget=false;
            void Pips(int value,float center)
            {
                int[][] pattern={new int[0],new[]{4},new[]{0,8},new[]{0,4,8},new[]{0,2,6,8},new[]{0,2,4,6,8},new[]{0,2,3,5,6,8}};
                foreach(int v in pattern[value])
                {
                    float d=Mathf.Max(3,size.y*.13f);var dot=DominoRect("Pip",rt,new Vector2(center+(v%3-1)*size.x*.12f,-size.y*.18f-(v/3)*size.y*.25f),new Vector2(d,d)).gameObject.AddComponent<Image>();dot.sprite=dominoDot;dot.color=new Color(.09f,.12f,.16f);dot.raycastTarget=false;
                }
            }
            Pips(tile.a,-size.x*.25f);Pips(tile.b,size.x*.25f);
            if(interactive){var b=rt.gameObject.AddComponent<Button>();b.targetGraphic=image;b.onClick.AddListener(()=>{dominoSelected=index;ShowDomino();});}
        }
        void ShowDomino()
        {
            Window(L("ДОМИНО","DOMINO"),"", (L("← СЛЕВА","← LEFT"),()=>DominoMove(true)),(L("СПРАВА →","RIGHT →"),()=>DominoMove(false)),(dominoStock.Count>0?L("ВЗЯТЬ","DRAW"):L("ПАС","PASS"),DominoDrawOrPass),(L("РУКА ","HAND ")+(dominoPage+1)+"/"+Mathf.Max(1,Mathf.CeilToInt(dominoHand.Count/7f)),()=>{dominoPage=(dominoPage+1)%Mathf.Max(1,Mathf.CeilToInt(dominoHand.Count/7f));ShowDomino();}),(L("ВЫЙТИ","EXIT"),World));
            modalCard.sizeDelta=new Vector2(1080,860);title.rectTransform.anchoredPosition=new Vector2(0,-48);title.rectTransform.sizeDelta=new Vector2(950,80);description.gameObject.SetActive(false);
            for(int i=0;i<5;i++){if(optionIcons!=null&&optionIcons[i])optionIcons[i].gameObject.SetActive(false);optionLabels[i].rectTransform.offsetMin=new Vector2(10,4);var rt=(RectTransform)options[i].transform;rt.pivot=new Vector2(.5f,1);rt.anchorMin=rt.anchorMax=new Vector2(.5f,1);rt.sizeDelta=new Vector2(194,74);rt.anchoredPosition=new Vector2((i-2)*204,-746);}
            options[0].interactable=dominoSelected>=0&&dominoSelected<dominoHand.Count&&(dominoChain.Count==0||dominoHand[dominoSelected].Fits(LeftEnd));
            options[1].interactable=dominoSelected>=0&&dominoSelected<dominoHand.Count&&(dominoChain.Count==0||dominoHand[dominoSelected].Fits(RightEnd));
            options[2].interactable=!AnyPlay(dominoHand);
            if(!dominoPanel)dominoPanel=DominoRect("Domino board",modalCard,new Vector2(0,-145),new Vector2(1020,575));
            dominoPanel.gameObject.SetActive(true);
            foreach(Transform c in dominoPanel){c.gameObject.SetActive(false);Destroy(c.gameObject);}
            DominoText(dominoPanel,L("Соперник: ","Opponent: ")+dominoBot.Count+"  ·  "+L("Базар: ","Stock: ")+dominoStock.Count,new Vector2(0,0),new Vector2(940,52),34,Color.black);
            if(dominoChain.Count==0)DominoText(dominoPanel,L("Положи первую костяшку","Play the first tile"),new Vector2(0,-100),new Vector2(940,70),38,Color.black);
            for(int i=0;i<dominoChain.Count;i++){int row=i/14,col=i%14;DrawDominoTile(dominoPanel,dominoChain[i],new Vector2(-455+col*70,-70-row*67),new Vector2(66,56),false);}
            DominoText(dominoPanel,dominoChain.Count>0?L("Края: ","Ends: ")+LeftEnd+"  ←  →  "+RightEnd:"",new Vector2(0,-216),new Vector2(900,48),30,Color.black);
            DominoText(dominoPanel,L("ТВОИ КОСТЯШКИ","YOUR HAND")+"  ("+dominoHand.Count+")",new Vector2(0,-305),new Vector2(900,48),36,Color.black);
            for(int j=0;j<7&&dominoPage*7+j<dominoHand.Count;j++){int k=dominoPage*7+j;DrawDominoTile(dominoPanel,dominoHand[k],new Vector2(-438+j*146,-375),new Vector2(137,105),true,k);}
            DominoText(dominoPanel,L("Выбери костяшку и сторону цепочки","Choose a tile and an end"),new Vector2(0,-503),new Vector2(900,42),28,Color.black);
        }
    }
}
