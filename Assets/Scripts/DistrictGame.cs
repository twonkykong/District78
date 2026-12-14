using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

namespace District78
{
    public sealed partial class DistrictGame : MonoBehaviour
    {
        public int sceneRevision;
        public DistrictMotor motor;
        public DistrictActor rival;
        public DistrictAds ads;
        public DistrictAudio audioBus;
        public DistrictSpot[] spots;
        public Transform arenaPlayer, arenaRival, spawn;
        public RectTransform modal, hud, mobile, combatControls, aimBar, marker, greenZone;
        public Text title, description, stats, objective, prompt, toast, fightStats, timingText, interactLabel;
        public Button[] options;
        public Text[] optionLabels;
        public Slider playerHp, enemyHp;
        public Button interact, attackButton, guardButton, dodgeButton, menuButton, sprintButton;
        public Text sprintLabel,speedLabel;
        public Text menuLabel, attackLabel, guardLabel, dodgeLabel;
        public RectTransform energyFill, modalCard, menuBrand, objectivePointer;
        public Image modalBackdrop, cardBackground;
        public Sprite darkCardSprite,lightCardSprite;
        public GameObject promptPlate;
        public DistrictRewardFlash rewardFlash;
        public RectTransform settingsPanel;
        public GameObject modalHeader;
        public Slider musicSlider, sfxSlider;
        public Text musicValue, sfxValue, musicCaption, sfxCaption;
        public Text brandCaption, objectiveDistance, levelBadge, powerStats, reputationStats, energyStats, questHeading;
        public RectTransform objectiveArrow;
        public Renderer[] gymUpgrades;
        DistrictSave save;
        DistrictSpot nearest, activeSpot;
        enum Mode { World, Menu, Training, Fight, Result }
        Mode mode;
        bool en, touch, started, guardHeld;
        bool controlsOverride, adWasBusy;
        int reps, perfect, stage, foe, rewardMoney, rewardXP, rewardRep;
        float trainingClock, target, phase, health, enemyHealth, maxEnemy, nextEnemy, nextPunch, evadeUntil, stepAt, toastUntil, boostUntil;
        Vector3 returnPoint;
        DistrictSpot jobSpot;
        Vector3[] cargoStarts;
        Transform carried;
        int delivered;
        int workKind;
        Transform[] workItems;
        Transform workDestination;
        float workFinish,restAvailable;
        bool workBusy;
        enum WorkMotion { None, CleanOrRepair, ApproachPickup, Pickup, ApproachDrop, Drop }
        WorkMotion workMotion;
        Transform workTarget;
        Vector3 workFrom,workTo;
        Quaternion workFromRotation;
        float workStart;
        float hitAt, enemyHitAt, repDoneAt;
        bool pendingVictory, pendingHit, pendingEnemyHit;
        Vector3 trainingEntry, equipmentStart;
        Quaternion equipmentRotation;
        readonly string[] foeRu = {"Витёк","Рыжий","Сева","Борис","Кабан","Стас"};
        readonly string[] foeEn = {"Vitya","Red","Seva","Boris","Tank","Stas"};
        readonly int[] foeStrength = {18,35,60,95,145,220};
        string L(string ru,string eng) => en ? eng : ru;
        void Awake()
        {
#if YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
            if(!YG.YG2.isSDKEnabled){YG.YG2.onGetSDKData+=DeferredInit;enabled=false;return;}
#endif
            InitializeGame();
        }
 #if YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
        void DeferredInit(){YG.YG2.onGetSDKData-=DeferredInit;InitializeGame();if(save!=null){enabled=true;SDKReady();}}
#endif
        void InitializeGame()
        {
            if(sceneRevision!=22 || !modalCard || !settingsPanel || !musicSlider || !sfxSlider)
            {
                Debug.LogError("[District78] Scene data is outdated. Run Setup Full Project in the Editor.");enabled=false;return;
            }
            Application.targetFrameRate = 60;
            save = DistrictSave.Load(); InitializePaid(); ads.NoInterstitial=save.noInterstitial; InitializeStories(); InitializeEmpire(); InitializeCollection(); InitializeFinalFeatures(); en = save.language == "en" || (save.language == "" && Application.systemLanguage != SystemLanguage.Russian);
            audioBus.Mix(save.music, save.effects); motor.actor.Shape(save.strength);save.speedTraining=Mathf.Clamp(save.speedTraining,0,DistrictMotor.MaxSpeedTraining);motor.SetSpeedTraining(save.speedTraining);
            touch = Application.isMobilePlatform && !Application.isEditor;
            if(touch) ApplyMobilePerformance();
            ads.Initialized += SDKReady;
            interact.onClick.AddListener(Interact); attackButton.onClick.AddListener(Attack); guardButton.onClick.AddListener(ToggleGuard);
            if(sprintButton)sprintButton.onClick.AddListener(()=>{motor.mobileSprint=!motor.mobileSprint;UpdateSprintButton();});
            dodgeButton.onClick.AddListener(Dodge); menuButton.onClick.AddListener(Menu);if(journalButton)journalButton.onClick.AddListener(OpenJournalButton);if(mapButton)mapButton.onClick.AddListener(OpenDistrictMap);if(collectionButton)collectionButton.onClick.AddListener(OpenCollection);
            rival.gameObject.SetActive(false); RefreshGym();
            started=false; OpenWelcome(); RefreshHud();
        }
        void Start()
        {
            if (ads.Ready) SDKReady();
        }
        void SDKReady()
        {
            if (save==null)return;
            if (save.language == "" && !string.IsNullOrEmpty(ads.Language))
            {
                en = ads.Language != "ru";
                if (!started && mode == Mode.Menu) { if(settingsPanel && settingsPanel.gameObject.activeSelf) Settings(); else OpenWelcome(); }
            }
            if (!controlsOverride && ads.HasDeviceInfo) { touch=ads.TouchDevice; if(touch)ApplyMobilePerformance(); ApplyControls(); }
            PaidReady();
            ads.MarkReady();
            if (mode == Mode.World && started) ads.Gameplay(true);
        }
        void OnDestroy() {
#if YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
            YG.YG2.onGetSDKData-=DeferredInit;
#endif
            DisposePaid(); ReleaseLanguageArt(); if (ads) ads.Initialized -= SDKReady; }
        void OnApplicationPause(bool paused) { if(motor)ResetPlayerInput(); if(save==null)return; if (paused) { save.Store(); ads.Gameplay(false); } else if (mode == Mode.World || mode == Mode.Training || mode == Mode.Fight) ads.Gameplay(true); }
        void OnApplicationFocus(bool focus) { if(motor)ResetPlayerInput(); if(save==null)return; if (!focus) { if (save != null) save.Store(); if (ads) ads.Gameplay(false); } else if (ads && !ads.Busy && (mode == Mode.World || mode == Mode.Training || mode == Mode.Fight)) ads.Gameplay(true); }
        void Update()
        {
            TickPaid();
            if (ads.Busy != adWasBusy) { adWasBusy=ads.Busy; motor.SetInputBlocked(adWasBusy); ResetPlayerInput(); }
            if (ads.Busy || !started && mode != Mode.Menu) return;
            if(!started && mode==Mode.Menu && settingsPanel && !settingsPanel.gameObject.activeSelf && (layoutWidth!=Screen.width||layoutHeight!=Screen.height))LayoutMenu(true);
            if(started && mode==Mode.Menu && Input.GetKeyDown(KeyCode.Escape)){World();return;}
            if (!controlsOverride && !ads.HasDeviceInfo && !Application.isEditor && !touch && Input.touchCount > 0) { touch = true; ApplyMobilePerformance(); ApplyControls(); }
            if (Time.unscaledTime > toastUntil && toast) toast.text = "";
            TickDistrictActivities(); TickEmpire(); TickCollection(); TickFinalFeatures();
            if (mode == Mode.World)
            {
                save.energy = Mathf.Min(100, save.energy + Time.deltaTime * .15f);
                if(jobSpot)UpdateJob();else FindSpot();
                if (Input.GetKeyDown(KeyCode.E)) Interact();
                if (Input.GetKeyDown(KeyCode.Escape)){if(jobSpot)CancelJob();else if(raceRunning)CancelRace();else Menu();}
                if (motor.Velocity.magnitude > .8f && Time.time >= stepAt) { stepAt = Time.time + Mathf.Clamp(1.7f/motor.Velocity.magnitude,.18f,.45f); audioBus.Footstep(motor.transform.position); }
                if (motor.transform.position.y < -8){if(motor.interior)LeaveStairwell();else{if(motor.riding)DismountBike();motor.Teleport(spawn.position);}}
            }
            else if (mode == Mode.Training)
            {
                if(repDoneAt>0 && Time.time>=repDoneAt){repDoneAt=0;FinishSet();return;}
                trainingClock += Time.deltaTime;
                float tempo=activeSpot.kind==SpotKind.Speed?1.05f:activeSpot.kind==SpotKind.Rope?1.12f:activeSpot.kind==SpotKind.Bag?1.35f:activeSpot.kind==SpotKind.Weights ? .48f : .72f;
                phase = Mathf.PingPong(trainingClock*tempo,1);
                marker.anchorMin = marker.anchorMax = new Vector2(phase,.5f); marker.anchoredPosition = Vector2.zero;
                timingText.text = L("ПОДХОД ","SET ") + reps + "/5  •  " + L("ИДЕАЛЬНО ","PERFECT ") + perfect;
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E)) Rep();
                if (Input.GetKeyDown(KeyCode.Escape)) World();
            }
            else if (mode == Mode.Fight)
            {
                if (!touch && Input.GetMouseButtonDown(0) && Input.touchCount == 0 && (UnityEngine.EventSystems.EventSystem.current == null || !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())) Attack();
                if (Input.GetKeyDown(KeyCode.Space)) Dodge();
                motor.guarding = guardHeld || (!touch && (Input.GetMouseButton(1) || Input.GetKey(KeyCode.F)));
                FightTick();
            }
            RefreshHud();
        }
        void FindSpot()
        {
            nearest = null; float best = 3.2f * 3.2f;
            foreach (var s in spots)
            {
                if(!s||!s.gameObject.activeInHierarchy)continue;
                s.markerVisible=false;
                if(s.requiredStory>save.story||s.kind==SpotKind.Checkpoint||s.kind==SpotKind.EntranceStair)continue;
                if(motor.interior&&Mathf.Abs(s.transform.position.y-motor.transform.position.y)>.85f)continue;
                float dist = (s.transform.position - motor.transform.position).sqrMagnitude;
                if (dist < best && ClearInteraction(s.transform.position)) { best = dist; nearest = s; }
            }
            FindNearbyResident();
            if(nearest)nearest.markerVisible=true;
            UpdateStoryMarkers();
            prompt.text = motor.riding ? L("СЛЕЗТЬ","DISMOUNT") + ActionHint : nearest ? nearest.Name(en) + ActionHint : nearResident ? L("ПОГОВОРИТЬ","TALK") + ActionHint : "";
            interact.gameObject.SetActive(touch && (nearest != null||motor.riding||nearResident));
            interactLabel.text = motor.riding?L("СЛЕЗТЬ","DISMOUNT"):!nearest&&nearResident?L("ПОГОВОРИТЬ","TALK"):L("ДЕЙСТВИЕ","INTERACT");
            DistrictSpot goal=null;
            if(save.story<3){SpotKind kind=save.story==0?SpotKind.Trainer:save.story==1?SpotKind.Pullups:SpotKind.Arena;foreach(var s in spots)if(s&&s.kind==kind){goal=s;break;}}
            if(save.story>=3||save.storyTracked>=0){var storyGoal=StoryGoal();if(storyGoal)goal=storyGoal;}
            if(!goal)goal=nearest;
            if(mapWaypoint&&mapWaypoint.gameObject.activeInHierarchy){goal=mapWaypoint;if(Vector3.Distance(motor.transform.position,mapWaypoint.transform.position)<3.2f)mapWaypoint=null;}
            if(raceRunning&&RaceGoal())goal=RaceGoal();
            if(motor.interior)goal=StairwellGoal();
            if(objectivePointer)objectivePointer.gameObject.SetActive(goal!=null);
            if(goal){goal.markerVisible=true;Vector3 delta=goal.transform.position-motor.transform.position;float distance=delta.magnitude;if(!nearest&&!nearResident)prompt.text=goal.Name(en)+"  •  "+Mathf.CeilToInt(distance)+" m";
                if(objectiveDistance)objectiveDistance.text=goal.Name(en)+"  ·  "+Mathf.CeilToInt(distance)+" m";
                SetNavigation(goal.transform,motor.interior?delta:RouteDirection(goal,delta));}
            else SetNavigation(null,Vector3.zero);
            UpdateRadar(goal);
        }
        DistrictSpot routeGoal;
        NavMeshPath cachedRoute;
        Vector3[] routeCorners;
        int routeCorner;
        float nextRouteCheck;
        Vector3 RouteDirection(DistrictSpot goal,Vector3 direct)
        {
            Vector3 position=motor.transform.position;
            if(Mathf.Abs(direct.y)>2.6f)return direct;
            if(direct.sqrMagnitude<9f&&ClearInteraction(goal.transform.position))return direct;
            if(goal!=routeGoal||Time.unscaledTime>=nextRouteCheck)
            {
                routeGoal=goal;nextRouteCheck=Time.unscaledTime+.45f;routeCorners=null;routeCorner=1;
                if(cachedRoute==null)cachedRoute=new NavMeshPath();
                if(NavMesh.SamplePosition(position,out NavMeshHit origin,1.5f,NavMesh.AllAreas)&&
                   NavMesh.SamplePosition(goal.transform.position,out NavMeshHit target,1.2f,NavMesh.AllAreas)&&
                   NavMesh.CalculatePath(origin.position,target.position,NavMesh.AllAreas,cachedRoute)&&
                   cachedRoute.status==NavMeshPathStatus.PathComplete)routeCorners=cachedRoute.corners;
            }
            if(routeCorners!=null&&routeCorners.Length>1)
            {
                while(routeCorner<routeCorners.Length-1)
                {
                    Vector3 toCorner=routeCorners[routeCorner]-position;toCorner.y=0;
                    Vector3 segment=routeCorners[routeCorner]-routeCorners[routeCorner-1];segment.y=0;
                    float progress=Vector3.Dot(position-routeCorners[routeCorner-1],segment)/Mathf.Max(.001f,segment.sqrMagnitude);
                    if(toCorner.sqrMagnitude>2.25f&&progress<.98f)break;
                    routeCorner++;
                }
                Vector3 next=routeCorners[Mathf.Min(routeCorner,routeCorners.Length-1)]-position;next.y=0;
                if(next.sqrMagnitude>.16f)return next;
            }
            return direct;
        }
        bool ClearInteraction(Vector3 position)
        {
            Vector3 start=motor.transform.position+Vector3.up*1.1f;
            Vector3 end=new Vector3(position.x,position.y+1.1f,position.z);
            return !Physics.Linecast(start,end,~(1<<2),QueryTriggerInteraction.Ignore);
        }
        string ActionHint => touch ? "" : "  •  E";
        void ApplyMobilePerformance()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 0;
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.shadowDistance = 12;
            QualitySettings.shadowResolution = ShadowResolution.Low;
            QualitySettings.pixelLightCount = 1;
            QualitySettings.realtimeReflectionProbes = false;
            QualitySettings.lodBias = .65f;
        }
        void ResetPlayerInput() { guardHeld=false; motor.ResetInput(); }
        void ApplyControls()
        {
            ResetPlayerInput();
            motor.touchMode=touch;
            mobile.gameObject.SetActive(touch && (mode == Mode.World || mode == Mode.Fight));
            if(mode!=Mode.World||!touch)motor.mobileSprint=false;
            if(sprintButton)sprintButton.gameObject.SetActive(touch&&mode==Mode.World);UpdateSprintButton();
            if(objectivePointer && mode!=Mode.World)objectivePointer.gameObject.SetActive(false);
            if(mode!=Mode.World)SetNavigation(null,Vector3.zero);
            combatControls.gameObject.SetActive(touch && mode == Mode.Fight);
            interact.gameObject.SetActive(touch && mode == Mode.World && (nearest != null||motor.riding||nearResident));
            menuButton.gameObject.SetActive(mode == Mode.World);
            if(journalButton){journalButton.gameObject.SetActive(mode==Mode.World);journalLabel.text=L("ЗАДАНИЯ","QUESTS");}
            if(mapButton){mapButton.gameObject.SetActive(mode==Mode.World);mapLabel.text=L("РАЙОН","MAP");}
            if(collectionButton)collectionButton.gameObject.SetActive(mode==Mode.World);
            if(radarRoot)radarRoot.gameObject.SetActive(mode==Mode.World);
            menuLabel.text = L("МЕНЮ","MENU"); attackLabel.text = L("УДАР","PUNCH"); guardLabel.text = L("БЛОК","BLOCK"); dodgeLabel.text = L("УХОД","DODGE");
        }
        void UpdateSprintButton()
        {
            if(!sprintButton)return;
            if(sprintLabel)sprintLabel.text=motor.mobileSprint?L("БЕГ: ВКЛ","RUN: ON"):L("БЕГ","RUN");
            if(sprintButton.targetGraphic)sprintButton.targetGraphic.color=motor.mobileSprint?new Color(.54f,1f,.60f):Color.white;
        }
        void World()
        {
            EndTrainingPose(); CancelTableActivity(); HideDominoBoard(); HideAlbumGrid();
            mode = Mode.World; motor.preview=false;motor.trainingView=false; motor.workView=false; LayoutMenu(false); hud.gameObject.SetActive(true); modal.gameObject.SetActive(false); aimBar.gameObject.SetActive(false); fightStats.gameObject.SetActive(false);
            playerHp.gameObject.SetActive(false); enemyHp.gameObject.SetActive(false);
            motor.canMove = true; motor.combat = motor.guarding = guardHeld = false;motor.actor.inFight=false;rival.inFight=false;
            rival.gameObject.SetActive(false); ApplyControls(); save.Store(); if (started) ads.Gameplay(true);
            RefreshHud();
        }
        void Window(string heading, string body, params (string,Action)[] actions)
        {
            EndTrainingPose(); HideDominoBoard(); HideAlbumGrid();
            mode = Mode.Menu; motor.canMove = false; motor.trainingView=false;motor.workView=false;motor.actor.inFight=false;
            foreach(var s in spots)if(s)s.markerVisible=false; LayoutMenu(!started);
            if(settingsPanel)settingsPanel.gameObject.SetActive(false); ads.Gameplay(false); modal.gameObject.SetActive(true);
            aimBar.gameObject.SetActive(false); title.text = heading; description.text = body; audioBus.UI(DistrictAudio.Sound.MenuOpen);
            HideLanguageChoices();
            for (int i=0;i<options.Length;i++)
            {
                options[i].onClick.RemoveAllListeners(); options[i].interactable=true;if(options[i].targetGraphic)options[i].targetGraphic.color=Color.white; bool show = i < actions.Length; options[i].gameObject.SetActive(show);
                if (show) { optionLabels[i].text = actions[i].Item1; ApplyChoiceIcon(i,actions[i].Item1); Action a=actions[i].Item2; options[i].onClick.AddListener(()=>{if(ads.Busy)return;audioBus.UI(DistrictAudio.Sound.MenuSelect);a();}); }
            }
            float panelHeight=Mathf.Clamp(425+actions.Length*75,570,820);
            modalCard.sizeDelta=new Vector2(950,panelHeight);
            ApplyControls();
        }
        int layoutWidth,layoutHeight;
        void LayoutMenu(bool main)
        {
            layoutWidth=Screen.width;layoutHeight=Screen.height;
            if(cardBackground){cardBackground.sprite=main?darkCardSprite:lightCardSprite;cardBackground.color=Color.white;}
            title.color=main?new Color(1,.87f,.64f):new Color(.13f,.18f,.19f);
            description.color=main?new Color(.91f,.86f,.76f):new Color(.13f,.18f,.19f);
            if(modalCard){modalCard.sizeDelta=new Vector2(950,820);modalCard.pivot=new Vector2(.5f,.5f);}
            if(modalHeader)modalHeader.SetActive(true);
            title.rectTransform.anchoredPosition=new Vector2(0,-83);title.rectTransform.sizeDelta=new Vector2(845,96);description.rectTransform.anchoredPosition=new Vector2(0,-183);description.rectTransform.sizeDelta=new Vector2(800,180);description.gameObject.SetActive(true);
            aimBar.anchoredPosition=new Vector2(0,-268);
            for(int i=0;i<options.Length;i++){var rt=(RectTransform)options[i].transform;rt.anchorMin=rt.anchorMax=new Vector2(.5f,1);rt.pivot=new Vector2(.5f,1);rt.sizeDelta=new Vector2(785,66);rt.anchoredPosition=new Vector2(0,-380-i*75);}

            if(modalBackdrop)modalBackdrop.color=main?new Color(.045f,.075f,.085f,.24f):new Color(.035f,.055f,.065f,.74f);
            if(modalCard){bool wide=main&&Screen.width>Screen.height*1.35f;modalCard.anchorMin=modalCard.anchorMax=new Vector2(wide ? .30f : .5f,.5f);modalCard.anchoredPosition=Vector2.zero;}
            if(menuBrand)menuBrand.gameObject.SetActive(main && Screen.width>Screen.height*1.35f);
            RefreshLocalizedBrand();
            motor.preview=main;
        }
        void OpenWelcome()
        {
            Window(L("Айда на район!","District 78: Life Simulator"),L("ОСЕНЬ 1978  /  ТВОЯ ИСТОРИЯ НАЧИНАЕТСЯ ЗДЕСЬ\n\nТренируйся. Найди друзей. Стань чемпионом района.","AUTUMN 1978  /  YOUR STORY STARTS HERE\n\nTrain. Meet friends. Become the neighborhood champion."),
                (save.story>0?L("ПРОДОЛЖИТЬ","CONTINUE"):L("ИГРАТЬ","PLAY"),()=>{started=true;World();}), (L("НАСТРОЙКИ","SETTINGS"),Settings), (L("СТАТИСТИКА","STATS"),Statistics),("",()=>{}));
            ShowLanguageChoices(3,OpenWelcome);
            hud.gameObject.SetActive(false);
        }
        void Menu()
        {
            if(motor.riding)DismountBike();
            if(jobSpot){CancelJob();return;}
            if(raceRunning){CancelRace();return;}
            if(!started){OpenWelcome();return;}
            Window(L("ПАУЗА","PAUSED"),L("Двор ждёт. Весь прогресс сохранён.","Your progress is saved."),
                (L("ПРОДОЛЖИТЬ","RESUME"),World), (L("НАСТРОЙКИ","SETTINGS"),Settings), (L("ЕЩЁ","MORE"),ExtrasMenu),
                (L("ЖУРНАЛ ЗАДАНИЙ","QUEST JOURNAL"),StoryJournal),
                (L("МОБИЛЬНОЕ УПРАВЛЕНИЕ: ","TOUCH CONTROLS: ")+(touch?"ON":"OFF"),()=>{controlsOverride=true;touch=!touch;Menu();}));
        }
        void Settings()
        {
            Window(L("НАСТРОЙКИ","SETTINGS"),L("Настрой звук, язык и графику.","Adjust sound, language and graphics."),
                ("",()=>{}),
                (L("ГРАФИКА: ","GRAPHICS: ")+(QualitySettings.shadows==ShadowQuality.Disable?"LOW":"HIGH"),()=>{QualitySettings.shadows=QualitySettings.shadows==ShadowQuality.Disable?ShadowQuality.All:ShadowQuality.Disable;Settings();}),
                (L("НАЗАД","BACK"),Menu));
            modalCard.sizeDelta=new Vector2(950,820);settingsPanel.gameObject.SetActive(true);
            musicCaption.text=L("МУЗЫКА","MUSIC");sfxCaption.text=L("ЭФФЕКТЫ","EFFECTS");
            musicSlider.onValueChanged.RemoveAllListeners();sfxSlider.onValueChanged.RemoveAllListeners();
            musicSlider.SetValueWithoutNotify(save.music);sfxSlider.SetValueWithoutNotify(save.effects);
            musicValue.text=Mathf.RoundToInt(save.music*100)+"%";sfxValue.text=Mathf.RoundToInt(save.effects*100)+"%";
            musicSlider.onValueChanged.AddListener(v=>{save.music=v;audioBus.Mix(save.music,save.effects);musicValue.text=Mathf.RoundToInt(v*100)+"%";save.Store();});
            sfxSlider.onValueChanged.AddListener(v=>{save.effects=v;audioBus.Mix(save.music,save.effects);sfxValue.text=Mathf.RoundToInt(v*100)+"%";save.Store();});
            for(int i=0;i<3;i++)((RectTransform)options[i].transform).anchoredPosition=new Vector2(0,-530-i*75);
            ShowLanguageChoices(0,Settings);
        }
        void Statistics()
        {
            Window(L("ЛИЧНОЕ ДЕЛО","PLAYER RECORD"),L("Уровень: ","Level: ")+save.Level+"\n"+L("Тренировки: ","Workouts: ")+save.training+"\n"+L("Победы: ","Wins: ")+save.wins+"\n"+L("Репутация: ","Reputation: ")+save.reputation,(L("НАЗАД","BACK"),Menu));
        }
        void Interact()
        {
            if(mode!=Mode.World)return;
            if(motor.riding){DismountBike();return;}
            if(jobSpot){JobInteract();return;}
            if(raceRunning){Notify(L("Беги к следующей отметке","Run to the next checkpoint"));return;}
            if(!nearest){if(nearResident)ChatResident();return;}
            if(!ClearInteraction(nearest.transform.position))return;
            activeSpot=nearest;
            audioBus.UI(DistrictAudio.Sound.Use);if(InteractFinal(nearest)||InteractCollection(nearest)||InteractEmpire(nearest)||InteractDistrictContent(nearest))return;
            switch(nearest.kind)
            {
                case SpotKind.Trainer: Trainer(); break;
                case SpotKind.Arena: Arena(); break;
                case SpotKind.Shop: Shop(); break;
                case SpotKind.Home: Home(); break;
                case SpotKind.Job: Job(); break;
                case SpotKind.Upgrade: Upgrade(); break;
                case SpotKind.Bench: RestBench();break;
                case SpotKind.Board: foreach(var spot in spots)if(spot&&spot.kind==SpotKind.Job){activeSpot=spot;Job();return;}break;
                case SpotKind.Radio: Radio();break;
                case SpotKind.Door: if(activeSpot.door){activeSpot.door.Toggle();audioBus.At(DistrictAudio.Sound.Door,activeSpot.transform.position);}break;
                case SpotKind.Water: Water();break;
                case SpotKind.Newspaper: Newspaper();break;
                case SpotKind.Football: if(activeSpot.ball){audioBus.At(DistrictAudio.Sound.Ball,activeSpot.ball.position);Vector3 direction=motor.transform.forward;activeSpot.ball.AddForce((direction+Vector3.up*.27f)*5,ForceMode.VelocityChange);motor.actor.Gesture("Kick");}break;
                default: TrainingIntro(); break;
            }
        }
        void Trainer()
        {
            if(save.story==0) { save.story=1; save.reputation+=10; save.Store(); }
            Window(L("ТРЕНЕР МИХАЛЫЧ","COACH MIKHALYCH"), save.training==0?L("Для начала сделай пять повторений на турнике. Здесь уважают тех, кто не сдаётся.","Start with five reps at the pull-up bar. We respect people who don't give up."):L("Хорошая работа. Тренируйся, выходи на ринг и улучшай наш зал.","Good work. Train, enter the ring, and help rebuild our gym."),
                (L("ПОНЯЛ","GOT IT"),World));
        }
        void TrainingIntro()
        {
            var name=activeSpot.Name(en);
            Window(name,activeSpot.kind==SpotKind.Speed?L("Пять точных нажатий в ритм бега. Повышает скорость ходьбы и спринта навсегда. Скорость: ","Five timed running intervals. Permanently improves movement speed. Speed: ")+save.speedTraining+"/"+DistrictMotor.MaxSpeedTraining:L("Останови метку в зелёной зоне. Пять повторений за подход. Чем точнее, тем больше силы и опыта.","Stop the marker in the green zone. Five reps per set. Accuracy earns extra stats and XP."),
                (L("ТРЕНИРОВАТЬСЯ","TRAIN"),BeginTraining),
                (L("▶  ×2 СИЛА НА 3 МИН · РЕКЛАМА","▶  ×2 STRENGTH FOR 3 MIN · AD"),()=>ads.Rewarded(ok=>{if(ok){boostUntil=Time.realtimeSinceStartup+180;Notify(L("Ускорение активировано!","Boost activated!"));}else Notify(L("Реклама недоступна","Ad unavailable"));TrainingIntro();})),
                (L("НАЗАД","BACK"),World));
        }
        void BeginTraining()
        {
            reps=perfect=0; stage=0; trainingClock=0; target=.5f; phase=0;repDoneAt=0;
            trainingEntry=motor.transform.position;
            Window(activeSpot.Name(en),L("Поймай зелёную зону!","Hit the green zone!"),(L("ПОВТОРЕНИЕ","REP"),Rep),(L("ЗАКОНЧИТЬ","LEAVE"),World));
            mode=Mode.Training; aimBar.gameObject.SetActive(true); ads.Gameplay(true);
            if(modalBackdrop)modalBackdrop.color=new Color(.025f,.04f,.05f,.10f);
            motor.trainingView=true;modalCard.anchorMin=modalCard.anchorMax=new Vector2(.5f,0);modalCard.pivot=new Vector2(.5f,0);modalCard.anchoredPosition=new Vector2(0,25);modalCard.sizeDelta=new Vector2(950,340);
            if(modalHeader)modalHeader.SetActive(false);title.rectTransform.anchoredPosition=new Vector2(0,-24);title.rectTransform.sizeDelta=new Vector2(845,98);description.gameObject.SetActive(false);aimBar.anchoredPosition=new Vector2(0,-142);
            for(int i=0;i<2;i++){var rt=(RectTransform)options[i].transform;rt.sizeDelta=new Vector2(390,70);rt.anchoredPosition=new Vector2(i==0?-205:205,-248);}
            greenZone.anchorMin=new Vector2(target-.12f,0);greenZone.anchorMax=new Vector2(target+.12f,1);greenZone.offsetMin=greenZone.offsetMax=Vector2.zero;
            if(activeSpot.standPoint){motor.Teleport(activeSpot.standPoint.position);motor.transform.rotation=activeSpot.standPoint.rotation;}
            nextPunch=Time.time;
            VacateClubStation(activeSpot);
            if(activeSpot.equipment){equipmentStart=activeSpot.equipment.position;equipmentRotation=activeSpot.equipment.rotation;}
            motor.actor.BeginExercise(activeSpot);
        }
        void Rep()
        {
            if(mode!=Mode.Training || Time.time<nextPunch || repDoneAt>0)return;
            // Only a short debounce; timing is independent of the animation length.
            nextPunch=Time.time+.22f; float d=Mathf.Abs(phase-target); int gain=d<.06f?5:d<.12f?3:1;
            if(d<.12f)perfect++; if(save.energy<15)gain=Mathf.Max(1,gain/2);
            if(Time.realtimeSinceStartup<boostUntil)gain*=2;
            if(activeSpot.kind==SpotKind.Speed){int before=save.speedTraining;save.speedTraining=Mathf.Min(DistrictMotor.MaxSpeedTraining,before+gain);gain=save.speedTraining-before;motor.SetSpeedTraining(save.speedTraining);}
            else if(activeSpot.kind==SpotKind.Rope || activeSpot.kind==SpotKind.Bag)save.stamina+=gain;else save.strength+=gain;
            save.energy=Mathf.Max(0,save.energy-2); reps++; motor.actor.Exercise(); motor.actor.Shape(save.strength);
            if(rewardFlash)rewardFlash.Show("+"+gain+" "+(activeSpot.kind==SpotKind.Speed?L("СКОРОСТЬ","SPEED"):activeSpot.kind==SpotKind.Rope||activeSpot.kind==SpotKind.Bag?L("ВЫНОСЛИВОСТЬ","STAMINA"):L("СИЛА","STRENGTH")),d<.12f);
            audioBus.At(activeSpot.kind==SpotKind.Speed?DistrictAudio.Sound.Asphalt:activeSpot.kind==SpotKind.Bag?DistrictAudio.Sound.Bag:activeSpot.kind==SpotKind.Rope?DistrictAudio.Sound.Rope:DistrictAudio.Sound.Iron,motor.transform.position+motor.transform.forward*.45f);if(activeSpot.kind==SpotKind.Rope)ropeLandingAt=Time.time+.35f;audioBus.UI(d<.12f?DistrictAudio.Sound.Confirm:DistrictAudio.Sound.Timing);Notify(d<.06f?L("ИДЕАЛЬНО!","PERFECT!"):d<.12f?L("ОТЛИЧНО!","GREAT!"):L("ЕЩЁ РАЗ","KEEP GOING"));
            for(int i=0;i<8;i++){target=UnityEngine.Random.Range(.20f,.80f);if(Mathf.Abs(target-phase)>.24f)break;}
            if(Mathf.Abs(target-phase)<.22f)target=phase<.5f ? .80f : .20f;
            greenZone.anchorMin=new Vector2(target-.12f,0);greenZone.anchorMax=new Vector2(target+.12f,1);greenZone.offsetMin=greenZone.offsetMax=Vector2.zero;
            if(reps>=5)repDoneAt=Time.time+motor.actor.RepetitionDuration;
        }
        void FinishSet()
        {
            save.training++; StoryEvent("train"); StoryEvent("sport_"+activeSpot.kind); if(perfect>=3)StoryEvent("perfect"); if(save.story==1&&activeSpot.kind==SpotKind.Pullups)save.story=2;
            Result(10+perfect*3,20+perfect*2,5,L("ПОДХОД ЗАВЕРШЁН","SET COMPLETE"),true);
        }
        void EndTrainingPose()
        {
            if(!motor||!motor.actor||!motor.actor.IsExercising)return;
            motor.actor.EndExercise();repDoneAt=0;
            if(activeSpot&&activeSpot.equipment){activeSpot.equipment.position=equipmentStart;activeSpot.equipment.rotation=equipmentRotation;}
            motor.Teleport(trainingEntry);
        }
        void Arena()
        {
            foe=Mathf.Min(save.wins,foeStrength.Length-1);
            Window(L("ДВОРОВЫЙ ТУРНИР","YARD TOURNAMENT"),L("Соперник: ","Opponent: ")+(en?foeEn[foe]:foeRu[foe])+"\n"+L("Рекомендуемая сила: ","Suggested strength: ")+foeStrength[foe]+"\n"+(touch ? L("Используй кнопки удара, блока и уклонения","Use the punch, block and dodge buttons") : L("Удар: ЛКМ · Блок: ПКМ · Уклонение: пробел","Punch: LMB · Block: RMB · Dodge: Space")),
                (L("НА РИНГ","ENTER RING"),BeginFight),(L("НАЗАД","BACK"),World));
        }
        void BeginFight()
        {
            returnPoint=motor.transform.position; motor.Teleport(arenaPlayer.position); rival.transform.position=arenaRival.position;
            rival.gameObject.SetActive(true);rival.Shape(foeStrength[foe]);health=100;maxEnemy=enemyHealth=50+foeStrength[foe]*.42f;
            nextEnemy=Time.time+2;nextPunch=Time.time;evadeUntil=0;guardHeld=false;pendingHit=pendingEnemyHit=false;motor.actor.inFight=rival.inFight=true;
            mode=Mode.Fight; modal.gameObject.SetActive(false); motor.canMove=true;motor.combat=true;motor.actor.inFight=true;rival.inFight=true;
            fightStats.gameObject.SetActive(true);playerHp.gameObject.SetActive(true);enemyHp.gameObject.SetActive(true);ApplyControls();ads.Gameplay(true);
        }
        void FightTick()
        {
            Vector3 delta=rival.transform.position-motor.transform.position;delta.y=0;float dist=delta.magnitude;
            if(dist>.01f){motor.transform.rotation=Quaternion.LookRotation(delta);rival.transform.rotation=Quaternion.LookRotation(-delta);}
            if(dist>1.25f&&!pendingEnemyHit){var c=rival.GetComponent<CharacterController>();if(c)c.Move(-delta.normalized*Time.deltaTime*(1.4f+foe*.09f));rival.Animate(2);}else rival.Animate(0);
            if(dist<1.65f && Time.time>=nextEnemy&&!pendingEnemyHit){rival.Strike();enemyHitAt=Time.time+rival.PunchImpact;pendingEnemyHit=true;nextEnemy=Time.time+Mathf.Max(.95f,1.8f-foe*.10f);}
            if(pendingEnemyHit&&Time.time>=enemyHitAt){pendingEnemyHit=false;if(dist<1.65f&&Time.time>evadeUntil){health-=Mathf.Max(3,8+foe*2)*(motor.guarding ? .25f : 1f);if(!motor.guarding)motor.actor.React();audioBus.Play(audioBus.hit);}}
            if(pendingHit&&Time.time>=hitAt){pendingHit=false;if(dist<1.65f){enemyHealth-=7+save.strength*.19f;rival.React();audioBus.Play(audioBus.hit);}}
            fightStats.text=(en?foeEn[foe]:foeRu[foe])+"  •  "+(nextEnemy-Time.time<.35f?L("АТАКА!","INCOMING!"):L("СПАРРИНГ","SPARRING"));
            playerHp.value=Mathf.Clamp01(health/100);enemyHp.value=Mathf.Clamp01(enemyHealth/maxEnemy);
            if(health<=0){motor.Teleport(returnPoint);rival.gameObject.SetActive(false);playerHp.gameObject.SetActive(false);enemyHp.gameObject.SetActive(false);fightStats.gameObject.SetActive(false);Window(L("НЕ В ЭТОТ РАЗ","NOT THIS TIME"),L("Потренируйся и попробуй снова. За участие получено 10 опыта.","Train and try again. Participation earns 10 XP."),(L("ПОВТОРИТЬ","RETRY"),()=>ads.Interstitial(BeginFight)),(L("ВО ДВОР","BACK TO YARD"),()=>ads.Interstitial(World)));save.xp+=10;save.Store();}
            else if(enemyHealth<=0){save.wins++;StoryEvent("win");save.story=Mathf.Max(save.story,3);motor.Teleport(returnPoint);rival.gameObject.SetActive(false);playerHp.gameObject.SetActive(false);enemyHp.gameObject.SetActive(false);fightStats.gameObject.SetActive(false);Result(55+foe*30,40+foe*15,20+foe*8,L("ПОБЕДА!","VICTORY!"),true);}
        }
        void Attack()
        {
            if(mode!=Mode.Fight||Time.time<nextPunch||motor.guarding)return;
            nextPunch=Time.time+motor.actor.PunchDuration;motor.actor.Strike();pendingHit=true;hitAt=Time.time+motor.actor.PunchImpact;
        }
        void ToggleGuard(){if(mode==Mode.Fight){guardHeld=!guardHeld;guardLabel.text=guardHeld?L("БЛОК ✓","BLOCK ✓"):L("БЛОК","BLOCK");}}
        void Dodge(){if(mode==Mode.Fight && Time.time>evadeUntil+.4f){evadeUntil=Time.time+.55f;motor.StartDodge();}}
        void Shop()
        {
            Window(L("МАГАЗИН","SHOP"),L("Рубли: ","Rubles: ")+save.money+"\n"+L("Еда восстановит энергию. Спортивная одежда открывает новый образ.","Food restores energy. Sportswear changes your look."),
                (L("ПЕРЕКУС · 20 ₽","SNACK · 20 RUB"),()=>{if(Spend(20)){save.energy=Mathf.Min(100,save.energy+45);StoryEvent("snack");save.Store();}Shop();}),
                (L("ОЛИМПИЙКА · 120 ₽","TRACK JACKET · 120 RUB"),()=>{if(save.outfit>0){Notify(L("Уже куплено","Already owned"));}else if(Spend(120)){save.outfit=1;save.ownedClothes|=2;save.clothesStyle=1;save.Store();RefreshAppearance();}Shop();}),
                (L("МОНЕТЫ И НАГРАДЫ","COINS & REWARDS"),CoinMenu),
                (L("НАЗАД","BACK"),World));
        }
        void Home()
        {
            bool daily=save.dailyDate!=DateTime.UtcNow.ToString("yyyy-MM-dd");
            Window(L("ДОМ","HOME"),L("Отдохни и вернись к тренировкам. Ежедневный подарок: ","Rest and get back to training. Daily gift: ")+(daily?DailyAmount()+" ₽":L("получен","claimed")),
                (L("ОТДОХНУТЬ","REST"),()=>{save.energy=100;save.Store();ads.Interstitial(World);}),
                (L("НАГРАДЫ ДНЯ","DAILY REWARDS"),DailyRewards),
                (L("▶  +50 ЭНЕРГИИ · РЕКЛАМА","▶  +50 ENERGY · AD"),()=>ads.Rewarded(ok=>{if(ok){save.energy=Mathf.Min(100,save.energy+50);save.Store();}else Notify(L("Реклама недоступна","Ad unavailable"));Home();})),
                (L("КВАРТИРА","APARTMENT"),EnterApartment),
                (L("НАЗАД","BACK"),World));
        }
        void RestBench()
        {
            Window(L("ЛАВОЧКА","BENCH"),L("Отдохни немного. +15 энергии раз в минуту.","Take a break. +15 energy once a minute."),
                (L("ОТДОХНУТЬ","REST"),()=>{if(Time.time>=restAvailable){restAvailable=Time.time+60;save.energy=Mathf.Min(100,save.energy+15);save.Store();Notify(L("+15 энергии","+15 energy"));}World();}),
                (L("НАЗАД","BACK"),World));
        }
        void Radio()
        {
            audioBus.music.mute=!audioBus.music.mute;Notify(audioBus.music.mute?L("Радио выключено","Radio off"):L("Радио включено","Radio on"));
        }
        void Water()
        {
            if(Time.time>=restAvailable){restAvailable=Time.time+60;save.energy=Mathf.Min(100,save.energy+8);save.Store();Notify(L("+8 энергии","+8 energy"));}
            else Notify(L("Ты уже отдохнул","Already rested"));
        }
        void Newspaper()
        {
            Window(L("РАЙОННАЯ ГАЗЕТА","DISTRICT NEWS"),L("Осенний турнир. Спортклуб приглашает жителей на соревнования. На складе требуется помощь.","Autumn tournament. The sports club welcomes residents. Help is needed at the storage yard."),(L("ЗАКРЫТЬ","CLOSE"),World));
        }
        void Job()
        {
            Window(L("БИРЖА ПОДРАБОТОК","ODD JOBS"),L("Выбери работу. Оплата после выполнения всех этапов.","Choose a job. Payment after all tasks are complete."),
                (L("РАЗГРУЗКА · 80 ₽","UNLOAD · 80 RUB"),()=>BeginJob(0)),
                (L("УБОРКА · 60 ₽","CLEANUP · 60 RUB"),()=>BeginJob(1)),
                (L("РЕМОНТ · 100 ₽","REPAIR · 100 RUB"),()=>BeginJob(2)),
                (L("ДОСТАВКА · 70 ₽","DELIVERY · 70 RUB"),()=>BeginJob(3)),
                (L("НАЗАД","BACK"),World));
        }
        void BeginJob(int kind)
        {
            if(!activeSpot||save.energy<6){Notify(L("Мало энергии или работа недоступна","Low energy or job unavailable"));return;}
            workKind=kind;
            workItems=kind==0?activeSpot.cargo:kind==1?activeSpot.cleaning:kind==2?activeSpot.repair:activeSpot.parcel;
            workDestination=kind==3?activeSpot.parcelDestination:activeSpot.delivery;
            if(workItems==null||workItems.Length==0||((kind==0||kind==3)&&!workDestination)){Notify(L("Работа недоступна","Job unavailable"));return;}
            jobSpot=activeSpot;delivered=0;carried=null;workBusy=false;workFinish=0;workMotion=WorkMotion.None;workTarget=null;
            cargoStarts=new Vector3[workItems.Length];for(int i=0;i<cargoStarts.Length;i++)cargoStarts[i]=workItems[i].position;
            World();UpdateJob();
        }
        Transform NextCargo()=>jobSpot&&delivered<workItems.Length?workItems[delivered]:null;
        bool CarryJob=>workKind==0||workKind==3;
        void UpdateJob()
        {
            motor.workView=workBusy&&workMotion==WorkMotion.CleanOrRepair;
            if(workBusy)
            {
                SetNavigation(null,Vector3.zero);
                interact.gameObject.SetActive(false);
                prompt.text=CarryJob?L("Работа с грузом…","Handling cargo…"):L("В процессе… ","Working… ")+Mathf.Max(0,Mathf.CeilToInt(workFinish-Time.time))+L(" сек."," sec.");
                if(workMotion==WorkMotion.ApproachPickup||workMotion==WorkMotion.ApproachDrop)
                {
                    bool pickup=workMotion==WorkMotion.ApproachPickup;
                    if(motor.StepToJob(workTarget.position,pickup ? .63f : .95f))
                    {
                        workMotion=pickup?WorkMotion.Pickup:WorkMotion.Drop;
                        workStart=Time.time;workFrom=pickup?workTarget.position:CarryPosition();workFromRotation=pickup?workTarget.rotation:motor.transform.rotation;
                        workFinish=workStart+motor.actor.ActionDuration(pickup?"Pickup":"Drop");
                        motor.actor.Gesture(pickup?"Pickup":"Drop");
                    }
                    else if(Time.time>=workFinish)
                    {
                        workBusy=false;workMotion=WorkMotion.None;workTarget=null;motor.canMove=true;
                        Notify(L("Подойди ближе к грузу","Move closer to the cargo"));
                    }
                    return;
                }
                if(Time.time<workFinish)return;
                if(workMotion==WorkMotion.Pickup)
                {
                    carried=workTarget;carried.SetParent(motor.transform,true);carried.position=CarryPosition();carried.rotation=motor.transform.rotation;
                    motor.actor.carrying=true;motor.carrying=true;audioBus.At(DistrictAudio.Sound.Box,carried.position);
                }
                else if(workMotion==WorkMotion.Drop)
                {
                    carried.SetParent(jobSpot.transform.parent,true);carried.position=workTo;carried.rotation=Quaternion.identity;carried=null;
                    motor.actor.carrying=false;motor.carrying=false;delivered++;audioBus.At(DistrictAudio.Sound.Box,workTo);audioBus.Play(audioBus.success);
                }
                else
                {
                    var item=NextCargo();if(item)item.gameObject.SetActive(false);
                    delivered++;audioBus.Play(audioBus.success);
                }
                workBusy=false;workMotion=WorkMotion.None;workTarget=null;motor.canMove=true;motor.workView=false;
                if(delivered>=workItems.Length){FinishJob();return;}
            }
            foreach(var s in spots)if(s)s.markerVisible=false;
            Transform target=carried?workDestination:NextCargo();if(!target){SetNavigation(null,Vector3.zero);return;}
            float distance=Vector3.Distance(motor.transform.position,target.position);
            objectivePointer.gameObject.SetActive(true);
            string label=workKind==1?L("УБОРКА","CLEANUP"):workKind==2?L("РЕМОНТ","REPAIR"):carried?L("ДОСТАВКА","DELIVERY"):L("СКЛАД","STORAGE");
            objectiveDistance.text=label+" · "+Mathf.CeilToInt(distance)+" m";
            SetNavigation(target,target.position-motor.transform.position);
            UpdateRadar(null);
            bool near=distance<2.2f&&ClearInteraction(target.position);
            interact.gameObject.SetActive(touch && near);
            interactLabel.text=workKind==1?L("УБРАТЬ","CLEAN"):workKind==2?L("ПОЧИНИТЬ","REPAIR"):carried?L("ПОЛОЖИТЬ","DROP OFF"):L("ВЗЯТЬ","PICK UP");
            prompt.text=(workKind==1?L("Убери мусор","Clean up"):workKind==2?L("Почини оборудование","Repair equipment"):carried?L("Отнеси груз к цели","Deliver the cargo"):L("Забери груз","Collect the cargo"))+" · "+delivered+"/"+workItems.Length+(near?ActionHint:"");
        }
        void JobInteract()
        {
            if(workBusy)return;
            Transform target=carried?workDestination:NextCargo();
            if(!target||Vector3.Distance(motor.transform.position,target.position)>2.2f||!ClearInteraction(target.position))return;
            if(!CarryJob)
            {
                Vector3 face=target.position-motor.transform.position;face.y=0;if(face.sqrMagnitude>.01f)motor.transform.rotation=Quaternion.LookRotation(face);
                workBusy=true;workMotion=WorkMotion.CleanOrRepair;workFinish=Time.time+(workKind==1?2.5f:4f);motor.canMove=false;motor.workView=true;motor.actor.Gesture(workKind==1?"Clean":"Repair",workKind==1?2.5f:4f);audioBus.At(workKind==1?DistrictAudio.Sound.Broom:DistrictAudio.Sound.Hammer,target.position);return;
            }
            workBusy=true;motor.canMove=false;workTarget=target;workFinish=Time.time+2.2f;
            workMotion=carried?WorkMotion.ApproachDrop:WorkMotion.ApproachPickup;
            if(carried)workTo=workDestination.position+new Vector3((delivered%2==0?-.44f:.44f),workKind==3 ? .20f : .31f,(delivered/2==0?-.3f:.3f));
            audioBus.Play(audioBus.click);UpdateJob();
        }
        Vector3 CarryPosition()
        {
            var a=motor.actor;
            return a.leftHand&&a.rightHand?(a.leftHand.position+a.rightHand.position)*.5f-motor.transform.forward*.07f:motor.transform.TransformPoint(new Vector3(0,1.06f,.48f));
        }
        void LateUpdate()
        {
            if(!jobSpot||!CarryJob)return;
            if(workMotion==WorkMotion.Pickup&&workTarget)
            {
                float t=Mathf.Clamp01((Time.time-workStart)/Mathf.Max(.01f,workFinish-workStart));
                float grip=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,.59f,t));
                workTarget.position=Vector3.Lerp(workFrom,CarryPosition(),grip);
                workTarget.rotation=Quaternion.Slerp(workFromRotation,motor.transform.rotation,grip);
            }
            else if(workMotion==WorkMotion.Drop&&carried)
            {
                float t=Mathf.Clamp01((Time.time-workStart)/Mathf.Max(.01f,workFinish-workStart));
                float release=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.35f,.59f,t));
                carried.position=Vector3.Lerp(CarryPosition(),workTo,release);
                carried.rotation=Quaternion.Slerp(workFromRotation,Quaternion.identity,release);
            }
            else if(carried){carried.position=CarryPosition();carried.rotation=motor.transform.rotation;}
        }
        void FinishJob()
        {
            int amount=(workKind==0?80:workKind==1?60:workKind==2?100:70)+(save.crew==1?20:0);
            StoryEvent("job");StoryEvent("job_"+workKind);DailyProgress(2);
            ResetJobCargo();save.energy=Mathf.Max(0,save.energy-6);Result(amount,35,18,L("РАБОТА ВЫПОЛНЕНА","JOB COMPLETE"),true);
        }
        void ResetJobCargo()
        {
            if(!jobSpot)return;
            for(int i=0;i<cargoStarts.Length;i++){var item=workItems[i];item.SetParent(jobSpot.transform.parent,true);item.position=cargoStarts[i];item.rotation=Quaternion.identity;item.gameObject.SetActive(true);}
            carried=null;jobSpot=null;workBusy=false;workMotion=WorkMotion.None;workTarget=null;motor.canMove=true;motor.actor.carrying=false;motor.carrying=false;motor.actor.CancelGesture();motor.workView=false;
        }
        void CancelJob(){ResetJobCargo();Notify(L("Работа отменена","Job cancelled"));World();}
        void Upgrade()
        {
            int cost=100+save.gym*150;
            Window(L("ВОССТАНОВЛЕНИЕ ЗАЛА","GYM RESTORATION"),L("Уровень зала: ","Gym level: ")+save.gym+"/"+gymUpgrades.Length+"\n"+L("Новый инвентарь и ремонт.","New equipment and renovations."),
                (save.gym<gymUpgrades.Length?L("УЛУЧШИТЬ · ","UPGRADE · ")+cost+" ₽":L("ВСЁ УЛУЧШЕНО","FULLY UPGRADED"),()=>{if(save.gym<gymUpgrades.Length&&Spend(cost)){save.gym++;StoryEvent("gym");save.reputation+=25;save.Store();RefreshGym();ads.Interstitial(World);}else Upgrade();}),
                (L("НАЗАД","BACK"),World));
        }
        bool Spend(int n){if(save.money<n){Notify(L("Недостаточно денег","Not enough money"));return false;}save.money-=n;return true;}
        void RefreshGym(){for(int i=0;i<gymUpgrades.Length;i++)if(gymUpgrades[i])gymUpgrades[i].gameObject.SetActive(i<save.gym);}
        void Result(int money,int xp,int rep,string heading,bool inter)
        {
            save.money+=money;save.xp+=xp;save.reputation+=rep;save.Store(); rewardMoney=money;rewardXP=xp;rewardRep=rep;
            Window(heading,"+"+money+" ₽    +"+xp+" XP    +"+rep+" "+L("репутации","rep"),
                (L("▶  УДВОИТЬ ДЕНЬГИ · РЕКЛАМА","▶  DOUBLE CASH · AD"),()=>ads.Rewarded(ok=>{if(ok&&rewardMoney>0){save.money+=rewardMoney;rewardMoney=0;save.Store();World();}else Notify(L("Реклама недоступна","Ad unavailable"));})),
                (L("ЗАБРАТЬ","COLLECT"),()=>{rewardMoney=0;ads.Interstitial(World);}));
            mode=Mode.Result; audioBus.UI(DistrictAudio.Sound.Reward);if(rewardFlash&&money>0)rewardFlash.Show("+"+money+" ₽",true);
        }
        void Notify(string message){toast.text=message;toastUntil=Time.unscaledTime+3;}
        MaterialPropertyBlock outfitBlock;
        void RefreshHud()
        {
            stats.text=save.money.ToString("N0")+" ₽";
            if(levelBadge)levelBadge.text=save.Level.ToString();
            if(powerStats)powerStats.text=L("СИЛА ","STR ")+save.strength+"  ·  "+L("ВЫН. ","STA ")+save.stamina;
            if(speedLabel)speedLabel.text=L("СКОРОСТЬ ","SPEED ")+save.speedTraining+"/"+DistrictMotor.MaxSpeedTraining;
            if(collectionLabel)collectionLabel.text=L("КОЛЛЕКЦИЯ ","ALBUM ")+CollectionCount()+"/20";
            if(reputationStats)reputationStats.text=L("РЕП. ","REP ")+save.reputation;
            if(energyStats)energyStats.text=L("ЭНЕРГИЯ ","ENERGY ")+Mathf.FloorToInt(save.energy)+"%";
            if(questHeading)questHeading.text=L("ЗАДАНИЕ","OBJECTIVE");
            objective.text=jobSpot?L("Подработка: ","Job: ")+delivered+"/"+workItems.Length:save.story==0?L("Найди тренера Михалыча","Find coach Mikhalych"):save.story==1?L("Сделай подход на турнике","Complete a pull-up set"):save.story==2?L("Выиграй первый спарринг","Win your first sparring match"):L("Тренируйся · побеждай · развивай зал","Train · win · restore the gym");
            if((save.story>=3||save.storyTracked>=0)&&!jobSpot){string next=StoryHud();if(!string.IsNullOrEmpty(next))objective.text=next;}
            if(raceRunning)objective.text=RaceHud();
            energyFill.anchorMax=new Vector2(Mathf.Clamp01(save.energy/100),1);
            if(promptPlate)promptPlate.SetActive(mode==Mode.World&&!string.IsNullOrEmpty(prompt.text));
            RefreshAppearance();
            if(tycoonLabel){tycoonLabel.gameObject.SetActive(ClubOwned);tycoonLabel.text=L("КАССА ","CASH ")+save.clubCash.ToString("N0")+" ₽";}
            if(mapWaypoint&&!jobSpot&&!raceRunning)objective.text=L("Маршрут: ","Route: ")+mapWaypoint.Name(en);
            if(motor.interior)objective.text=StairwellObjective();
        }
    }
}
