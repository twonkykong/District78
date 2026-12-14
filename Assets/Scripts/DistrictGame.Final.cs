using System;
using UnityEngine;
using UnityEngine.UI;
namespace District78
{
    public sealed partial class DistrictGame
    {
        public DistrictFinalFeatures finalFeatures;
        public Sprite[] finalIcons;
        public RectTransform radarRoot;
        public Image[] radarBlips;
        public Image goalIcon,interactionIcon;
        public RectTransform albumGrid;
        float radarAt,dayAt;
        int dailySlot=-1;
        string Day()=>DateTime.UtcNow.ToString("yyyy-MM-dd");
        DistrictResident[] chatResidents;
        DistrictResident nearResident;
        float nextResidentCheck;
        void InitializeFinalFeatures(){chatResidents=FindObjectsOfType<DistrictResident>();RefreshDailyCache();}
        void FindNearbyResident()
        {
            if(nearest||motor.riding){nearResident=null;nextResidentCheck=0;return;}
            if(Time.time<nextResidentCheck)return;nextResidentCheck=Time.time+.2f;nearResident=null;float best=2.6f*2.6f;
            if(chatResidents==null)return;
            foreach(var resident in chatResidents){if(!resident||!resident.isActiveAndEnabled)continue;float d=(resident.transform.position-motor.transform.position).sqrMagnitude;if(d<best&&ClearInteraction(resident.transform.position)){best=d;nearResident=resident;}}
        }
        void ChatResident(){if(!nearResident)return;audioBus.At(DistrictAudio.Sound.Dialogue,nearResident.transform.position,.65f);Window(L("ЖИТЕЛЬ РАЙОНА","NEIGHBOR"),ResidentLine(0),(L("УЙТИ","LEAVE"),World));}
        void RefreshDailyCache()
        {
            if(!finalFeatures||finalFeatures.caches==null||finalFeatures.caches.Length==0)return;
            dailySlot=(int)(DateTime.UtcNow.Date.Ticks/TimeSpan.TicksPerDay%finalFeatures.caches.Length);
            for(int i=0;i<finalFeatures.caches.Length;i++)if(finalFeatures.caches[i])finalFeatures.caches[i].gameObject.SetActive(i==dailySlot&&save.cacheDate!=Day());
        }
        int NextStreak()
        {
            if(save.dailyDate==Day())return Mathf.Clamp(save.dailyStreak,1,7);
            return save.dailyDate==DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd")?Mathf.Min(7,Mathf.Max(1,save.dailyStreak)+1):1;
        }
        int DailyAmount()=>75+(NextStreak()-1)*25;
        void DailyRewards()
        {
            bool claimed=save.dailyDate==Day();
            Window(L("НАГРАДЫ ДНЯ","DAILY REWARDS"),L("Серия: ","Streak: ")+NextStreak()+"/7 · "+DailyAmount()+" ₽\n"+L("Тайник меняет место каждый день. Найди его и получи ещё 200 ₽.","The cache moves every day. Find it for another 200 RUB."),
                (claimed?L("ПОЛУЧЕНО","CLAIMED"):L("ЗАБРАТЬ ","CLAIM ")+DailyAmount()+" ₽",()=>{if(save.dailyDate!=Day()){int amount=DailyAmount();save.dailyStreak=NextStreak();save.dailyDate=Day();save.money+=amount;save.Store();audioBus.UI(DistrictAudio.Sound.Reward);}DailyRewards();}),
                (save.cacheDate==Day()?L("ТАЙНИК НАЙДЕН","CACHE FOUND"):L("НАЙТИ ТАЙНИК","FIND CACHE"),()=>{RefreshDailyCache();if(save.cacheDate!=Day()&&dailySlot>=0){mapWaypoint=finalFeatures.caches[dailySlot];World();}}),
                (L("НАЗАД","BACK"),World));
        }
        void TickFinalFeatures()
        {
            if(Time.unscaledTime>=dayAt){dayAt=Time.unscaledTime+15;RefreshDailyCache();}
        }
        bool InteractFinal(DistrictSpot spot)
        {
            switch(spot.kind)
            {
                case SpotKind.Bicycle:
                    Window(L("ВЕЛОСИПЕД","BICYCLE"),save.bikeOwned?L("Садись и езжай. Нажми действие, чтобы слезть.","Ride with the usual controls. Press interact to dismount."):L("Купи велосипед за 350 ₽ и быстрее перемещайся по району.","Buy a bicycle for 350 RUB and travel faster."),
                    (save.bikeOwned?L("ПОЕХАЛИ","RIDE"):L("КУПИТЬ · 350 ₽","BUY · 350 RUB"),()=>{if(!save.bikeOwned){if(!Spend(350))return;save.bikeOwned=true;save.Store();}MountBike();}),(L("НАЗАД","BACK"),World));return true;
                case SpotKind.Entrance:
                    World();motor.Teleport(finalFeatures.entranceInside.position);audioBus.At(DistrictAudio.Sound.Door,motor.transform.position);return true;
                case SpotKind.EntranceExit:
                    World();motor.Teleport(finalFeatures.entranceOutside.position);audioBus.At(DistrictAudio.Sound.Door,motor.transform.position);return true;
                case SpotKind.Mailboxes:
                    Window(L("ПОЧТОВЫЕ ЯЩИКИ","MAILBOXES"),save.entranceParcel?L("Ты уже передал письмо. Соседи благодарны.","You delivered the letter. The neighbors thank you."):L("На ящике записка: «Передайте письмо соседке». Поможешь?","A note asks you to leave a letter for a neighbor. Help?"),
                    (save.entranceParcel?L("ГОТОВО","DONE"):L("ПЕРЕДАТЬ ПИСЬМО","DELIVER LETTER"),()=>{if(!save.entranceParcel){save.entranceParcel=true;Result(85,55,8,L("ПИСЬМО ДОСТАВЛЕНО","LETTER DELIVERED"),false);}else World();}),(L("НАЗАД","BACK"),World));return true;
                case SpotKind.DailyCache:
                    if(save.cacheDate!=Day()){save.cacheDate=Day();save.money+=200;save.xp+=35;save.Store();RefreshDailyCache();mapWaypoint=null;audioBus.UI(DistrictAudio.Sound.Found);Notify(L("Тайник! +200 ₽","Cache! +200 RUB"));}return true;
                default:return false;
            }
        }
        void MountBike()
        {
            if(!finalFeatures||!finalFeatures.bikeModel)return;
            World();motor.bikeModel=finalFeatures.bikeModel;motor.bikeFront=finalFeatures.frontWheel;motor.bikeBack=finalFeatures.backWheel;motor.bikeCrank=finalFeatures.crank;
            motor.bikeModel.SetParent(null,true);motor.bikeModel.SetPositionAndRotation(motor.transform.position,motor.transform.rotation);
            finalFeatures.bicycle.gameObject.SetActive(false);motor.riding=motor.actor.riding=true;motor.actor.CancelGesture();motor.actor.Animate(0);ApplyControls();
        }
        void DismountBike()
        {
            if(!motor.riding)return;motor.riding=motor.actor.riding=false;motor.actor.CancelGesture();motor.actor.Animate(0);
            var spot=finalFeatures.bicycle;
            Vector3 p=motor.transform.position+motor.transform.right*.85f;
            if(UnityEngine.AI.NavMesh.SamplePosition(p,out UnityEngine.AI.NavMeshHit hit,.85f,UnityEngine.AI.NavMesh.AllAreas))p=hit.position;
            else p=motor.transform.position;
            spot.transform.position=p;
            spot.gameObject.SetActive(true);motor.bikeModel.SetParent(spot.transform,false);motor.bikeModel.localPosition=Vector3.zero;motor.bikeModel.localRotation=Quaternion.identity;
            ApplyControls();
        }
        int ChoiceSymbol(string s)
        {
            if(s.Contains("НАЗАД")||s.Contains("ВЫЙТИ")||s.Contains("BACK")||s.Contains("EXIT")||s.Contains("LEAVE"))return 27;
            if(s.Contains("ВЕЛО")||s.Contains("BIKE")||s.Contains("RIDE"))return 24;
            if(s.Contains("ТАЙНИК")||s.Contains("CACHE")||s.Contains("НАГРАД")||s.Contains("REWARD")||s.Contains("GIFT")||s.Contains("ПОДАР"))return 25;
            if(s.Contains("ПАМЯТ")||s.Contains("MEMORY"))return 30;
            if(s.Contains("ДОМИНО")||s.Contains("DOMINO"))return 31;
            if(s.Contains("ПОЧТ")||s.Contains("POST")||s.Contains("LETTER"))return 13;
            if(s.Contains("КОЛЛЕКЦ")||s.Contains("ALBUM"))return 20;
            if(s.Contains("НАСТРОЙ")||s.Contains("SETTINGS"))return 28;
            if(s.Contains("РЕКЛАМ")||s.Contains("AD"))return 29;
            for(int i=0;i<FurnitureRu.Length;i++)if(s.Contains(FurnitureRu[i].ToUpperInvariant())||s.Contains(FurnitureEn[i].ToUpperInvariant()))return 32+i;
            if(s.Contains("КУПИТ")||s.Contains("BUY"))return 26;
            return 23;
        }
        int SpotSymbol(DistrictSpot s)
        {
            if(!s)return 23;
            switch(s.kind)
            {
                case SpotKind.AlbumItem:return Mathf.Clamp(s.contentId,0,19);
                case SpotKind.DailyCache:return 25;
                case SpotKind.Bicycle:return 24;
                case SpotKind.Quest:case SpotKind.Trainer:case SpotKind.Crew:return 21;
                case SpotKind.Home:case SpotKind.ApartmentEntry:case SpotKind.Entrance:case SpotKind.EntranceExit:case SpotKind.Furniture:return 22;
                case SpotKind.Courier:case SpotKind.Mailboxes:return 13;
                case SpotKind.Memory:case SpotKind.Reaction:return 30;
                case SpotKind.Domino:return 31;
                case SpotKind.Shop:case SpotKind.Market:case SpotKind.ClubCashier:return 26;
                case SpotKind.Bench:case SpotKind.HomeRest:return 32;
                case SpotKind.Job:case SpotKind.Contract:return 20;
                default:return 23;
            }
        }
        readonly DistrictSpot[] radarNearest=new DistrictSpot[12];
        readonly float[] radarDistances=new float[12];
        void UpdateRadar(DistrictSpot goal)
        {
            if(finalIcons==null||finalIcons.Length<56)return;
            if(goalIcon){goalIcon.gameObject.SetActive(goal);if(goal)goalIcon.sprite=finalIcons[SpotSymbol(goal)];}
            if(interactionIcon){interactionIcon.gameObject.SetActive(nearest||motor.riding||nearResident);interactionIcon.sprite=finalIcons[motor.riding?24:nearResident&&!nearest?21:SpotSymbol(nearest)];}
            if(!radarRoot||radarBlips==null||Time.unscaledTime<radarAt)return;radarAt=Time.unscaledTime+.2f;
            for(int i=0;i<radarNearest.Length;i++){radarNearest[i]=null;radarDistances[i]=1600;}
            Vector3 p=motor.transform.position;
            foreach(var s in spots)
            {
                if(!s||!s.gameObject.activeInHierarchy||s.requiredStory>save.story||s==goal||s.kind==SpotKind.Checkpoint||Mathf.Abs(s.transform.position.y-p.y)>3)continue;
                float d=(s.transform.position-p).sqrMagnitude;if(s.kind==SpotKind.AlbumItem&&d>169)continue;
                for(int j=0;j<radarNearest.Length;j++)if(d<radarDistances[j]){for(int k=radarNearest.Length-1;k>j;k--){radarNearest[k]=radarNearest[k-1];radarDistances[k]=radarDistances[k-1];}radarNearest[j]=s;radarDistances[j]=d;break;}
            }
            Vector3 forward=motor.view.transform.forward;forward.y=0;forward.Normalize();Vector3 right=Vector3.Cross(Vector3.up,forward);
            for(int i=0;i<radarBlips.Length;i++)
            {
                var s=i==0?goal:radarNearest[i-1];var image=radarBlips[i];image.gameObject.SetActive(s);if(!s)continue;
                Vector3 d=s.transform.position-p;Vector2 point=Vector2.ClampMagnitude(new Vector2(Vector3.Dot(d,right),Vector3.Dot(d,forward))*1.85f,78);
                image.rectTransform.anchoredPosition=point;image.sprite=finalIcons[SpotSymbol(s)];image.color=i==0?Color.white:new Color(1,1,1,.75f);
            }
        }
        void HideAlbumGrid(){if(albumGrid)albumGrid.gameObject.SetActive(false);}
        void ShowAlbumGrid()
        {
            Window(L("КОЛЛЕКЦИЯ","COLLECTION")+" "+CollectionCount()+"/20","",
                (L("НАГРАДЫ НАБОРОВ","SET REWARDS"),AlbumRewardsMenu),(L("НАЗАД","BACK"),World));
            modalCard.sizeDelta=new Vector2(950,820);description.gameObject.SetActive(false);
            for(int i=0;i<2;i++){var r=(RectTransform)options[i].transform;r.sizeDelta=new Vector2(390,66);r.anchoredPosition=new Vector2(i==0?-205:205,-735);}
            if(!albumGrid)albumGrid=DominoRect("Album icon grid",modalCard,new Vector2(0,-195),new Vector2(800,510));
            albumGrid.gameObject.SetActive(true);foreach(Transform child in albumGrid){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            for(int i=0;i<Items;i++)
            {
                int id=i;bool found=(save.albumMask&(1<<i))!=0;
                var cell=DominoRect("Album "+i,albumGrid,new Vector2(-310+(i%5)*155,-(i/5)*125),new Vector2(143,115));
                var bg=cell.gameObject.AddComponent<Image>();bg.sprite=dominoTileSprite;bg.type=Image.Type.Sliced;bg.color=found?new Color(.83f,1,.73f):new Color(.73f,.75f,.78f);
                var art=DominoRect("Item icon",cell,new Vector2(0,-6),new Vector2(83,83)).gameObject.AddComponent<Image>();art.sprite=finalIcons[i];art.color=found?Color.white:new Color(.15f,.19f,.24f,.50f);art.raycastTarget=false;
                DominoText(cell,found?"✓":"?",new Vector2(0,-83),new Vector2(120,30),24,new Color(.18f,.24f,.31f));
                var button=cell.gameObject.AddComponent<Button>();button.targetGraphic=bg;button.onClick.AddListener(()=>AlbumDetails(id));
            }
        }
        void AlbumDetails(int id)
        {
            bool found=(save.albumMask&(1<<id))!=0;
            Window(found?L(AlbumRu[id],AlbumEn[id]):L("НЕ НАЙДЕНО","UNDISCOVERED"),L(GroupRu[id/5],GroupEn[id/5])+" · "+(id%5+1)+"/5",(L("НАЗАД","BACK"),Album));
            if(optionIcons!=null&&optionIcons[0]){optionIcons[0].sprite=finalIcons[id];optionIcons[0].gameObject.SetActive(true);}
        }
        void AlbumRewardsMenu()
        {
            var actions=new (string,Action)[5];
            for(int i=0;i<4;i++){int g=i;int n=0;for(int j=0;j<5;j++)if((save.albumMask&(1<<(g*5+j)))!=0)n++;actions[i]=(L(GroupRu[g],GroupEn[g])+" "+n+"/5",()=>AlbumGroup(g));}actions[4]=(L("НАЗАД","BACK"),Album);
            Window(L("НАГРАДЫ НАБОРОВ","SET REWARDS"),L("Собери пять предметов каждого набора.","Find five items in each set."),actions);
        }
        string ResidentLine(int npc)
        {
            string[] ru={"Говорят, в парке есть беговая дорожка.","Вечером здесь особенно уютно.","Соседи опять обсуждают спортивный кубок.","Слышал, в районе спрятаны редкие значки.","Загляни на рынок, там всегда есть что посмотреть.","Уважение важнее громких слов.","На велосипеде весь район как на ладони.","Хороший зал начинается с порядка."};
            string[] eng={"There is a running machine in the park.","The yard is especially cozy in the evening.","The neighbors are talking about the sports cup.","Rare badges are hidden around the district.","Visit the market; there is always something to see.","Respect matters more than loud words.","A bicycle makes the district feel smaller.","A good gym starts with keeping it tidy."};
            int i=UnityEngine.Random.Range(0,ru.Length);return L(ru[i],eng[i]);
        }
    }
}
