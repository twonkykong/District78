using System;
using UnityEngine;
using UnityEngine.UI;
namespace District78
{
    public sealed partial class DistrictGame
    {
        public DistrictEmpire empire;
        public Text tycoonLabel,compassText,mapLabel;
        public Button mapButton;
        public Sprite[] activityIcons;
        public Image[] optionIcons;
        DistrictSpot mapWaypoint;
        int lastClothes=-1,lastHair=-1;
        float clubClock,ambientClock,saveClock;
        int soundIndex;
        readonly float[] visitTime=new float[12];
        readonly int[] visitorStation=new int[12];
        static readonly string[] EquipmentRu={"Гантели","Турник","Груша","Скакалка","Штанга","Высокий турник","Тяжёлая груша","Кардио-зона","Тяжёлая штанга","Усиленный турник","Бокс-станция","Прыжковая зона"};
        static readonly string[] EquipmentEn={"Dumbbells","Pull-up bar","Punching bag","Jump rope","Barbell","High pull-up bar","Heavy bag","Cardio zone","Heavy barbell","Reinforced bar","Boxing station","Jump zone"};
        static readonly int[] EquipmentCost={0,180,290,430,620,850,1150,1500,1950,2500,3200,4100};
        static readonly int[] StaffCost={350,900,1750};
        static readonly string[] FurnitureRu={"Кровать","Шкаф","Телевизор","Ковёр","Радиола","Стол","Диван","Книжная полка","Лампа","Спортивные кубки"};
        static readonly string[] FurnitureEn={"Bed","Wardrobe","TV","Rug","Radio","Table","Sofa","Bookshelf","Lamp","Trophies"};
        static readonly int[] FurnitureCost={0,100,250,130,210,160,360,180,90,480};
        static readonly string[] ClothesRu={"Синяя олимпийка","Бирюзовая","Красная","Лиловая","Золотистая"};
        static readonly string[] ClothesEn={"Blue tracksuit","Teal","Red","Lilac","Gold"};
        static readonly string[] HairRu={"Классика","Короткая","Рыжая","Кепка"};
        static readonly string[] HairEn={"Classic","Crop","Ginger","Cap"};
        bool ClubOwned=>save.clubStations>0;
        int ClubPrice=>Mathf.Min(24,7+save.clubTier*2+save.clubMarketing);
        int ClubCapacity=>Mathf.Min(save.clubStations,2+save.clubStaff*3+save.clubMarketing);
        float VisitDuration=>Mathf.Max(13,36-save.clubStaff*5-save.clubMarketing*2);
        void InitializeEmpire()
        {
            if(save.ownedClothes==0)save.ownedClothes=1;if(save.ownedHair==0)save.ownedHair=1;
            save.furnitureMask|=1;save.clubStations=Mathf.Clamp(save.clubStations,0,12);save.clubStaff=Mathf.Clamp(save.clubStaff,0,3);save.clubMarketing=Mathf.Clamp(save.clubMarketing,0,5);save.clubTier=Mathf.Clamp(save.clubTier,0,5);
            if(!save.appearanceMigrated){save.appearanceMigrated=true;if(save.outfit>0){save.ownedClothes|=2;if(save.clothesStyle==0)save.clothesStyle=1;}}
            for(int i=0;i<visitorStation.Length;i++)visitorStation[i]=-1;
            RefreshEmpireVisuals();RefreshAppearance();
        }
        void RefreshAppearance()
        {
            if(!motor||!motor.actor)return;
            if(lastClothes==save.clothesStyle&&lastHair==save.hairStyle)return;
            lastClothes=save.clothesStyle;lastHair=save.hairStyle;motor.actor.ApplyAppearance(lastClothes,lastHair);
        }
        void RefreshEmpireVisuals()
        {
            if(!empire)return;
            for(int i=0;i<empire.furniture.Length;i++)if(empire.furniture[i])empire.furniture[i].SetActive((save.furnitureMask&(1<<i))!=0);
            for(int i=0;i<empire.equipment.Length;i++)if(empire.equipment[i])empire.equipment[i].SetActive(i<save.clubStations);
            for(int i=0;i<empire.staff.Length;i++)if(empire.staff[i])empire.staff[i].SetActive(i<save.clubStaff);
        }
        bool InteractEmpire(DistrictSpot spot)
        {
            switch(spot.kind)
            {
                case SpotKind.ClubOffice:ClubOffice();return true;
                case SpotKind.ClubEquipment:EquipmentMenu();return true;
                case SpotKind.ClubStaff:StaffMenu();return true;
                case SpotKind.ClubCashier:Cashier();return true;
                case SpotKind.ClubAdvertising:Advertising();return true;
                case SpotKind.ApartmentEntry:EnterApartment();return true;
                case SpotKind.ApartmentExit:ExitApartment();return true;
                case SpotKind.Furniture:FurniturePage(0);return true;
                case SpotKind.Wardrobe:StylePage(false,0);return true;
                case SpotKind.Barber:StylePage(true,0);return true;
                case SpotKind.Market:MarketMenu();return true;
                case SpotKind.ParkChallenge:ParkChallenge();return true;
                default:return false;
            }
        }
        void OpenDistrictMap()
        {
            if(mode!=Mode.World||jobSpot||raceRunning)return;
            Window(L("РАЙОН 78","DISTRICT 78"),L("Выбери место — стрелка покажет путь. Спортклуб можно открыть за 150 ₽.","Choose a destination. The compass shows the way. Open the club for 150 RUB."),
            (L("СПОРТКЛУБ","SPORTS CLUB"),()=>RouteTo(SpotKind.ClubOffice)),(L("КВАРТИРА","APARTMENT"),()=>RouteTo(SpotKind.ApartmentEntry)),(L("РЫНОК","MARKET"),()=>RouteTo(SpotKind.Market)),(L("ПАРК","PARK"),()=>RouteTo(SpotKind.ParkChallenge)),(L("НАЗАД","BACK"),World));
        }
        void RouteTo(SpotKind kind){mapWaypoint=FindContent(kind);World();}
        void ApplyChoiceIcon(int i,string value)
        {
            if(optionIcons==null||i>=optionIcons.Length||!optionIcons[i]||activityIcons==null)return;
            string s=value.ToUpperInvariant();int id=-1;
            if(s.Contains("КАСС")||s.Contains("ДЕНЬГ")||s.Contains("CASH")||s.Contains("COLLECT"))id=0;
            else if(s.Contains("КВАРТИР")||s.Contains("МЕБЕЛ")||s.Contains("APARTMENT")||s.Contains("FURNITURE")||s.Contains("ДОМ"))id=1;
            else if(s.Contains("ПЕРСОНАЛ")||s.Contains("НАНЯТ")||s.Contains("STAFF")||s.Contains("HIRE"))id=2;
            else if(s.Contains("ОДЕЖД")||s.Contains("ГАРДЕРОБ")||s.Contains("CLOTHES")||s.Contains("WARDROBE")||s.Contains("ОЛИМПИЙК"))id=3;
            else if(s.Contains("ПАРИКМАХ")||s.Contains("BARBER")||s.Contains("ВОЛОС"))id=4;
            else if(s.Contains("ТРЕНАЖ")||s.Contains("СПОРТ")||s.Contains("EQUIPMENT")||s.Contains("CLUB")||s.Contains("TRAIN"))id=5;
            else if(s.Contains("РЫНОК")||s.Contains("МАГАЗИН")||s.Contains("MARKET")||s.Contains("SHOP"))id=6;
            else if(s.Contains("ЗАДАН")||s.Contains("QUEST")||s.Contains("JOURNAL")||s.Contains("АБОНЕМЕНТ")||s.Contains("PASSES"))id=7;
            var image=optionIcons[i];bool show=id>=0&&id<activityIcons.Length&&activityIcons[id];image.gameObject.SetActive(show);if(show)image.sprite=activityIcons[id];
            optionLabels[i].rectTransform.offsetMin=new Vector2(show?72:10,4);
        }
        void ClubOffice()
        {
            if(!ClubOwned)
            {
                Window(L("ТВОЙ СПОРТКЛУБ","YOUR SPORTS CLUB"),L("Михалыч предлагает открыть собственный клуб. Взнос 150 ₽: первая станция, касса и первые посетители. Развивай клуб, чтобы он зарабатывал больше.","Coach offers a club of your own. 150 RUB opens the first station and visitor income. Grow the club for more earnings."),
                (L("ОТКРЫТЬ · 150 ₽","OPEN · 150 RUB"),()=>{if(Spend(150)){save.clubStations=1;save.Store();RefreshEmpireVisuals();audioBus.At(DistrictAudio.Sound.Purchase,motor.transform.position);}ClubOffice();}),(L("НАЗАД","BACK"),World));return;
            }
            Window(L("СПОРТКЛУБ","SPORTS CLUB"),L("Касса: ","Cash: ")+save.clubCash+" ₽   ·   "+L("Посетители: ","Visitors: ")+ClubCapacity+"\n"+L("Станции: ","Stations: ")+save.clubStations+"/12  ·  "+L("Персонал: ","Staff: ")+save.clubStaff+"/3\n"+L("За визит: ","Per visit: ")+ClubPrice+" ₽  ·  "+L("Всего визитов: ","Total visits: ")+save.clubVisits,
            (L("ОБОРУДОВАНИЕ","EQUIPMENT"),EquipmentMenu),(L("ПЕРСОНАЛ","STAFF"),StaffMenu),(L("РЕКЛАМА И АБОНЕМЕНТЫ","PROMOTION & PASSES"),Advertising),(L("КАССА","CASHIER"),Cashier),(L("ВЫЙТИ","EXIT"),World));
        }
        void EquipmentMenu()
        {
            if(!ClubOwned){ClubOffice();return;}
            int next=save.clubStations;
            Window(L("ТРЕНАЖЁРЫ","EQUIPMENT"),L("Открыто ","Unlocked ")+next+"/12\n"+(next<12?L("Следующий: ","Next: ")+L(EquipmentRu[next],EquipmentEn[next])+" · "+EquipmentCost[next]+" ₽":L("Все станции построены!","All stations built!")),
            (next<12?L("ПОСТРОИТЬ · ","BUILD · ")+EquipmentCost[next]+" ₽":L("ВСЁ КУПЛЕНО","COMPLETE"),()=>{if(next<12&&save.clubStations==next&&Spend(EquipmentCost[next])){save.clubStations++;save.Store();RefreshEmpireVisuals();audioBus.At(DistrictAudio.Sound.Iron,motor.transform.position);}EquipmentMenu();}),(L("НАЗАД","BACK"),ClubOffice));
        }
        void StaffMenu()
        {
            if(!ClubOwned){ClubOffice();return;}
            int i=save.clubStaff;string[] ru={"Администратор","Тренер","Уборщик"},eng={"Receptionist","Coach","Cleaner"};
            Window(L("КОМАНДА","STAFF"),L("Нанято ","Hired ")+i+"/3\n"+L("Сотрудники сокращают время визита и увеличивают число клиентов.","Staff shorten visits and increase customer capacity.")+"\n"+(i<3?L(ru[i],eng[i])+" · "+StaffCost[i]+" ₽":L("Полная команда","Full team")),
            (i<3?L("НАНЯТЬ · ","HIRE · ")+StaffCost[i]+" ₽":L("НАНЯТЫ ВСЕ","ALL HIRED"),()=>{if(i<3&&save.clubStaff==i&&Spend(StaffCost[i])){save.clubStaff++;save.Store();RefreshEmpireVisuals();}StaffMenu();}),(L("НАЗАД","BACK"),ClubOffice));
        }
        void Advertising()
        {
            if(!ClubOwned){ClubOffice();return;}
            int a=save.clubMarketing,b=save.clubTier;int ca=180+a*260,cb=250+b*450;
            Window(L("РАЗВИТИЕ КЛУБА","CLUB GROWTH"),L("Объявления ","Posters ")+a+"/5  ·  "+L("Абонементы ","Passes ")+b+"/5\n"+L("Больше клиентов и выше стоимость визита.","More customers and higher visit revenue."),
            (a<5?L("ОБЪЯВЛЕНИЯ · ","POSTERS · ")+ca+" ₽":L("РЕКЛАМА МАКС.","MAX PROMOTION"),()=>{if(a<5&&save.clubMarketing==a&&Spend(ca)){save.clubMarketing++;save.Store();}Advertising();}),
            (b<5?L("АБОНЕМЕНТЫ · ","PASSES · ")+cb+" ₽":L("АБОНЕМЕНТЫ МАКС.","MAX PASSES"),()=>{if(b<5&&save.clubTier==b&&Spend(cb)){save.clubTier++;save.Store();}Advertising();}),(L("НАЗАД","BACK"),ClubOffice));
        }
        void Cashier()
        {
            if(!ClubOwned){ClubOffice();return;}
            Window(L("КАССА","CASHIER"),save.clubCash+" ₽\n"+L("Заработано за всё время: ","Lifetime revenue: ")+save.clubLifetime+" ₽\n"+L("Клуб работает, пока ты играешь в районе.","The club operates while you play in the district."),
            (L("ЗАБРАТЬ ДЕНЬГИ","COLLECT CASH"),()=>{int cash=save.clubCash;if(cash>0){save.clubCash=0;save.money+=cash;save.Store();audioBus.At(DistrictAudio.Sound.Coin,motor.transform.position);Notify("+"+cash+" ₽");}Cashier();}),(L("НАЗАД","BACK"),ClubOffice));
        }
        void EnterApartment()
        {
            if(!empire||!empire.apartmentInside){Notify(L("Квартира недоступна","Apartment unavailable"));World();return;}
            World();motor.Teleport(empire.apartmentInside.position);audioBus.At(DistrictAudio.Sound.Door,motor.transform.position);
        }
        void ExitApartment(){if(!empire||!empire.apartmentOutside)return;World();motor.Teleport(empire.apartmentOutside.position);audioBus.At(DistrictAudio.Sound.Door,motor.transform.position);}
        void FurniturePage(int page)
        {
            int count=FurnitureRu.Length,pages=Mathf.CeilToInt(count/3f);page=Mathf.Clamp(page,0,pages-1);
            var actions=new System.Collections.Generic.List<(string,Action)>();
            for(int i=page*3;i<Mathf.Min(count,page*3+3);i++)
            {int id=i;bool owned=(save.furnitureMask&(1<<id))!=0;actions.Add(((owned?"✓ ":"")+L(FurnitureRu[id],FurnitureEn[id])+(owned?"":" · "+FurnitureCost[id]+" ₽"),()=>{if((save.furnitureMask&(1<<id))==0&&Spend(FurnitureCost[id])){save.furnitureMask|=1<<id;save.Store();RefreshEmpireVisuals();audioBus.At(DistrictAudio.Sound.Purchase,motor.transform.position);}FurniturePage(page);}));}
            actions.Add((L("ЕЩЁ ","MORE ")+(page+1)+"/"+pages+" →",()=>FurniturePage((page+1)%pages)));actions.Add((L("НАЗАД","BACK"),World));
            Window(L("МОЯ КВАРТИРА","MY APARTMENT"),L("Покупай мебель — она сразу появится в комнате. ","Buy furniture and see it appear in your room. ")+save.money+" ₽",actions.ToArray());
        }
        void StylePage(bool hair,int page)
        {
            string[] ru=hair?HairRu:ClothesRu,eng=hair?HairEn:ClothesEn;int pages=Mathf.CeilToInt(ru.Length/3f);page=Mathf.Clamp(page,0,pages-1);
            var actions=new System.Collections.Generic.List<(string,Action)>();
            for(int i=page*3;i<Mathf.Min(ru.Length,page*3+3);i++)
            {
                int id=i,price=hair?60+id*70:90+id*130,mask=hair?save.ownedHair:save.ownedClothes;bool owned=(mask&(1<<id))!=0;
                actions.Add(((owned?"✓ ":"")+L(ru[id],eng[id])+(owned?"":" · "+price+" ₽"),()=>{int ownedNow=hair?save.ownedHair:save.ownedClothes;if((ownedNow&(1<<id))!=0||Spend(price)){if(hair){save.ownedHair|=1<<id;save.hairStyle=id;}else{save.ownedClothes|=1<<id;save.clothesStyle=id;}save.Store();RefreshAppearance();audioBus.At(DistrictAudio.Sound.Cloth,motor.transform.position);}StylePage(hair,page);}));
            }
            actions.Add((L("ЕЩЁ ","MORE ")+(page+1)+"/"+pages+" →",()=>StylePage(hair,(page+1)%pages)));actions.Add((L("НАЗАД","BACK"),World));
            Window(hair?L("ПАРИКМАХЕРСКАЯ","BARBER"):L("ГАРДЕРОБ","WARDROBE"),L("Выбери образ. Купленное остаётся навсегда. ","Choose a style. Purchases are permanent. ")+save.money+" ₽",actions.ToArray());
        }
        void MarketMenu()
        {
            Window(L("РЫНОК","MARKET"),L("Еда, одежда и мебель для дома.","Food, clothing and furniture."),
            (L("ОБЕД · 35 ₽","MEAL · 35 RUB"),()=>{if(Spend(35)){save.energy=100;save.Store();}MarketMenu();}),(L("ОДЕЖДА","CLOTHES"),()=>StylePage(false,0)),(L("МЕБЕЛЬ","FURNITURE"),()=>FurniturePage(0)),(L("НАЗАД","BACK"),World));
        }
        void ParkChallenge()
        {
            Window(L("ПАРКОВАЯ ПЛОЩАДКА","PARK COURT"),L("Проверь внимание или реакцию, заработай опыт и деньги.","Test memory or reaction and earn experience and cash."),
            (L("ПАМЯТЬ","MEMORY"),()=>BeginTable(TableGame.Memory)),(L("РЕАКЦИЯ","REACTION"),()=>BeginTable(TableGame.Reaction)),(L("НАЗАД","BACK"),World));
        }
        void TickEmpire()
        {
            if(!started||!empire)return;
            float dt=Time.deltaTime;
            if((mode==Mode.World||mode==Mode.Training||mode==Mode.Fight)&&!ads.Busy)
            {
                clubClock+=dt;ambientClock+=dt;saveClock+=dt;
                if(ambientClock>2.8f)
                {
                    ambientClock=0;int count=empire.ambiencePoints.Length;
                    for(int i=0;i<count;i++){int j=(soundIndex+i)%count;var point=empire.ambiencePoints[j];if(point&&(point.position-motor.transform.position).sqrMagnitude<324){audioBus.At((DistrictAudio.Sound)empire.ambienceKinds[j],point.position,.30f);soundIndex=(j+1)%count;break;}}
                }
                if(ClubOwned)
                {
                    int cap=ClubCapacity;
                    for(int i=0;i<12;i++)
                    {
                        if(i>=cap){visitTime[i]=0;visitorStation[i]=-1;continue;}
                        if(visitorStation[i]<0){visitorStation[i]=i%save.clubStations;visitTime[i]=-i*2.7f;}
                        visitTime[i]+=dt;
                        if(visitTime[i]>=VisitDuration)
                        {
                            visitTime[i]=0;visitorStation[i]=(visitorStation[i]+cap)%save.clubStations;
                            int amount=Mathf.Min(ClubPrice,Mathf.Max(0,20000-save.clubCash));save.clubCash+=amount;save.clubLifetime+=amount;save.clubVisits++;
                            if((empire.clubEntry.position-motor.transform.position).sqrMagnitude<250)audioBus.At(DistrictAudio.Sound.Coin,empire.clubEntry.position,.45f);
                        }
                    }
                }
                if(saveClock>20){saveClock=0;save.Store();}
            }
            UpdateVisitors();
        }
        void UpdateVisitors()
        {
            if(!empire.clubEntry)return;bool near=(empire.clubEntry.position-motor.transform.position).sqrMagnitude<1600;
            for(int i=0;i<empire.visitors.Length;i++)
            {
                var a=empire.visitors[i];if(!a)continue;int station=visitorStation[i];
                bool occupied=mode==Mode.Training&&activeSpot&&empire.trainingSpots!=null&&station>=0&&station<empire.trainingSpots.Length&&activeSpot==empire.trainingSpots[station];
                bool visible=near&&ClubOwned&&!occupied&&station>=0&&visitTime[i]>=0&&station<empire.stations.Length;
                if(a.gameObject.activeSelf!=visible)a.gameObject.SetActive(visible);if(!visible)continue;
                Transform s=empire.stations[station];float phase=Mathf.Clamp01(visitTime[i]/VisitDuration);
                Vector3 aisle=new Vector3(empire.clubEntry.position.x+(i%2==0?-.75f:.75f), .10f,s.position.z);
                Vector3 stand=s.position;Vector3 target=phase<.20f?Vector3.Lerp(empire.clubEntry.position,aisle,phase/.20f):phase<.34f?Vector3.Lerp(aisle,stand,(phase-.20f)/.14f):phase<.80f?stand:Vector3.Lerp(stand,aisle,(phase-.80f)/.20f);
                Vector3 delta=target-a.transform.position;delta.y=0;
                if(delta.sqrMagnitude>16){a.transform.position=target;a.Animate(0);}
                else if(delta.sqrMagnitude>.015f){a.transform.position=Vector3.MoveTowards(a.transform.position,target,2.1f*Time.deltaTime);a.transform.rotation=Quaternion.Slerp(a.transform.rotation,Quaternion.LookRotation(delta),Time.deltaTime*8);a.Animate(1.7f);}
                else {a.Animate(0);if(phase>.35f&&phase<.78f){a.transform.rotation=Quaternion.Slerp(a.transform.rotation,s.rotation,Time.deltaTime*8);if(Mathf.Repeat(visitTime[i]+i,3.8f)<Time.deltaTime)a.Gesture(station%4==0?"Weights":station%4==1?"Pullups":station%4==2?"Bag":"Rope");}}
            }
        }
    }
}
