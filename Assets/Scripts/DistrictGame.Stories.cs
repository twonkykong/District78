using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

namespace District78
{
    public sealed partial class DistrictGame
    {
        public Button journalButton;
        public Text journalLabel;
        sealed class Quest
        {
            public int id,npc,previous,count,money,xp,trust,side,requiredCrew;
            public string ru,en,bodyRu,bodyEn,eventKey;
            public Quest(int i,int n,int prev,int c,int m,int x,int t,int s,string r,string e,string br,string be,string key,int crew=0)
            {requiredCrew=crew;id=i;npc=n;previous=prev;count=c;money=m;xp=x;trust=t;side=s;ru=r;en=e;bodyRu=br;bodyEn=be;eventKey=key;}
        }
        // IDs are persistent: append new quests, never reorder these IDs.
        static readonly Quest[] Quests={
            new Quest(0,0,-1,1,45,50,12,0,"Чужой во дворе","New in the yard","Я Славка. Здесь каждый знает свой двор. Познакомься с Ренатом в юго-западном квартале — он расскажет, почему ребята спорят из-за площадки.","I'm Slava. Meet Renat in the southwest neighborhood; he'll explain why the crews argue over the court.","meet_1"),
            new Quest(1,1,0,2,70,65,15,1,"Проверка характера","Prove your resolve","Нас уважают за дело, а не за громкие слова. Выполни два подхода на любых тренажёрах.","Earn respect by doing the work. Complete two training sets.","train"),
            new Quest(2,2,1,1,85,80,20,2,"Порядок во дворе","Keep the peace","Я Лена из дружины. Если хочешь, чтобы двор был общим, помоги убрать мусор. Никому не нужно доказывать силу угрозами.","I'm Lena from the volunteer patrol. Finish a cleanup job to make the yard welcoming.","job_1"),
            new Quest(3,3,2,1,90,90,20,0,"Разговор у подъезда","A doorstep conversation","Две компании поссорились. Сыграй партию в домино с Аркадием, потом мы попробуем договориться.","Two crews have fallen out. Win a domino game with Arkady, then we can talk.","domino"),
            new Quest(4,4,3,1,110,110,25,1,"Не только кулаки","More than fists","Мы устроим честное состязание: пройди маршрут двора на время. Результат решает спор, а не драка.","Settle this with a timed run around the yard, not a street fight.","race"),
            new Quest(5,5,4,1,120,125,25,3,"Свой выбор","Your choice","Кому ты доверяешь? Северным, Заводским или дружине? Выбирай по поступкам, а не из страха. После выбора поговорим снова.","Whom do you trust: North, Factory or the patrol? Choose for yourself, then talk to me again.","choose"),
            new Quest(6,6,28,1,145,140,25,0,"Общий зал","A gym for everyone","Площадка должна быть открыта всем. Вложись в ремонт спортклуба хотя бы один раз.","Invest in a gym upgrade so everyone can train.","gym"),
            new Quest(7,7,6,2,160,160,30,3,"Осенний кубок","Autumn cup","Пройди два спарринга по правилам. Нужен чемпион, который умеет держать слово.","Win two regulated sparring matches. Be a champion who keeps their word.","win"),
            new Quest(8,0,7,1,240,240,45,0,"Двор без страха","A yard without fear","Мы можем провести общий праздник. Принеси потерянную грамоту со двора у остановки, чтобы закончить подготовку.","Find the lost certificate near the bus stop to finish the celebration preparations.","collect_3"),
            new Quest(9,8,-1,1,55,45,12,0,"Письмо для мамы","A letter for mum","Почтальон оставил письмо у синей лавочки. Найди его и вернись ко мне.","Find the letter near the blue bench and bring it back.","collect_0"),
            new Quest(10,9,-1,1,65,50,12,0,"Пропавший ключ","Missing key","Я потерял ключ у гаражей. Осмотрись там, пожалуйста.","Find the missing key near the garages.","collect_1"),
            new Quest(11,10,-1,1,80,65,15,0,"Рабочая смена","A work shift","На складе много коробок. Закончи одну разгрузку, помоги людям и возвращайся.","Complete an unloading job at the storage shed.","job_0"),
            new Quest(12,6,-1,1,100,75,15,0,"Спортивный мастер","Equipment master","Инвентарь сломан. Возьми подработку по ремонту и закончи её.","Finish an equipment repair job.","job_2"),
            new Quest(13,11,-1,1,65,55,10,2,"Память чемпиона","Champion's memory","Найди школу памяти рядом с восточным спортклубом. Внимательность важна не меньше силы.","Win the memory challenge near the eastern sports club.","memory"),
            new Quest(14,7,-1,2,105,90,15,3,"Быстрые руки","Quick hands","Проверь реакцию на сигнальной лампе. Выиграй два испытания.","Win two reaction challenges at the signal board.","reaction"),
            new Quest(15,9,-1,1,75,65,15,0,"Книга для клуба","A book for the club","Найди книгу возле северной дорожки. В клубе будет маленькая библиотека.","Find the book near the north walkway.","collect_2"),
            new Quest(16,3,-1,1,110,85,15,0,"Доставка по району","Delivery across town","Отнеси посылку с помощью подработки доставки. Не забудь вернуться.","Complete a parcel delivery job.","job_3"),
            new Quest(17,11,-1,3,150,120,20,2,"Три дисциплины","Three disciplines","Сделай три подхода, в каждом минимум три идеальных попадания.","Complete three sets with at least three perfect hits each.","perfect"),
            new Quest(18,1,5,2,130,100,30,1,"Северные: слово и дело","North: word and deed","Ребята ждут помощи со склада. Выполни две разгрузки — так мы узнаем, что можем на тебя рассчитывать.","Help at the warehouse twice and show the crew they can count on you.","job_0",1),
            new Quest(19,1,18,1,180,150,40,1,"Северные: открытые двери","North: open doors","Не все ребята одобряют общий клуб. Докажи, что сотрудничество приносит пользу: выиграй партию в домино с соседями.","Win a domino match with the neighbors to show that cooperation works.","domino",1),
            new Quest(20,4,5,2,130,100,30,1,"Заводские: скорость","Factory: speed","Наши ребята вызвали соседей на спортивное состязание. Заверши два забега по двору.","Finish two yard races to prepare for the friendly competition.","race",2),
            new Quest(21,4,20,2,180,150,40,1,"Заводские: мастерство","Factory: mastery","Теперь покажи себя в зале. Два подхода на штанге — и мы отправимся на общий турнир.","Finish two barbell training sets.","sport_Weights",2),
            new Quest(22,2,5,1,130,100,30,2,"Дружина: забота","Patrol: care","После спора на площадке осталось много мусора. Помоги привести двор в порядок.","Finish one cleanup job after the dispute.","job_1",3),
            new Quest(23,2,22,1,180,150,40,2,"Дружина: внимание","Patrol: awareness","Нам нужны внимательные ребята, а не грубая сила. Пройди испытание на память.","Complete the memory challenge.","memory",3),
            new Quest(24,8,5,1,100,80,10,0,"Свой угол","A place of your own","Зайди в квартиру на западной стороне района.","Enter your apartment in the western neighborhood.","home_visit"),
            new Quest(25,8,24,3,200,120,15,0,"Первый ремонт","First renovation","Купи три предмета мебели, кроме стартовой кровати.","Buy three furnishings besides the starter bed.","home_items"),
            new Quest(26,6,25,1,200,150,15,3,"Свой клуб","Your own club","Открой собственный спортклуб в восточном квартале.","Open your sports club in the eastern neighborhood.","club_open"),
            new Quest(27,6,26,4,350,180,20,3,"Первые клиенты","First clients","Построй четыре тренажёра в своём клубе.","Build four stations in your own club.","club_stations"),
            new Quest(28,11,27,1,450,200,25,3,"Команда клуба","Club team","Найми первого сотрудника.","Hire your first employee.","club_staff"),
            new Quest(29,8,8,1,500,250,25,0,"Кухня и кабинет","Kitchen and study","Расширь квартиру и открой вторую комнату.","Expand your apartment and unlock the second room.","home_expand"),
            new Quest(30,6,29,12,1000,350,35,3,"Большой спорт","Big sport","Заполни первый этаж клуба — 12 станций.","Complete the ground floor: 12 stations.","club_stations"),
            new Quest(31,11,30,1,2000,600,50,3,"Новые высоты","New heights","Построй второй этаж спортклуба.","Build the second floor of the sports club.","club_floor"),
            new Quest(32,9,-1,3,220,150,15,0,"Почта района","District post","Доставь три посылки между почтовыми пунктами кварталов.","Deliver three parcels between the neighborhood post points.","courier_runs"),
            new Quest(33,8,29,15,850,300,25,0,"Уютный дом","Cozy home","Купи 15 предметов мебели, кроме кровати.","Buy 15 furnishings besides the bed.","home_items"),
            new Quest(34,11,31,24,3500,1000,60,3,"Клуб чемпионов","Champions club","Заполни все 24 станции своего клуба.","Unlock all 24 stations.","club_stations"),
            new Quest(35,4,0,15,160,100,15,1,"Быстрее ветра","Faster than wind","Тренируй скорость на беговой дорожке в северном парке. Набери 15 очков скорости.","Train on the running machine in the northern park. Reach 15 speed points.","speed_points")
        };
        static readonly string[] PeopleRu={"Славка","Ренат","Лена","Аркадий","Гена","Вера","Саныч","Костя","Нина Петровна","Дядя Федя","Кладовщик Игорь","Тренер Олег"};
        static readonly string[] PeopleEn={"Slava","Renat","Lena","Arkady","Gena","Vera","Sanych","Kostya","Nina","Uncle Fedya","Igor","Coach Oleg"};
        static readonly string[] ItemRu={"Письмо","Ключ","Книга","Грамота"};
        static readonly string[] ItemEn={"Letter","Key","Book","Certificate"};
        bool raceRunning;float raceStart;int raceIndex;
        readonly List<DistrictSpot> racePoints=new List<DistrictSpot>();
        enum TableGame { None,Domino,Memory,Reaction }
        TableGame tableGame;
        int tableRound,tableScore,tableAnswer,memoryIndex;
        int[] memorySequence;
        float reactionCue,reactionDeadline;
        bool reactionReady;
        void InitializeStories()
        {
            int[] Resize(int[] old){var arr=new int[Quests.Length];if(old!=null)Array.Copy(old,arr,Mathf.Min(old.Length,arr.Length));return arr;}
            save.questState=Resize(save.questState);save.questProgress=Resize(save.questProgress);
            if(save.storyTracked<0||save.storyTracked>=Quests.Length||save.questState[save.storyTracked]==2)save.storyTracked=-1;
            foreach(var s in spots)if(s&&s.kind==SpotKind.Checkpoint)racePoints.Add(s);
            racePoints.Sort((a,b)=>a.contentId.CompareTo(b.contentId));
            foreach(var s in racePoints)s.gameObject.SetActive(false);
            RefreshCollectibles();
        }
        bool QuestAvailable(Quest q)=>save.questState[q.id]==0&&(q.requiredCrew==0||q.requiredCrew==save.crew)&&(q.previous<0||save.questState[q.previous]==2);
        int PersistentProgress(Quest q)
        {
            switch(q.eventKey)
            {
                case "home_visit":return save.homeVisited?1:0;
                case "home_items":return Mathf.Max(0,FurnitureCount()-1);
                case "home_expand":return save.homeExpanded?1:0;
                case "club_open":return ClubOwned?1:0;
                case "club_stations":return save.clubStations;
                case "club_staff":return save.clubStaff;
                case "club_floor":return save.clubFloor2?1:0;
                case "courier_runs":return save.courierRuns;
                case "speed_points":return save.speedTraining;
                default:return save.questProgress[q.id];
            }
        }
        bool QuestReady(Quest q)=>save.questState[q.id]==1&&PersistentProgress(q)>=q.count;
        string QName(Quest q)=>L(q.ru,q.en);
        string PName(int i)=>i>=0&&i<PeopleRu.Length?L(PeopleRu[i],PeopleEn[i]):L("Житель","Resident");
        string CrewName(int crew)=>crew==1?L("Северные","North crew"):crew==2?L("Заводские","Factory crew"):crew==3?L("Дружина","Patrol"):L("Независимый","Independent");
        void StoryEvent(string key)
        {
            if(save.questState==null)return;
            bool changed=false;
            foreach(var q in Quests)if(save.questState[q.id]==1&&q.eventKey==key&&save.questProgress[q.id]<q.count)
            {
                save.questProgress[q.id]++;changed=true;
                if(QuestReady(q))Notify(L("Задание выполнено — вернись: ","Task done — return to ")+PName(q.npc));
            }
            if(changed)save.Store();
        }
        void AcceptQuest(Quest q)
        {
            if(!QuestAvailable(q))return;
            save.questState[q.id]=1;save.questProgress[q.id]=0;save.storyTracked=q.id;
            if(q.eventKey=="choose"&&save.crew>0)save.questProgress[q.id]=1;
            if(q.eventKey=="gym"&&save.gym>=gymUpgrades.Length)save.questProgress[q.id]=1;
            save.Store();RefreshCollectibles();audioBus.UI(DistrictAudio.Sound.QuestStart);Notify(L("Новое задание: ","New quest: ")+QName(q));World();
        }
        void CompleteQuest(Quest q)
        {
            if(!QuestReady(q))return;
            save.questState[q.id]=2;
            if(save.storyTracked==q.id)save.storyTracked=-1;
            if(q.side==1)save.crewTrust+=q.trust;else if(q.side==2)save.neighborhoodTrust+=q.trust;else if(q.side==3)save.clubTrust+=q.trust;
            else save.neighborhoodTrust+=q.trust;
            RefreshCollectibles();Result(q.money,q.xp,q.trust,QName(q),false);audioBus.UI(DistrictAudio.Sound.QuestDone);
        }
        void Talk(int npc)
        {
            audioBus.At(DistrictAudio.Sound.Dialogue,motor.transform.position,.65f);
            StoryEvent("meet_"+npc);
            var choices=new List<(string,Action)>();
            var available=new List<Quest>();
            foreach(var q in Quests)if(q.npc==npc&&(QuestAvailable(q)||save.questState[q.id]==1))available.Add(q);
            var tracked=Tracked();
            available.Sort((a,b)=>
            {
                int Rank(Quest q)=>q==tracked?0:QuestReady(q)?1:(q.id<9||q.id>=24&&q.id<=31)?2:3;
                int rank=Rank(a).CompareTo(Rank(b));return rank!=0?rank:a.id.CompareTo(b.id);
            });
            foreach(var q in available)
            {
                if(choices.Count>=3)break;
                Quest selected=q;
                choices.Add(((QuestReady(q)?"✓ ":save.questState[q.id]==1?"• ":"! ")+QName(q),()=>QuestDialog(selected)));
            }
            if(available.Count>3&&npc!=5)choices.Add((L("ВСЕ ЗАДАНИЯ","ALL QUESTS"),()=>NpcQuests(npc,0)));
            if(npc==5)choices.Add((L("ВЫБРАТЬ КОМПАНИЮ","CHOOSE A CREW"),CrewDialog));
            if(npc==3&&choices.Count<4)choices.Add((L("ЧТО СЛУЧИЛОСЬ?","WHAT HAPPENED?"),()=>ConflictDialog(npc)));
            if(npc==0&&choices.Count<4)choices.Add((L("КТО ЕСТЬ КТО?","WHO IS WHO?"),()=>Window(L("ДВОР 78","YARD 78"),L("Северные собираются у юго-западных гаражей. Заводские тренируются в северном парке. Дружина хочет спокойных улиц. У тебя всегда есть выбор.","North gathers by the southwest garages. Factory trains in the northern park. The patrol wants safe streets. Your choice is yours."),(L("НАЗАД","BACK"),()=>Talk(npc)))));
            choices.Add((L("УЙТИ","LEAVE"),World));
            string body=choices.Count>1?L("Привет. Есть дело, если хочешь помочь.","Hi. I've got something if you'd like to help."):L("Хорошего дня! Загляни позже.","Have a good day. Come back later.");
            Window(PName(npc),body,choices.ToArray());
        }
        void NpcQuests(int npc,int page)
        {
            var list=new List<Quest>();foreach(var q in Quests)if(q.npc==npc&&(QuestAvailable(q)||save.questState[q.id]==1))list.Add(q);
            int pages=Mathf.Max(1,Mathf.CeilToInt(list.Count/3f));page=Mathf.Clamp(page,0,pages-1);
            var actions=new List<(string,Action)>();
            for(int i=page*3;i<Mathf.Min(list.Count,page*3+3);i++){Quest q=list[i];actions.Add((QName(q),()=>QuestDialog(q)));}
            if(pages>1)actions.Add((L("ЕЩЁ","MORE")+" "+(page+1)+"/"+pages,()=>NpcQuests(npc,(page+1)%pages)));
            actions.Add((L("НАЗАД","BACK"),()=>Talk(npc)));Window(PName(npc),L("Выбери задание","Choose a quest"),actions.ToArray());
        }
        void ConflictDialog(int npc)
        {
            if(save.conflictChoice>0){Window(L("АРКАДИЙ","ARKADY"),save.conflictChoice==1?L("Ты предложил общий турнир. Ребята согласились встретиться на площадке.","You proposed a joint tournament. The crews agreed to meet on the court."):L("Ты предложил сперва выслушать обе стороны. Теперь они готовы разговаривать.","You suggested hearing both sides. Now they are ready to talk."),(L("НАЗАД","BACK"),()=>Talk(npc)));return;}
            Window(L("СПОР ДВУХ КОМПАНИЙ","TWO CREWS"),L("Северные и Заводские не могут поделить площадку. Ренат считает, что его ребят не слушают. Гена хочет доказать своё мастерство. Что предложишь?","North and Factory disagree over the court. Renat feels ignored; Gena wants to prove his skill. What do you suggest?"),(L("ОБЩИЙ ТУРНИР","JOINT TOURNAMENT"),()=>ResolveConflict(1,npc)),(L("ВЫСЛУШАТЬ ОБЕ СТОРОНЫ","HEAR BOTH SIDES"),()=>ResolveConflict(2,npc)),(L("НЕ ВМЕШИВАТЬСЯ","STAY OUT"),()=>Talk(npc)));
        }
        void ResolveConflict(int choice,int npc)
        {
            if(save.conflictChoice==0){save.conflictChoice=choice;if(choice==1)save.clubTrust+=15;else save.neighborhoodTrust+=15;save.Store();}ConflictDialog(npc);
        }
        void QuestDialog(Quest q)
        {
            string body=L(q.bodyRu,q.bodyEn)+"\n\n"+L("Награда: ","Reward: ")+q.money+" ₽ · "+q.xp+" XP";
            if(QuestReady(q))Window(QName(q),L("Отлично, ты справился! ","Great work! ")+body,(L("ПОЛУЧИТЬ НАГРАДУ","CLAIM REWARD"),()=>CompleteQuest(q)),(L("НАЗАД","BACK"),()=>Talk(q.npc)));
            else if(save.questState[q.id]==1)Window(QName(q),body+"\n"+Mathf.Min(q.count,PersistentProgress(q))+"/"+q.count,(L("ОТСЛЕЖИВАТЬ","TRACK"),()=>{save.storyTracked=q.id;save.Store();World();}),(L("НАЗАД","BACK"),()=>Talk(q.npc)));
            else Window(QName(q),body,(L("ПРИНЯТЬ","ACCEPT"),()=>AcceptQuest(q)),(L("НАЗАД","BACK"),()=>Talk(q.npc)));
        }
        void CrewDialog()
        {
            if(save.crew>0){Window(L("ТВОЯ КОМПАНИЯ","YOUR CREW"),CrewName(save.crew)+"\n"+L("Уважение компании: ","Crew trust: ")+save.crewTrust+"\n"+L("Доверие жителей: ","Neighborhood trust: ")+save.neighborhoodTrust+"\n"+L("Доверие клуба: ","Club trust: ")+save.clubTrust,(L("НАЗАД","BACK"),World));return;}
            Window(L("ТВОЙ ВЫБОР","YOUR CHOICE"),L("Северные ценят взаимопомощь. Заводские — спортивное мастерство. Дружина — спокойствие двора. Выбор влияет на бонусы повторяемых занятий.","North values helping others. Factory values athletic skill. The patrol values safe streets. Your choice changes activity bonuses."),
                (L("СЕВЕРНЫЕ","NORTH"),()=>ChooseCrew(1)),(L("ЗАВОДСКИЕ","FACTORY"),()=>ChooseCrew(2)),(L("ДРУЖИНА","PATROL"),()=>ChooseCrew(3)),(L("ПОКА НЕТ","NOT YET"),World));
        }
        void ChooseCrew(int crew)
        {
            if(save.crew!=0)return;
            save.crew=crew;save.crewTrust+=15;StoryEvent("choose");save.Store();Notify(CrewName(crew));World();
        }
        void OpenJournalButton(){if(mode==Mode.World&&!jobSpot&&!raceRunning)StoryJournal();}
        void StoryJournal()=>JournalPage(0);
        void JournalPage(int page)
        {
            var list=new List<Quest>();foreach(var q in Quests)if(save.questState[q.id]==1||QuestAvailable(q))list.Add(q);
            list.Sort((a,b)=>{int x=(save.questState[b.id]==1?1:0).CompareTo(save.questState[a.id]==1?1:0);return x!=0?x:a.id.CompareTo(b.id);});
            int pages=Mathf.Max(1,Mathf.CeilToInt(list.Count/3f));page=Mathf.Clamp(page,0,pages-1);
            var actions=new List<(string,Action)>();
            for(int i=page*3;i<Mathf.Min(list.Count,page*3+3);i++)
            {
                Quest q=list[i];actions.Add(((QuestReady(q)?"✓ ":save.questState[q.id]==1?Mathf.Min(q.count,PersistentProgress(q))+"/"+q.count+" ":"! ")+QName(q),()=>JournalDetail(q,page)));
            }
            if(pages>1)actions.Add((L("СТРАНИЦА ","PAGE ")+(page+1)+"/"+pages+" →",()=>JournalPage((page+1)%pages)));
            actions.Add((L("НАЗАД","BACK"),World));
            int done=0,total=0;foreach(var q in Quests){if(q.requiredCrew!=0&&q.requiredCrew!=save.crew)continue;total++;if(save.questState[q.id]==2)done++;}
            Window(L("ЖУРНАЛ","JOURNAL"),L("Завершено: ","Completed: ")+done+"/"+total+"  ·  "+CrewName(save.crew)+"\n"+L("Выбери задание, чтобы узнать цель или включить навигацию.","Select a quest for its goal and navigation."),actions.ToArray());
        }
        void JournalDetail(Quest q,int page)
        {
            Window(QName(q),PName(q.npc)+"\n"+L(q.bodyRu,q.bodyEn),(L("ОТСЛЕЖИВАТЬ","TRACK"),()=>{save.storyTracked=q.id;save.Store();World();}),(L("НАЗАД","BACK"),()=>JournalPage(page)));
        }
        Quest Tracked()
        {
            if(save.storyTracked>=0&&save.storyTracked<Quests.Length)
            {
                var q=Quests[save.storyTracked];if(save.questState[q.id]==1||QuestAvailable(q))return q;
            }
            foreach(var q in Quests)if((q.id<9||q.id>=24&&q.id<=31)&&(save.questState[q.id]==1||QuestAvailable(q)))return q;
            foreach(var q in Quests)if(save.questState[q.id]==1)return q;
            return null;
        }
        string StoryHud()
        {
            var q=Tracked();if(q==null)return L("Район свободен — ставь рекорды!","The yard is yours — set records!");
            if(save.questState[q.id]==0)return L("Поговори: ","Talk to ")+PName(q.npc);
            if(QuestReady(q))return L("Вернись: ","Return to ")+PName(q.npc);
            return QName(q)+"  "+Mathf.Min(q.count,PersistentProgress(q))+"/"+q.count;
        }
        DistrictSpot FindContent(SpotKind kind,int id=-1)
        {
            foreach(var s in spots)if(s&&s.gameObject.activeInHierarchy&&s.kind==kind&&(id<0||s.contentId==id))return s;return null;
        }
        DistrictSpot StoryGoal()
        {
            var q=Tracked();if(q==null)return null;
            if(save.questState[q.id]==0||QuestReady(q))return FindContent(SpotKind.Quest,q.npc);
            string key=q.eventKey;
            if(key.StartsWith("meet_"))return FindContent(SpotKind.Quest,int.Parse(key.Substring(5)));
            if(key.StartsWith("collect_"))return FindContent(SpotKind.Collectible,int.Parse(key.Substring(8)));
            if(key.StartsWith("job"))return FindContent(SpotKind.Job);
            if(key=="train"||key=="perfect")return FindContent(SpotKind.Pullups);
            if(key=="sport_Weights")return FindContent(SpotKind.Weights);
            if(key=="win")return FindContent(SpotKind.Arena);
            if(key=="gym")return FindContent(SpotKind.Upgrade);
            if(key=="race")return FindContent(SpotKind.Race);
            if(key=="domino")return FindContent(SpotKind.Domino);
            if(key=="memory")return FindContent(SpotKind.Memory);
            if(key=="reaction")return FindContent(SpotKind.Reaction);
            if(key=="choose")return FindContent(SpotKind.Crew);
            if(key=="home_visit")return FindContent(SpotKind.ApartmentEntry);
            if(key=="home_items")return FindContent(SpotKind.Furniture);
            if(key=="home_expand")return FindContent(SpotKind.HomeExpansion);
            if(key=="club_open")return FindContent(SpotKind.ClubOffice);
            if(key=="club_stations")return FindContent(SpotKind.ClubEquipment);
            if(key=="club_staff")return FindContent(SpotKind.ClubStaff);
            if(key=="club_floor")return FindContent(SpotKind.ClubFloor);
            if(key=="speed_points")return FindContent(SpotKind.Speed);
            if(key=="courier_runs")return FindContent(SpotKind.Courier,save.courierTarget>0?save.courierTarget-1:0);
            return FindContent(SpotKind.Quest,q.npc);
        }
        void UpdateStoryMarkers()
        {
            foreach(var s in spots)if(s&&s.kind==SpotKind.Quest)
            {
                bool available=false,ready=false;
                foreach(var q in Quests)if(q.npc==s.contentId){available|=QuestAvailable(q);ready|=QuestReady(q);}
                if(!s.contentMarker)continue;
                var label=s.contentMarker.GetComponent<TextMesh>();
                string value=(ready?"✓ ":available?"! ":"")+s.Name(en);
                if(label&&label.text!=value)label.text=value;
                var billboard=s.contentMarker.GetComponent<DistrictBillboard>();
                if(billboard)billboard.showWhenDistant=available||ready;
                if(!s.contentMarker.activeSelf)s.contentMarker.SetActive(true);
            }
        }
        void RefreshCollectibles()
        {
            foreach(var s in spots)if(s&&s.kind==SpotKind.Collectible)
            {
                bool active=false;foreach(var q in Quests)if(q.eventKey=="collect_"+s.contentId&&save.questState[q.id]==1&&!QuestReady(q)){active=true;break;}
                s.gameObject.SetActive(active);
            }
        }
        bool InteractDistrictContent(DistrictSpot spot)
        {
            switch(spot.kind)
            {
                case SpotKind.Quest:Talk(spot.contentId);return true;
                case SpotKind.Crew:CrewDialog();return true;
                case SpotKind.Journal:StoryJournal();return true;
                case SpotKind.Contract:ContractsMenu();return true;
                case SpotKind.Collectible:
                    StoryEvent("collect_"+spot.contentId);save.collections++;save.Store();RefreshCollectibles();Notify(L("Найдено: ","Found: ")+L(ItemRu[spot.contentId],ItemEn[spot.contentId]));audioBus.Play(audioBus.success);return true;
                case SpotKind.Domino:BeginTable(TableGame.Domino);return true;
                case SpotKind.Memory:BeginTable(TableGame.Memory);return true;
                case SpotKind.Reaction:BeginTable(TableGame.Reaction);return true;
                case SpotKind.Race:RaceIntro();return true;
                case SpotKind.Checkpoint:return true;
                default:return false;
            }
        }
        void RaceIntro()
        {
            Window(L("ЗАБЕГ ПО РАЙОНУ","YARD RACE"),L("Пробеги через 8 отметок за 55 секунд. Беги с Shift на ПК или двигайся джойстиком. Рекорд сохраняется.","Run through 8 checkpoints in 55 seconds. Use Shift on PC or the joystick. Your record is saved.")+"\n"+(save.bestRaceMs>0?L("Рекорд: ","Record: ")+(save.bestRaceMs/1000f).ToString("F1")+" s":""),
                (L("СТАРТ","START"),StartRace),(L("НАЗАД","BACK"),World));
        }
        void StartRace()
        {
            if(!PrepareRaceRoute()){World();Notify(L("Маршрут недоступен — попробуй подойти к старту","Route unavailable — move closer to the start"));return;}
            World();raceRunning=true;raceIndex=0;raceStart=Time.time;UpdateRaceMarkers();
        }
        // Validate every leg once before starting the timer. Markers do not contribute collision geometry.
        bool PrepareRaceRoute()
        {
            if(racePoints.Count!=8)return false;
            if(!NavMesh.SamplePosition(motor.transform.position,out NavMeshHit origin,2f,NavMesh.AllAreas))return false;
            var path=new NavMeshPath();Vector3 previous=origin.position;
            var positions=new Vector3[racePoints.Count];
            for(int i=0;i<racePoints.Count;i++)
            {
                var point=racePoints[i];
                if(!NavMesh.SamplePosition(point.transform.position,out NavMeshHit hit,1.2f,NavMesh.AllAreas)||
                   !NavMesh.CalculatePath(previous,hit.position,NavMesh.AllAreas,path)||path.status!=NavMeshPathStatus.PathComplete)
                {
                    Debug.LogWarning("[District78] Unreachable race checkpoint "+(i+1));return false;
                }
                positions[i]=hit.position;previous=hit.position;
            }
            for(int i=0;i<racePoints.Count;i++)
            {
                racePoints[i].transform.position=positions[i];
                foreach(var collider in racePoints[i].GetComponentsInChildren<Collider>(true))collider.enabled=false;
            }
            return true;
        }
        DistrictSpot RaceGoal()=>raceRunning&&raceIndex<racePoints.Count?racePoints[raceIndex]:null;
        string RaceHud()=>L("ЗАБЕГ ","RACE ")+raceIndex+"/"+racePoints.Count+"  ·  "+Mathf.Max(0,Mathf.CeilToInt(55-(Time.time-raceStart)))+" s";
        void UpdateRaceMarkers(){for(int i=0;i<racePoints.Count;i++)racePoints[i].gameObject.SetActive(raceRunning&&i==raceIndex);}
        void CancelRace(){raceRunning=false;UpdateRaceMarkers();Notify(L("Забег отменён","Race cancelled"));}
        bool RaceReached(DistrictSpot goal)
        {
            Vector3 delta=motor.transform.position-goal.transform.position;
            if(Mathf.Abs(delta.y)>1.2f)return false;
            delta.y=0;return delta.sqrMagnitude<=1.85f*1.85f;
        }
        void TickDistrictActivities()
        {
            if(raceRunning&&mode==Mode.World)
            {
                float elapsed=Time.time-raceStart;
                if(elapsed>55){raceRunning=false;UpdateRaceMarkers();Notify(L("Время вышло — попробуй ещё!","Time is up — try again!"));return;}
                var goal=RaceGoal();
                if(goal&&RaceReached(goal))
                {
                    raceIndex++;audioBus.Play(audioBus.click);UpdateRaceMarkers();
                    if(raceIndex>=racePoints.Count)
                    {
                        raceRunning=false;UpdateRaceMarkers();int ms=Mathf.RoundToInt(elapsed*1000);
                        if(save.bestRaceMs<=0||ms<save.bestRaceMs)save.bestRaceMs=ms;
                        save.races++;StoryEvent("race");DailyProgress(0);Result(60+(save.crew==2?20:0),55,8,L("ФИНИШ!","FINISH!"),false);
                    }
                }
            }
            if(tableGame==TableGame.Reaction&&mode==Mode.Menu)
            {
                if(!reactionReady&&Time.unscaledTime>=reactionCue){reactionReady=true;description.text=L("ЗЕЛЁНЫЙ! НАЖМИ!","GREEN! PRESS!");description.color=new Color(.13f,.62f,.22f);}
                if(Time.unscaledTime>reactionDeadline)ReactionAnswer(false);
            }
        }
        void BeginTable(TableGame game)
        {
            Window(game==TableGame.Domino?L("ДОМИНО","DOMINO"):game==TableGame.Memory?L("ПАМЯТЬ","MEMORY"):L("РЕАКЦИЯ","REACTION"),
                game==TableGame.Domino?L("28 костяшек, по 7 на руки. Приставляй совпадающие числа к любому концу цепочки. Если хода нет — тяни из базара. Побеждает тот, кто первым избавится от костяшек.","28 tiles, seven each. Match either open end. Draw when blocked. First to empty their hand wins."):game==TableGame.Memory?L("Запомни порядок цветов. Первый раз три цвета, затем пять. Нажми ГОТОВ и повтори.","Memorize the colors. Three on your first win, then five. Press READY and repeat."):L("Дождись зелёного сигнала. Нажми после него, но не раньше. 3 из 5 точных реакций.","Wait for green. Press after it, not before. Three of five timely reactions."),
                (L("ИГРАТЬ","PLAY"),()=>{tableGame=game;tableRound=tableScore=0;if(game==TableGame.Domino)StartRealDomino();else if(game==TableGame.Memory)MemoryPreview();else ReactionRound();}),(L("НАЗАД","BACK"),World));
        }
        void CancelTableActivity(){tableGame=TableGame.None;reactionReady=false;}
        string Symbol(int i)=>en?new[]{"RED","YELLOW","GREEN"}[i]:new[]{"КРАСНЫЙ","ЖЁЛТЫЙ","ЗЕЛЁНЫЙ"}[i];
        void MemoryPreview()
        {
            memorySequence=new int[save.memoryWins==0?3:5];for(int i=0;i<memorySequence.Length;i++)memorySequence[i]=UnityEngine.Random.Range(0,3);
            memoryIndex=0;string sequence="";foreach(int i in memorySequence)sequence+=Symbol(i)+"  ";
            Window(L("ЗАПОМНИ","MEMORIZE"),sequence+"\n"+L("Когда готов — повтори комбинацию.","When ready, repeat the sequence."),(L("ГОТОВ","READY"),MemoryRound),(L("ВЫЙТИ","EXIT"),World));
        }
        void MemoryRound()
        {
            Window(L("ПОВТОРИ","REPEAT"),L("Цвет ","Color ")+(memoryIndex+1)+"/"+memorySequence.Length,(Symbol(0),()=>MemoryAnswer(0)),(Symbol(1),()=>MemoryAnswer(1)),(Symbol(2),()=>MemoryAnswer(2)),(L("ВЫЙТИ","EXIT"),World));
            Color[] colors={new Color(1,.54f,.48f),new Color(1,.9f,.40f),new Color(.49f,1,.48f)};
            for(int i=0;i<3;i++){options[i].targetGraphic.color=colors[i];}
        }
        void MemoryAnswer(int value)
        {
            if(tableGame!=TableGame.Memory||memoryIndex>=memorySequence.Length)return;
            if(value!=memorySequence[memoryIndex]){EndTable(false);return;}
            memoryIndex++;audioBus.Play(audioBus.click);if(memoryIndex>=memorySequence.Length)EndTable(true);else MemoryRound();
        }
        void ReactionRound()
        {
            reactionReady=false;reactionCue=Time.unscaledTime+UnityEngine.Random.Range(.9f,2.3f);reactionDeadline=reactionCue+.9f;
            Window(L("РЕАКЦИЯ","REACTION"),L("Жди зелёного сигнала…","Wait for green…")+"\n"+(tableRound+1)+"/5  ·  "+tableScore+"/3",(L("НАЖАТЬ","PRESS"),()=>ReactionAnswer(reactionReady&&Time.unscaledTime<=reactionDeadline)),(L("ВЫЙТИ","EXIT"),World));
            description.color=new Color(.72f,.13f,.12f);
        }
        void ReactionAnswer(bool success)
        {
            if(tableGame!=TableGame.Reaction)return;
            if(success)tableScore++;tableRound++;audioBus.Play(success?audioBus.success:audioBus.hit);
            if(tableRound>=5)EndTable(tableScore>=3);else ReactionRound();
        }
        void EndTable(bool success)
        {
            var game=tableGame;CancelTableActivity();
            if(!success){Window(L("ПОПРОБУЙ ЕЩЁ","TRY AGAIN"),L("Не получилось в этот раз. Попробуй снова!","Not this time. Try again!"),(L("ЕЩЁ РАЗ","RETRY"),()=>BeginTable(game)),(L("ВО ДВОР","BACK TO YARD"),World));return;}
            if(game==TableGame.Domino){save.dominoWins++;StoryEvent("domino");DailyProgress(1);}
            else if(game==TableGame.Memory){save.memoryWins++;StoryEvent("memory");DailyProgress(1);}
            else if(game==TableGame.Reaction){save.reactionWins++;StoryEvent("reaction");DailyProgress(1);}
            Result(35+(save.crew==3?15:0),30,5,L("ОТЛИЧНАЯ РАБОТА!","GREAT JOB!"),false);
        }
        void ResetContracts()
        {
            string date=DateTime.UtcNow.ToString("yyyy-MM-dd");
            if(save.contractDate==date)return;save.contractDate=date;save.dailyContractMask=0;save.Store();
        }
        // Bits 0-2: achieved; bits 3-5: claimed. Daily tasks reset by UTC date.
        void DailyProgress(int bit){ResetContracts();save.dailyContractMask|=1<<bit;save.Store();}
        void ContractsMenu()
        {
            ResetContracts();
            var actions=new List<(string,Action)>();
            string[] ru={"Пробеги маршрут","Выиграй мини-игру","Закончи подработку"};
            string[] eng={"Finish a race","Win a mini-game","Finish a job"};
            for(int i=0;i<3;i++){int index=i;bool done=(save.dailyContractMask&(1<<i))!=0,claimed=(save.dailyContractMask&(1<<(i+3)))!=0;actions.Add(((claimed?"✓ ":done?"+ ":"• ")+L(ru[i],eng[i]),()=>ClaimContract(index)));}
            actions.Add((L("НАЗАД","BACK"),World));
            Window(L("ДЕЛА НА СЕГОДНЯ","DAILY CONTRACTS"),L("Три ежедневных дела. Каждое приносит 50 ₽ и 40 XP. Возвращайся за наградой после выполнения.","Three daily tasks. Each awards 50 RUB and 40 XP. Return to claim."),actions.ToArray());
        }
        void ClaimContract(int i)
        {
            ResetContracts();
            if((save.dailyContractMask&(1<<i))==0||(save.dailyContractMask&(1<<(i+3)))!=0){Notify(L("Пока нет новой награды","No new reward yet"));ContractsMenu();return;}
            save.dailyContractMask|=1<<(i+3);save.contracts++;Result(50,40,5,L("ДЕЛО ДНЯ","DAILY CONTRACT"),false);
        }
    }
}
