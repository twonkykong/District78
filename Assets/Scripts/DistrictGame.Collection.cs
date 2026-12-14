using System;
using UnityEngine;
using UnityEngine.UI;
namespace District78
{
    public sealed partial class DistrictGame
    {
        public Button collectionButton;
        public Text collectionLabel;
        float ropeLandingAt;
        const int Items=20;
        static readonly string[] AlbumRu={"Значок ГТО","Значок клуба","Звезда","Спортивный жетон","Памятная медаль","Модель автобуса","Модель Жигулей","Игрушечный поезд","Юла","Кубик","Марка с ракетой","Марка с мостом","Марка с птицей","Открытка","Билет","Шайба","Теннисный мяч","Свисток","Малый кубок","Скакалка"};
        static readonly string[] AlbumEn={"Fitness badge","Club badge","Star","Sports token","Medal","Toy bus","Toy sedan","Toy train","Spinning top","Toy cube","Rocket stamp","Bridge stamp","Bird stamp","Postcard","Ticket","Puck","Tennis ball","Whistle","Small trophy","Jump rope"};
        static readonly string[] GroupRu={"Значки","Игрушки","Почтовые находки","Спорт"};
        static readonly string[] GroupEn={"Badges","Toys","Postal finds","Sports"};
        static readonly int[] GroupReward={300,450,600,800};
        int CollectionCount(){int n=0;for(int i=0;i<Items;i++)if((save.albumMask&(1<<i))!=0)n++;return n;}
        void InitializeCollection()
        {
            foreach(var s in spots)if(s&&s.kind==SpotKind.AlbumItem)s.gameObject.SetActive((save.albumMask&(1<<s.contentId))==0);
        }
        void TickCollection()
        {
            if(ropeLandingAt>0&&Time.time>=ropeLandingAt){ropeLandingAt=0;if(mode==Mode.Training&&activeSpot&&activeSpot.kind==SpotKind.Rope)audioBus.At(DistrictAudio.Sound.RopeLanding,motor.transform.position,.6f);}
        }
        bool InteractCollection(DistrictSpot spot)
        {
            if(spot.kind!=SpotKind.AlbumItem)return false;
            int id=spot.contentId;if(id<0||id>=Items||(save.albumMask&(1<<id))!=0)return true;
            save.albumMask|=1<<id;save.money+=20;save.xp+=15;save.Store();
            spot.gameObject.SetActive(false);audioBus.UI(DistrictAudio.Sound.Found);
            Notify(L("Найдено: ","Found: ")+L(AlbumRu[id],AlbumEn[id])+" · "+CollectionCount()+"/20");return true;
        }
        void OpenCollection(){if(mode==Mode.World&&!jobSpot&&!raceRunning)Album();}
        void Album()
        {
            var actions=new (string,Action)[5];
            for(int i=0;i<4;i++){int group=i;int n=0;for(int j=0;j<5;j++)if((save.albumMask&(1<<(i*5+j)))!=0)n++;actions[i]=(L(GroupRu[i],GroupEn[i])+"  "+n+"/5",()=>AlbumGroup(group));}
            actions[4]=(L("НАЗАД","BACK"),World);
            Window(L("МОЯ КОЛЛЕКЦИЯ","MY COLLECTION"),L("Найди 20 предметов в разных кварталах. Каждый набор из пяти предметов даёт награду.","Find 20 items around the district. Complete sets of five for rewards.")+"  "+CollectionCount()+"/20",actions);
        }
        void AlbumGroup(int group)
        {
            string body="";int n=0;
            for(int i=0;i<5;i++){int id=group*5+i;bool found=(save.albumMask&(1<<id))!=0;if(found)n++;body+=(found?"✓ ":"? ")+(found?L(AlbumRu[id],AlbumEn[id]):L("Не найдено","Undiscovered"))+"\n";}
            bool claimed=(save.albumRewards&(1<<group))!=0;
            Window(L(GroupRu[group],GroupEn[group])+" "+n+"/5",body,
                (claimed?L("НАГРАДА ПОЛУЧЕНА","CLAIMED"):L("НАГРАДА ","REWARD ")+GroupReward[group]+" ₽",()=>{int mask=31<<(group*5);if((save.albumMask&mask)!=mask||((save.albumRewards&(1<<group))!=0))return;save.albumRewards|=1<<group;save.money+=GroupReward[group];save.Store();audioBus.UI(DistrictAudio.Sound.AlbumComplete);AlbumGroup(group);}),
                (L("НАЗАД","BACK"),Album));
        }
        void ExtrasMenu()
        {
            Window(L("ДОПОЛНИТЕЛЬНО","MORE"),L("Коллекции, статистика и награды.","Collections, stats and rewards."),(L("КОЛЛЕКЦИЯ","ALBUM"),Album),(L("МОНЕТЫ И НАГРАДЫ","COINS & REWARDS"),CoinMenu),(L("СТАТИСТИКА","STATS"),Statistics),(L("НАЗАД","BACK"),Menu));
        }
        void CoinMenu()
        {
            int wait=AdCoinWait();
            Window(L("МОНЕТЫ","COINS"),L("Смотри рекламу добровольно и получай 150 ₽. Покупки не нужны для прохождения.","Watch an optional ad for 150 RUB. No purchases are needed to play.")+"\n"+save.money+" ₽",
                (wait>0?L("СЛЕДУЮЩАЯ НАГРАДА: ","NEXT REWARD: ")+wait+" s":L("▶ +150 ₽ · РЕКЛАМА","▶ +150 RUB · AD"),()=>{if(AdCoinWait()>0){CoinMenu();return;}ads.Rewarded(ok=>{if(ok){save.money+=150;save.lastCoinAd=DateTime.UtcNow.Ticks;save.Store();audioBus.UI(DistrictAudio.Sound.Reward);}CoinMenu();});}),
                (L("НАЗАД","BACK"),World));
        }
        int AdCoinWait(){if(save.lastCoinAd<=0)return 0;return Mathf.Clamp(Mathf.CeilToInt(90-(float)((DateTime.UtcNow.Ticks-save.lastCoinAd)/(double)TimeSpan.TicksPerSecond)),0,90);}
    }
}
