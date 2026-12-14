using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78UI
    {
        static Color Ink => C(0x192737);
        static Color Paper => C(0xfff8ec);
        static Color Accent => C(0xe63c26);
        static Color GoldColor => C(0xffc849);
        static RectTransform Rect(string name,Transform parent,Vector2 anchor,Vector2 pivot,Vector2 position,Vector2 size)
        {
            var g=new GameObject(name,typeof(RectTransform));var rt=(RectTransform)g.transform;rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=anchor;rt.pivot=pivot;rt.anchoredPosition=position;rt.sizeDelta=size;return rt;
        }
        static RectTransform Stretch(string name,Transform parent,Vector2 min,Vector2 max)
        {
            var rt=Rect(name,parent,Vector2.zero,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=rt.offsetMax=Vector2.zero;return rt;
        }
        static Image ImageOn(RectTransform rt,Sprite sprite,Color color,bool raycast=false,bool sliced=false)
        {
            var image=rt.gameObject.AddComponent<Image>();image.sprite=sprite;image.color=color;image.raycastTarget=raycast;if(sliced&&sprite)image.type=Image.Type.Sliced;return image;
        }
        static Text TextOn(RectTransform rt,string text,int size,Color color,TextAnchor align=TextAnchor.MiddleCenter,bool bold=false)
        {
            var label=rt.gameObject.AddComponent<Text>();label.font=D78Art.UiFont;label.text=text;label.fontSize=size;label.color=color;label.alignment=align;
            label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;label.raycastTarget=false;label.resizeTextForBestFit=true;label.resizeTextMinSize=Mathf.Max(13,size-10);label.resizeTextMaxSize=size;label.horizontalOverflow=HorizontalWrapMode.Wrap;return label;
        }
        static Text Label(string name,Transform parent,Vector2 anchor,Vector2 pivot,Vector2 pos,Vector2 size,string text,int font,Color color,TextAnchor align=TextAnchor.MiddleCenter,bool bold=false)
            =>TextOn(Rect(name,parent,anchor,pivot,pos,size),text,font,color,align,bold);
        static Button MakeButton(string name,Transform parent,Vector2 anchor,Vector2 pivot,Vector2 pos,Vector2 size,string text,out Text label,Color color,bool circle=false)
        {
            var rt=Rect(name,parent,anchor,pivot,pos,size);bool primary=color.r>color.g*1.35f;var image=ImageOn(rt,circle?Circle:primary?D78CommercialArt.RedButton:D78CommercialArt.DarkPanel,circle?color:Color.white,true,!circle);
            var b=rt.gameObject.AddComponent<Button>();b.targetGraphic=image;
            var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(1,.95f,.85f);colors.pressedColor=new Color(.8f,.75f,.7f);colors.selectedColor=Color.white;b.colors=colors;
            var l=Stretch("Label",rt,Vector2.zero,Vector2.one);l.offsetMin=new Vector2(10,4);l.offsetMax=new Vector2(-10,-4);label=TextOn(l,text,circle?28:34,Color.white,TextAnchor.MiddleCenter,true);OutlineLabel(label,2);return b;
        }
        static void OutlineLabel(Text label,float distance=1.5f)
        {
            var outline=label.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.07f,.09f,.12f,.85f);outline.effectDistance=new Vector2(distance,-distance);
        }
        static void IconAt(string name,Transform parent,Vector2 pos,Sprite sprite,Vector2 size)
        {
            var rect=Rect(name,parent,new Vector2(0,1),new Vector2(0,1),pos,size);ImageOn(rect,sprite,Color.white);
        }
        static Slider Health(string name,Transform parent,Vector2 anchor,Vector2 position,Color fill)
        {
            var rt=Rect(name,parent,anchor,new Vector2(.5f,.5f),position,new Vector2(420,20));ImageOn(rt,D78Art.ButtonSprite,Ink,false,true);
            var s=rt.gameObject.AddComponent<Slider>();s.interactable=false;s.minValue=0;s.maxValue=1;s.value=1;
            var area=Stretch("Fill area",rt,Vector2.zero,Vector2.one);area.offsetMin=new Vector2(4,4);area.offsetMax=new Vector2(-4,-4);
            var f=Stretch("Fill",area,Vector2.zero,Vector2.one);ImageOn(f,D78Art.ButtonSprite,fill,false,true);s.fillRect=f;return s;
        }
        static Slider Volume(Transform parent,string name,float y,out Text caption,out Text value)
        {
            var row=Rect(name,parent,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,y),new Vector2(785,96));
            ImageOn(row,Panel,Ink,false,true);
            caption=Label("Caption",row,new Vector2(0,1),new Vector2(0,1),new Vector2(20,-8),new Vector2(500,34),name,27,Paper,TextAnchor.MiddleLeft,true);
            value=Label("Value",row,new Vector2(1,1),new Vector2(1,1),new Vector2(-20,-8),new Vector2(115,34),"",27,Paper,TextAnchor.MiddleRight,true);
            var rt=Rect("Slider",row,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,10),new Vector2(735,35));
            var track=Rect("Track",rt,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(710,12));ImageOn(track,ButtonSprite,C(0x59645f),false,true);
            var fillArea=Stretch("Fill area",track,Vector2.zero,Vector2.one);var fill=Stretch("Fill",fillArea,Vector2.zero,Vector2.one);ImageOn(fill,ButtonSprite,GoldColor,false,true);
            var handleArea=Stretch("Handle area",rt,Vector2.zero,Vector2.one);handleArea.offsetMin=new Vector2(16,0);handleArea.offsetMax=new Vector2(-16,0);
            var handle=Rect("Handle",handleArea,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(36,36));var img=ImageOn(handle,Circle,Paper,true);
            ImageOn(rt,null,new Color(0,0,0,0),true);var s=rt.gameObject.AddComponent<Slider>();s.minValue=0;s.maxValue=1;s.fillRect=fill;s.handleRect=handle;s.targetGraphic=img;return s;
        }
        public static void Build(DistrictGame game)
        {
            var go=new GameObject("District78 Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=10;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var eventSystem=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            var safe=Stretch("Safe area",go.transform,Vector2.zero,Vector2.one);safe.gameObject.AddComponent<DistrictSafeArea>();
            game.finalIcons=D78FinalIcons.Generate();
            var mobile=Stretch("Touch controls",safe,Vector2.zero,Vector2.one);game.mobile=mobile;
            var look=Stretch("Look swipe area",mobile,new Vector2(.36f,.12f),new Vector2(1,.83f));ImageOn(look,null,new Color(0,0,0,0),true);var pad=look.gameObject.AddComponent<DistrictTouch>();pad.cameraPad=true;game.motor.look=pad;
            var stick=Rect("Joystick",mobile,Vector2.zero,Vector2.zero,new Vector2(64,55),new Vector2(240,240));ImageOn(stick,Circle,new Color(.12f,.15f,.15f,.66f),true);
            var knob=Rect("Joystick thumb",stick,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(98,98));ImageOn(knob,Stick,new Color(.92f,.85f,.7f,.85f));
            var input=stick.gameObject.AddComponent<DistrictTouch>();input.knob=knob;game.motor.stick=input;
            var hud=Stretch("HUD",safe,Vector2.zero,Vector2.one);game.hud=hud;
            game.sprintButton=MakeButton("Sprint toggle",mobile,new Vector2(1,0),new Vector2(1,0),new Vector2(-48,192),new Vector2(152,108),"БЕГ",out game.sprintLabel,Ink);
            game.sprintLabel.fontSize=32;game.sprintLabel.resizeTextMaxSize=32;
            var status=Rect("Player card",hud,new Vector2(0,1),new Vector2(0,1),new Vector2(28,-26),new Vector2(530,205));ImageOn(status,D78CommercialArt.DarkPanel,Color.white,false,true);
            var emblem=Rect("District badge",status,new Vector2(0,1),new Vector2(0,1),new Vector2(16,-15),new Vector2(84,84));ImageOn(emblem,D78CommercialArt.Badge,Color.white);
            game.levelBadge=Label("Level",emblem,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(70,70),"1",40,Ink,TextAnchor.MiddleCenter,true);
            game.stats=Label("Player statistics",status,new Vector2(0,1),new Vector2(0,1),new Vector2(116,-13),new Vector2(388,44),"",40,Color.white,TextAnchor.MiddleLeft,true);
            game.powerStats=Label("Power and stamina",status,new Vector2(0,1),new Vector2(0,1),new Vector2(149,-64),new Vector2(355,30),"",25,Color.white,TextAnchor.MiddleLeft,true);
            game.reputationStats=Label("Reputation",status,new Vector2(0,1),new Vector2(0,1),new Vector2(52,-111),new Vector2(204,30),"",24,Color.white,TextAnchor.MiddleLeft,true);
            game.energyStats=Label("Energy",status,new Vector2(1,1),new Vector2(1,1),new Vector2(-18,-111),new Vector2(235,30),"",24,Color.white,TextAnchor.MiddleRight,true);
            game.speedLabel=Label("Speed statistic",status,new Vector2(0,1),new Vector2(0,1),new Vector2(52,-144),new Vector2(445,30),"",24,GoldColor,TextAnchor.MiddleLeft,true);OutlineLabel(game.speedLabel);
            var energy=Rect("Energy track",status,new Vector2(0,0),new Vector2(0,0),new Vector2(20,15),new Vector2(490,12));ImageOn(energy,null,C(0x445363));
            game.energyFill=Stretch("Energy fill",energy,Vector2.zero,Vector2.one);ImageOn(game.energyFill,null,C(0x84e34d));
            IconAt("Dumbbell",status,new Vector2(113,-62),D78CommercialArt.Dumbbell,new Vector2(30,30));
            IconAt("Reputation star",status,new Vector2(19,-109),D78CommercialArt.Star,new Vector2(28,28));
            IconAt("Energy bolt",status,new Vector2(272,-111),D78CommercialArt.Bolt,new Vector2(26,28));
            OutlineLabel(game.stats);OutlineLabel(game.powerStats);OutlineLabel(game.reputationStats);OutlineLabel(game.energyStats);
            var quest=Rect("Objective card",hud,new Vector2(1,1),new Vector2(1,1),new Vector2(-28,-26),new Vector2(530,120));ImageOn(quest,D78CommercialArt.CreamPanel,Color.white,false,true);
            game.questHeading=Label("Objective heading",quest,new Vector2(0,1),new Vector2(0,1),new Vector2(64,-10),new Vector2(440,38),"ЗАДАНИЕ",29,Accent,TextAnchor.MiddleLeft,true);
            IconAt("Quest star",quest,new Vector2(26,-15),D78CommercialArt.RedStar,new Vector2(30,30));
            var questStripe=Rect("Quest accent",quest,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(4,0),new Vector2(5,76));ImageOn(questStripe,null,Accent);
            game.objective=Label("Current objective",quest,new Vector2(0,0),Vector2.zero,new Vector2(24,12),new Vector2(475,58),"",30,Ink,TextAnchor.MiddleLeft,true);
            var promptPlate=Rect("Interaction banner",hud,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,68),new Vector2(570,82));
            ImageOn(promptPlate,D78CommercialArt.DarkPanel,Color.white,false,true);game.promptPlate=promptPlate.gameObject;
            game.prompt=Label("Context prompt",promptPlate,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(530,72),"",32,Color.white,TextAnchor.MiddleCenter,true);
            var direction=Rect("Objective direction",hud,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-29),new Vector2(380,68));game.objectivePointer=direction;ImageOn(direction,D78CommercialArt.DarkPanel,Color.white,false,true);
            // Rotate the centered sprite rather than a left-pivoted font glyph.
            var arrow=Rect("Direction arrow",direction,new Vector2(0,.5f),new Vector2(.5f,.5f),new Vector2(38,0),new Vector2(30,30));
            ImageOn(arrow,D78CommercialArt.CompassArrow,Color.white);game.objectiveArrow=arrow;
            arrow.sizeDelta=new Vector2(42,42);
            game.compassText=Label("Direction hint",direction,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(62,0),new Vector2(26,42),"",25,GoldColor,TextAnchor.MiddleCenter,true);
            game.objectiveDistance=Label("Target distance",direction,new Vector2(1,.5f),new Vector2(1,.5f),new Vector2(-14,0),new Vector2(276,54),"",27,Color.white,TextAnchor.MiddleCenter,true);
            arrow.gameObject.SetActive(false);game.compassText.gameObject.SetActive(false);
            direction.gameObject.SetActive(false);
            var shadow=game.prompt.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(0,0,0,.8f);shadow.effectDistance=new Vector2(2,-3);
            game.toast=Label("Toast",hud,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-195),new Vector2(1000,70),"",34,GoldColor,TextAnchor.MiddleCenter,true);
            game.toast.gameObject.AddComponent<Shadow>().effectColor=Color.black;
            game.interact=MakeButton("Interact",hud,new Vector2(1,0),new Vector2(1,0),new Vector2(-42,52),new Vector2(320,120),"ДЕЙСТВИЕ",out game.interactLabel,Accent);
            game.menuButton=MakeButton("Menu",hud,new Vector2(1,1),new Vector2(1,1),new Vector2(-28,-160),new Vector2(210,68),"МЕНЮ",out game.menuLabel,Ink);
            var journal=MakeButton("Journal",hud,new Vector2(1,1),new Vector2(1,1),new Vector2(-250,-160),new Vector2(250,68),"ЗАДАНИЯ",out game.journalLabel,Ink);game.journalButton=journal;
            game.mapButton=MakeButton("District map",hud,new Vector2(0,1),new Vector2(0,1),new Vector2(28,-260),new Vector2(235,68),"РАЙОН",out game.mapLabel,Ink);
            game.collectionButton=MakeButton("Album",hud,new Vector2(0,1),new Vector2(0,1),new Vector2(28,-338),new Vector2(300,68),"КОЛЛЕКЦИЯ",out game.collectionLabel,Ink);
            game.tycoonLabel=Label("Club income",hud,new Vector2(0,1),new Vector2(0,1),new Vector2(28,-216),new Vector2(330,45),"",28,GoldColor,TextAnchor.MiddleLeft,true);OutlineLabel(game.tycoonLabel,2);
            game.dominoDot=Circle;game.dominoTileSprite=D78CommercialArt.CreamPanel;
            game.interactLabel.fontSize=42;game.interactLabel.resizeTextMaxSize=42;
            var combat=Stretch("Combat controls",safe,Vector2.zero,Vector2.one);game.combatControls=combat;
            game.attackButton=MakeButton("Punch",combat,new Vector2(1,0),new Vector2(1,0),new Vector2(-45,65),new Vector2(160,160),"УДАР",out game.attackLabel,Accent,true);
            game.guardButton=MakeButton("Block",combat,new Vector2(1,0),new Vector2(1,0),new Vector2(-225,48),new Vector2(140,140),"БЛОК",out game.guardLabel,Ink,true);
            game.dodgeButton=MakeButton("Dodge",combat,new Vector2(1,0),new Vector2(1,0),new Vector2(-65,238),new Vector2(135,135),"УХОД",out game.dodgeLabel,Ink,true);
            game.fightStats=Label("Fight text",combat,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-245),new Vector2(680,60),"",35,Paper,TextAnchor.MiddleCenter,true);
            game.playerHp=Health("Player HP",combat,new Vector2(.5f,1),new Vector2(-240,-215),C(0x78a46c));game.enemyHp=Health("Rival HP",combat,new Vector2(.5f,1),new Vector2(240,-215),Accent);
            var modal=Stretch("Modal",safe,Vector2.zero,Vector2.one);game.modalBackdrop=ImageOn(modal,null,new Color(.05f,.09f,.10f,.78f),true);game.modal=modal;
            var brand=Rect("Menu identity",modal,new Vector2(.76f,.5f),new Vector2(.5f,.5f),new Vector2(0,75),new Vector2(500,500));game.menuBrand=brand;
            var plate=Rect("Logo plate",brand,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0,20),new Vector2(340,300));ImageOn(plate,D78CommercialArt.RedButton,Color.white,false,true);
            var num=Label("Hero number",plate,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0,-12),new Vector2(300,205),"78",180,Paper,TextAnchor.MiddleCenter,true);
            Label("District wordmark",plate,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-20),new Vector2(290,52),"DISTRICT",43,Paper,TextAnchor.MiddleCenter,true);
            var line=Rect("Logo line",plate,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,25),new Vector2(235,6));ImageOn(line,null,GoldColor);
            game.brandCaption=Label("Brand caption",brand,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,22),new Vector2(475,55),"ДВОР • 1978 • СПОРТ",30,Paper,TextAnchor.MiddleCenter,true);game.brandCaption.gameObject.AddComponent<Shadow>().effectColor=Ink;
            brand.gameObject.SetActive(false);
            var card=Rect("Paper modal",modal,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(950,820));game.cardBackground=ImageOn(card,D78CommercialArt.CreamPanel,Color.white,true,true);game.darkCardSprite=D78CommercialArt.DarkPanel;game.lightCardSprite=D78CommercialArt.CreamPanel;game.modalCard=card;
            var stripe=Rect("Header accent",card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-14),new Vector2(860,10));ImageOn(stripe,D78Art.ButtonSprite,Accent,false,true);
            game.modalHeader=Label("Brand",card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-25),new Vector2(700,32),"DISTRICT  /  1978",22,Accent,TextAnchor.MiddleCenter,true).gameObject;
            game.title=Label("Window title",card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-83),new Vector2(845,96),"",76,Ink,TextAnchor.MiddleCenter,true);
            game.description=Label("Description",card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-183),new Vector2(800,180),"",32,Ink);
            game.options=new Button[5];game.optionLabels=new Text[5];game.optionIcons=new Image[5];game.activityIcons=D78CommercialArt.Activities;
            for(int i=0;i<5;i++)
            {
                game.options[i]=MakeButton("Choice "+(i+1),card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-380-i*75),new Vector2(785,66),"",out game.optionLabels[i],i==0?Accent:Ink);
                var icon=Rect("Choice icon",game.options[i].transform,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(16,0),new Vector2(45,45));game.optionIcons[i]=ImageOn(icon,null,Color.white);icon.gameObject.SetActive(false);
            }
            var settings=Rect("Audio settings",card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-305),new Vector2(800,205));game.settingsPanel=settings;
            game.musicSlider=Volume(settings,"Music",0,out game.musicCaption,out game.musicValue);game.sfxSlider=Volume(settings,"Effects",-100,out game.sfxCaption,out game.sfxValue);settings.gameObject.SetActive(false);
            game.aimBar=Rect("Timing minigame",card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-268),new Vector2(760,84));
            var track=Rect("Track",game.aimBar,new Vector2(.5f,0),new Vector2(.5f,0),Vector2.zero,new Vector2(740,34));ImageOn(track,D78Art.ButtonSprite,Accent,false,true);
            game.greenZone=Stretch("Green zone",track,new Vector2(.38f,0),new Vector2(.62f,1));ImageOn(game.greenZone,D78Art.ButtonSprite,C(0x78a46c),false,true);
            game.marker=Rect("Pointer",track,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(40,70));ImageOn(game.marker,Mark,Ink);
            game.timingText=Label("Set count",game.aimBar,new Vector2(.5f,1),new Vector2(.5f,1),Vector2.zero,new Vector2(740,42),"",28,Ink,TextAnchor.MiddleCenter,true);
            D78FinalIcons.Hud(game,hud);
            game.aimBar.gameObject.SetActive(false);modal.gameObject.SetActive(false);combat.gameObject.SetActive(false);
            Label("Revision",safe,new Vector2(0,0),new Vector2(0,0),new Vector2(24,14),new Vector2(200,24),"DISTRICT 78  /  1978",16,Paper,TextAnchor.MiddleLeft,true).gameObject.AddComponent<Shadow>().effectColor=Ink;
            // Notification layer above modal dialogs, without blocking clicks.
            game.toast.transform.SetParent(safe,false);game.toast.transform.SetAsLastSibling();OutlineLabel(game.toast,2);
            var fx=Label("Training reward",safe,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(620,86),"",56,GoldColor,TextAnchor.MiddleCenter,true);OutlineLabel(fx,3);
            game.rewardFlash=fx.gameObject.AddComponent<DistrictRewardFlash>();fx.gameObject.SetActive(false);
        }
    }
}
