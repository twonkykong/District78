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
        readonly float[] visitTime=new float[24];
        readonly int[] visitorStation=new int[24];
        static readonly string[] EquipmentRu={"Гантели","Турник","Груша","Скакалка","Штанга","Высокий турник","Тяжёлая груша","Кардио-зона","Тяжёлая штанга","Усиленный турник","Бокс-станция","Прыжковая зона"};
        static readonly string[] EquipmentEn={"Dumbbells","Pull-up bar","Punching bag","Jump rope","Barbell","High pull-up bar","Heavy bag","Cardio zone","Heavy barbell","Reinforced bar","Boxing station","Jump zone"};
        static readonly int[] EquipmentCost={0,180,290,430,620,850,1150,1500,1950,2500,3200,4100};
        int StationCost(int i)=>i<12?EquipmentCost[i]:4800+(i-12)*1100;
        string StationName(int i)=>L(EquipmentRu[i%12],EquipmentEn[i%12])+(i>=12?L(" · II этаж"," · Floor II"):"");
        static readonly int[] StaffCost={350,900,1750};
        static readonly string[] FurnitureRu={"Кровать","Шкаф","Телевизор","Ковёр","Радиола","Стол","Диван","Книжная полка","Лампа","Спортивные кубки","Холодильник","Плита","Кухонный гарнитур","Мойка","Обеденный стол","Стулья","Занавески","Обои","Домашние гантели","Письменный стол","Комод","Настенные часы","Картины","Домашний турник"};
        static readonly string[] FurnitureEn={"Bed","Wardrobe","TV","Rug","Radio","Table","Sofa","Bookshelf","Lamp","Trophies","Fridge","Stove","Kitchen cabinets","Sink","Dining table","Chairs","Curtains","Wallpaper","Home weights","Desk","Dresser","Clock","Pictures","Home pull-up bar"};
        static readonly int[] FurnitureCost={0,100,250,130,210,160,360,180,90,480,620,480,850,340,500,260,300,650,850,900,1100,450,700,1400};
        int FurnitureCount(){int n=0;for(int i=0;i<FurnitureRu.Length;i++)if((save.furnitureMask&(1<<i))!=0)n++;return n;}
        int FloorLimit=>save.clubFloor2?24:12;
        static readonly string[] ClothesRu={"Синяя олимпийка","Бирюзовая","Красная","Лиловая","Золотистая"};
        static readonly string[] ClothesEn={"Blue tracksuit","Teal","Red","Lilac","Gold"};
        static readonly string[] HairRu={"Классика","Короткая","Рыжая","Кепка"};
        static readonly string[] HairEn={"Classic","Crop","Ginger","Cap"};
        bool ClubOwned=>save.clubStations>0;
        int ClubPrice=>Mathf.Min(24,7+save.clubTier*2+save.clubMarketing);
        int ClubCapacity=>Mathf.Min(save.clubStations,2+save.clubStaff*3+save.clubMarketing+(save.clubFloor2?8:0));
        float VisitDuration=>Mathf.Max(13,36-save.clubStaff*5-save.clubMarketing*2);
        void InitializeEmpire()
        {
            if(save.ownedClothes==0)save.ownedClothes=1;if(save.ownedHair==0)save.ownedHair=1;
            save.furnitureMask|=1;save.clubStations=Mathf.Clamp(save.clubStations,0,FloorLimit);save.clubStaff=Mathf.Clamp(save.clubStaff,0,3);save.clubMarketing=Mathf.Clamp(save.clubMarketing,0,5);save.clubTier=Mathf.Clamp(save.clubTier,0,5);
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
            if(empire.secondFloor)empire.secondFloor.SetActive(save.clubFloor2);
            if(empire.homeExtension){empire.homeExtension.SetActive(save.homeExpanded);var door=empire.homeExtension.GetComponent<DistrictHomeDoor>();if(door&&door.locked)door.locked.SetActive(!save.homeExpanded);}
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
                case SpotKind.ClubFloor:ClubFloorMenu();return true;
                case SpotKind.ClubDown:World();motor.Teleport(empire.clubEntry.position);return true;
                case SpotKind.HomeExpansion:HomeExpansionMenu();return true;
                case SpotKind.HomeRest:HomeRest();return true;
                case SpotKind.Courier:CourierMenu(spot.contentId);return true;
                default:return false;
            }
        }
        void OpenDistrictMap()
        {
            if(jobSpot||raceRunning)return;
            Window(L("РАЙОН 78","DISTRICT 78"),L("Выбери место — стрелка покажет путь. Спортклуб можно открыть за 150 ₽.","Choose a destination. The compass shows the way. Open the club for 150 RUB."),
            (L("СПОРТКЛУБ","SPORTS CLUB"),()=>RouteTo(SpotKind.ClubOffice)),(L("КВАРТИРА","APARTMENT"),()=>RouteTo(SpotKind.ApartmentEntry)),(L("РЫНОК","MARKET"),()=>RouteTo(SpotKind.Market)),(L("ДРУГИЕ МЕСТА","MORE PLACES"),MoreDistrictPlaces),(L("НАЗАД","BACK"),World));
        }
        void MoreDistrictPlaces()
        {
            Window(L("МЕСТА РАЙОНА","DISTRICT PLACES"),L("Выбери занятие и следуй стрелке.","Pick an activity and follow the arrow."),
                (L("ПАМЯТЬ","MEMORY"),()=>RouteTo(SpotKind.Memory)),(L("ДОМИНО","DOMINO"),()=>RouteTo(SpotKind.Domino)),(L("ПАРК","PARK"),()=>RouteTo(SpotKind.ParkChallenge)),(L("ЕЩЁ МЕСТА","MORE PLACES"),()=>Window(L("ТРЕНИРОВКИ И РАБОТА","TRAINING & WORK"),L("Выбери место","Choose a location"),(L("СКОРОСТЬ","SPEED"),()=>RouteTo(SpotKind.Speed)),(L("ПОЧТА","POST"),()=>RouteTo(SpotKind.Courier)),(L("ВЕЛОСИПЕД","BICYCLE"),()=>RouteTo(SpotKind.Bicycle)),(L("ПОДЪЕЗД","ENTRANCE"),()=>RouteTo(SpotKind.Entrance)),(L("НАЗАД","BACK"),MoreDistrictPlaces))),(L("НАЗАД","BACK"),OpenDistrictMap));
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
            if(id<0&&finalIcons!=null){var custom=optionIcons[i];custom.gameObject.SetActive(true);custom.sprite=finalIcons[ChoiceSymbol(s)];optionLabels[i].rectTransform.offsetMin=new Vector2(72,4);return;}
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
            Window(L("СПОРТКЛУБ","SPORTS CLUB"),L("Касса: ","Cash: ")+save.clubCash+" ₽   ·   "+L("Посетители: ","Visitors: ")+ClubCapacity+"\n"+L("Станции: ","Stations: ")+save.clubStations+"/"+FloorLimit+"  ·  "+L("Персонал: ","Staff: ")+save.clubStaff+"/3\n"+L("За визит: ","Per visit: ")+ClubPrice+" ₽  ·  "+L("Всего визитов: ","Total visits: ")+save.clubVisits,
            (L("ОБОРУДОВАНИЕ","EQUIPMENT"),EquipmentMenu),(L("ПЕРСОНАЛ","STAFF"),StaffMenu),(L("РАЗВИТИЕ И ЭТАЖИ","GROWTH & FLOORS"),ClubGrowthMenu),(L("КАССА","CASHIER"),Cashier),(L("ВЫЙТИ","EXIT"),World));
        }
        void EquipmentMenu()
        {
            if(!ClubOwned){ClubOffice();return;}
            int next=save.clubStations,limit=FloorLimit;
            Window(L("ТРЕНАЖЁРЫ","EQUIPMENT"),L("Открыто ","Unlocked ")+next+"/"+limit+"\n"+(next<limit?StationName(next)+" · "+StationCost(next)+" ₽":L("Все станции этажа открыты","All floor stations unlocked")),
            (next<limit?L("ПОСТРОИТЬ · ","BUILD · ")+StationCost(next)+" ₽":L("РАСШИРИТЬ КЛУБ","EXPAND CLUB"),()=>{if(next>=limit){ClubFloorMenu();return;}if(save.clubStations==next&&Spend(StationCost(next))){save.clubStations++;save.Store();RefreshEmpireVisuals();audioBus.At(DistrictAudio.Sound.Iron,motor.transform.position);}EquipmentMenu();}),(L("НАЗАД","BACK"),ClubOffice));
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
            (L("ЗАБРАТЬ ДЕНЬГИ","COLLECT CASH"),()=>{int cash=save.clubCash;if(cash>0){save.clubCash=0;save.money+=cash;save.Store();audioBus.At(DistrictAudio.Sound.Coin,motor.transform.position);Notify("+"+cash+" ₽");}Cashier();}),(L("▶ УДВОИТЬ КАССУ · РЕКЛАМА","▶ DOUBLE CASH · AD"),()=>{int cash=save.clubCash;if(cash<=0){Debug.Log("[D78 ADS] Club cashier empty");Cashier();return;}ads.Rewarded(ok=>{if(ok){int amount=Mathf.Min(cash,save.clubCash);save.clubCash-=amount;save.money+=amount*2;save.Store();}else Notify(L("Реклама недоступна","Ad unavailable"));Cashier();});}),(L("НАЗАД","BACK"),ClubOffice));
        }
        void EnterApartment()
        {
            if(!empire||!empire.apartmentInside){Notify(L("Квартира недоступна","Apartment unavailable"));World();return;}
            World();motor.Teleport(empire.apartmentInside.position);save.homeVisited=true;save.Store();audioBus.At(DistrictAudio.Sound.Door,motor.transform.position);
        }
        void ExitApartment(){if(!empire||!empire.apartmentOutside)return;World();motor.Teleport(empire.apartmentOutside.position);audioBus.At(DistrictAudio.Sound.Door,motor.transform.position);}
        void FurniturePage(int page)
        {
            int count=FurnitureRu.Length,pages=Mathf.CeilToInt(count/3f);page=Mathf.Clamp(page,0,pages-1);
            var actions=new System.Collections.Generic.List<(string,Action)>();
            for(int i=page*3;i<Mathf.Min(count,page*3+3);i++)
            {int id=i;bool owned=(save.furnitureMask&(1<<id))!=0;actions.Add(((owned?"✓ ":"")+L(FurnitureRu[id],FurnitureEn[id])+(owned?"":" · "+FurnitureCost[id]+" ₽"),()=>{if(id>=10&&!save.homeExpanded){HomeExpansionMenu();return;}if((save.furnitureMask&(1<<id))==0&&Spend(FurnitureCost[id])){save.furnitureMask|=1<<id;save.Store();RefreshEmpireVisuals();audioBus.At(DistrictAudio.Sound.Purchase,motor.transform.position);}FurniturePage(page);}));}
            actions.Add((L("ЕЩЁ ","MORE ")+(page+1)+"/"+pages+" →",()=>FurniturePage((page+1)%pages)));actions.Add((L("НАЗАД","BACK"),World));
            Window(L("МОЯ КВАРТИРА","MY APARTMENT"),L("Предметы: ","Items: ")+FurnitureCount()+"/24 · "+save.money+" ₽",actions.ToArray());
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
        void ClubGrowthMenu()
        {
            Window(L("РАЗВИТИЕ КЛУБА","CLUB GROWTH"),L("Расширяй зал, повышай доход и открывай этажи.","Expand the gym, grow revenue and unlock floors."),
                (L("ВТОРОЙ ЭТАЖ","SECOND FLOOR"),ClubFloorMenu),(L("РЕКЛАМА И АБОНЕМЕНТЫ","PROMOTION & PASSES"),Advertising),(L("НАЗАД","BACK"),ClubOffice));
        }
        void ClubFloorMenu()
        {
            if(!ClubOwned){ClubOffice();return;}
            if(save.clubFloor2){Window(L("ВТОРОЙ ЭТАЖ","SECOND FLOOR"),L("Ещё 12 тренажёров, новые посетители.","12 more stations and more visitors."),(L("ПОДНЯТЬСЯ","GO UP"),()=>{World();motor.Teleport(empire.clubUpper.position);}),(L("НАЗАД","BACK"),World));return;}
            Window(L("ВТОРОЙ ЭТАЖ","SECOND FLOOR"),L("Нужно 12 станций первого этажа и 12 000 ₽. Откроется второй этаж на 12 тренажёров.","Requires 12 ground-floor stations and 12,000 RUB. Unlocks 12 additional stations."),
                (L("ПОСТРОИТЬ · 12 000 ₽","BUILD · 12,000 RUB"),()=>{if(save.clubStations<12){Notify(L("Сначала заполни первый этаж","Complete the ground floor first"));return;}if(!save.clubFloor2&&Spend(12000)){save.clubFloor2=true;save.Store();RefreshEmpireVisuals();}ClubFloorMenu();}),(L("НАЗАД","BACK"),ClubOffice));
        }
        void HomeExpansionMenu()
        {
            Window(L("РЕМОНТ КВАРТИРЫ","HOME RENOVATION"),save.homeExpanded?L("Кухня и кабинет открыты!","Kitchen and study unlocked!"):L("Купи 5 предметов, затем открой пристройку за 1800 ₽. В ней ещё 14 покупок.","Buy five items, then unlock the extension for 1,800 RUB. Fourteen more purchases."),
                (save.homeExpanded?L("МЕБЕЛЬ","FURNITURE"):L("РАСШИРИТЬ · 1800 ₽","EXPAND · 1800 RUB"),()=>{if(!save.homeExpanded){if(FurnitureCount()<5){Notify(L("Сначала купи 5 предметов","Buy five items first"));return;}if(!Spend(1800))return;save.homeExpanded=true;save.Store();RefreshEmpireVisuals();}FurniturePage(3);}),
                (L("НАЗАД","BACK"),World));
        }
        void HomeRest()
        {
            Window(L("ДОМАШНИЙ ОТДЫХ","HOME REST"),L("Больше мебели — больше восстановление энергии.","More furniture restores more energy.")+" +"+Mathf.Min(100,30+FurnitureCount()*3)+"%",
                (L("ОТДОХНУТЬ","REST"),()=>{save.energy=Mathf.Min(100,save.energy+30+FurnitureCount()*3);save.Store();World();}),(L("НАЗАД","BACK"),World));
        }
        void CourierMenu(int id)
        {
            if(save.courierTarget==id+1)
            {
                save.courierTarget=0;save.courierRuns++;Result(90,65,8,L("ПОСЫЛКА ДОСТАВЛЕНА","PARCEL DELIVERED"),false);return;
            }
            if(save.courierTarget>0){Window(L("ПОСЫЛКА","PARCEL"),L("Доставь посылку в отмеченный пункт.","Deliver to the marked point."),(L("ПОКАЗАТЬ МАРШРУТ","SHOW ROUTE"),()=>{mapWaypoint=FindContent(SpotKind.Courier,save.courierTarget-1);World();}),(L("НАЗАД","BACK"),World));return;}
            Window(L("РАЙОННАЯ ПОЧТА","DISTRICT POST"),L("Доставь посылку в другой квартал. Награда 90 ₽.","Deliver a parcel to another neighborhood. Reward 90 RUB."),
                (L("ВЗЯТЬ ПОСЫЛКУ","TAKE PARCEL"),()=>{save.courierTarget=(id+1+UnityEngine.Random.Range(0,2))%3+1;save.Store();mapWaypoint=FindContent(SpotKind.Courier,save.courierTarget-1);World();}),(L("НАЗАД","BACK"),World));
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
                    ReserveClubStations(cap);
                    for(int i=0;i<visitorStation.Length;i++)
                    {
                        if(i>=cap){visitTime[i]=0;visitorStation[i]=-1;continue;}
                        if(visitorStation[i]<0)continue;
                        visitTime[i]+=dt;
                        if(visitTime[i]>=VisitDuration)
                        {
                            visitTime[i]=0;visitorStation[i]=-1;
                            int amount=Mathf.Min(ClubPrice,Mathf.Max(0,20000-save.clubCash));save.clubCash+=amount;save.clubLifetime+=amount;save.clubVisits++;
                            if((empire.clubEntry.position-motor.transform.position).sqrMagnitude<250)audioBus.At(DistrictAudio.Sound.Coin,empire.clubEntry.position,.45f);
                        }
                    }
                }
                if(saveClock>20){saveClock=0;save.Store();}
            }
            UpdateVisitors();
        }
        readonly bool[] stationTaken=new bool[24];
        int allocationCursor;
        void ReserveClubStations(int cap)
        {
            Array.Clear(stationTaken,0,stationTaken.Length);
            if(mode==Mode.Training&&activeSpot&&empire.trainingSpots!=null)
                for(int s=0;s<empire.trainingSpots.Length;s++)if(empire.trainingSpots[s]==activeSpot)stationTaken[s]=true;
            for(int i=0;i<visitorStation.Length;i++)
            {
                int s=visitorStation[i];if(i>=cap||s<0||s>=save.clubStations||stationTaken[s]){visitorStation[i]=-1;continue;}stationTaken[s]=true;
            }
            for(int i=0;i<cap;i++)if(visitorStation[i]<0)
                for(int j=0;j<save.clubStations;j++)
                {
                    int s=(allocationCursor+j)%save.clubStations;if(stationTaken[s])continue;
                    stationTaken[s]=true;visitorStation[i]=s;visitTime[i]=-Mathf.Min(4,i*.65f);allocationCursor=(s+1)%save.clubStations;break;
                }
        }
        void VacateClubStation(DistrictSpot spot)
        {
            if(!empire||empire.trainingSpots==null)return;
            for(int i=0;i<visitorStation.Length;i++)if(visitorStation[i]>=0&&empire.trainingSpots[visitorStation[i]]==spot)
            {
                visitorStation[i]=-1;visitTime[i]=0;
                if(i<empire.visitors.Length&&empire.visitors[i]){var a=empire.visitors[i];if(a.IsExercising)a.EndExercise();a.CancelGesture();a.gameObject.SetActive(false);displayedStation[i]=-1;}
            }
        }
        readonly int[] displayedStation={-1,-1,-1,-1,-1,-1};
        readonly float[] previousVisit=new float[6],nextVisitorGesture=new float[6];
        readonly int[] visitorLeg=new int[6];
        void UpdateVisitors()
        {
            if(!empire.clubEntry)return;bool near=(empire.clubEntry.position-motor.transform.position).sqrMagnitude<1600;
            float dt=Time.deltaTime;
            // Release old equipment for every changing owner before any new owner starts an exercise.
            for(int i=0;i<empire.visitors.Length;i++)
            {
                var actor=empire.visitors[i];if(!actor||!actor.IsExercising)continue;
                if(!near||displayedStation[i]!=visitorStation[i]||visitTime[i]<previousVisit[i]){actor.EndExercise();actor.CancelGesture();}
            }
            for(int i=0;i<empire.visitors.Length;i++)
            {
                var a=empire.visitors[i];if(!a)continue;int station=visitorStation[i];
                bool occupied=mode==Mode.Training&&activeSpot&&empire.trainingSpots!=null&&station>=0&&station<empire.trainingSpots.Length&&activeSpot==empire.trainingSpots[station];
                bool visible=near&&ClubOwned&&!occupied&&station>=0&&station<empire.stations.Length&&visitTime[i]>=0&&Mathf.Abs(empire.stations[station].position.y-motor.transform.position.y)<2.6f;
                if(!visible){if(a.gameObject.activeSelf){if(a.IsExercising)a.EndExercise();a.CancelGesture();a.gameObject.SetActive(false);}displayedStation[i]=-1;continue;}
                Transform s=empire.stations[station];Vector3 entry=station>=12?empire.clubUpper.position:empire.clubEntry.position;
                Vector3 aisle=new Vector3(entry.x+(i%2==0?-.75f:.75f),s.position.y,s.position.z);
                Vector3 stand=s.position;
                bool reset=!a.gameObject.activeSelf||displayedStation[i]!=station||visitTime[i]<previousVisit[i];
                if(reset)
                {
                    if(a.IsExercising)a.EndExercise();a.gameObject.SetActive(true);a.CancelGesture();a.transform.position=entry+Vector3.right*((i%3)-1)*.52f+Vector3.forward*(i/3)*.65f;displayedStation[i]=station;visitorLeg[i]=0;nextVisitorGesture[i]=0;
                }
                previousVisit[i]=visitTime[i];if(dt<=0)continue;
                if(visitTime[i]>VisitDuration*.80f&&visitorLeg[i]<3){visitorLeg[i]=3;if(a.IsExercising)a.EndExercise();a.CancelGesture();}
                int leg=visitorLeg[i];
                if(leg==2)
                {
                    a.transform.rotation=s.rotation;
                    if(!a.IsExercising){a.transform.position=s.position;a.BeginExercise(empire.trainingSpots[station]);}
                    a.Animate(0);
                    if(Time.time>=nextVisitorGesture[i])
                    {
                        nextVisitorGesture[i]=Time.time+a.RepetitionDuration+.55f;
                        a.Exercise();
                    }
                    continue;
                }
                Vector3 target=leg==0||leg==3?aisle:leg==1?stand:entry;
                Vector3 before=a.transform.position,delta=target-before;delta.y=0;
                if(delta.sqrMagnitude<.025f)
                {
                    a.transform.position=target;
                    if(leg<4)visitorLeg[i]++;else a.Animate(0);
                    continue;
                }
                a.transform.position=Vector3.MoveTowards(before,target,2.25f*dt);
                a.transform.rotation=Quaternion.Slerp(a.transform.rotation,Quaternion.LookRotation(delta),dt*8);
                a.Animate((a.transform.position-before).magnitude/Mathf.Max(.001f,dt));
            }
        }
    }
}
