using UnityEngine;
using UnityEngine.EventSystems;

namespace District78
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class DistrictMotor : MonoBehaviour
    {
        public Camera view;
        public DistrictActor actor;
        public DistrictTouch stick, look;
        public LayerMask obstruction = ~0;
        public bool canMove = true, combat, guarding, preview, trainingView, carrying;
        float dodgeTime;
        int jobStepFrame=-100;
        float jobStepSpeed;
        Vector3 dodgeDirection;
        public Vector3 Velocity { get; private set; }
        CharacterController controller;
        float yaw, pitch = 25, vertical;
        float cameraDistance=4.25f;
        public bool workView;
        bool actionCamera;float chosenAngle;
        public float speed = 4.8f;
        public bool mobileSprint,riding,interior;
        public Transform bikeModel,bikeFront,bikeBack,bikeCrank;
        float wheelAngle;
        public bool Sprinting=>!combat&&!carrying&&(mobileSprint||(!touchMode&&!waitForRelease&&(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift))));
        public const int MaxSpeedTraining=200;
        public static float TrainedSpeed(int points){points=Mathf.Clamp(points,0,MaxSpeedTraining);return 4.8f+Mathf.Min(points,100)*.034f+Mathf.Max(0,points-100)*.082f;}
        public void SetSpeedTraining(int points){speed=TrainedSpeed(points);}
        float groundSpeed;
        public bool touchMode;
        bool inputBlocked, waitForRelease;
        public void SetInputBlocked(bool value) { inputBlocked=value; ResetInput(); }
        public void ResetInput()
        {
            Input.ResetInputAxes(); Velocity=Vector3.zero; groundSpeed=0; dodgeTime=0; guarding=false; mobileSprint=false; waitForRelease=true;
            if(stick)stick.ClearInput(); if(look)look.ClearInput();
        }
        void OnApplicationFocus(bool focus) { ResetInput(); }
        void OnApplicationPause(bool paused) { ResetInput(); }
        void Awake() { controller = GetComponent<CharacterController>(); yaw = transform.eulerAngles.y; }
        void Update()
        {
            if (!canMove || inputBlocked) { Velocity = Vector3.zero;groundSpeed=0; actor.Animate(Time.frameCount-jobStepFrame<=1?jobStepSpeed:0, guarding); return; }
            Vector2 input = new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0), (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
            if(touchMode) input=stick ? stick.Value : Vector2.zero;
            else if(waitForRelease) { if(input.sqrMagnitude<.01f)waitForRelease=false; input=Vector2.zero; }
            input = Vector2.ClampMagnitude(input, 1);
            bool mouseLook = !(look && look.isActiveAndEnabled) && Input.GetMouseButton(1) && !combat && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());
            if (mouseLook) { yaw += Input.GetAxisRaw("Mouse X") * 3; pitch -= Input.GetAxisRaw("Mouse Y") * 2; }
            if (look) { Vector2 v = look.ConsumeLook(); yaw += v.x * .16f; pitch -= v.y * .12f; }
            pitch = Mathf.Clamp(pitch, 5, 58);
            Vector3 direction = Quaternion.Euler(0, yaw, 0) * new Vector3(input.x,0,input.y);
            float run = interior?Mathf.Min(4.2f,speed):riding?Mathf.Max(12.5f,speed*1.72f):combat ? 2.7f : carrying ? 2.7f : speed * (Sprinting ? 1.45f : 1);
            Velocity = Vector3.Lerp(Velocity, direction * run, 1 - Mathf.Exp(-Time.deltaTime * 12));
            if (controller.isGrounded && vertical < 0) vertical = -2;
            vertical -= 19 * Time.deltaTime;
            if(dodgeTime>0){float t=Mathf.Clamp01(dodgeTime/.38f);controller.Move(dodgeDirection*4.3f*Mathf.Sin(t*Mathf.PI)*Time.deltaTime);dodgeTime-=Time.deltaTime;}
            Vector3 before=transform.position;
            Vector3 motion=(Velocity+Vector3.up*vertical)*Time.deltaTime;
            int substeps=Mathf.Clamp(Mathf.CeilToInt(motion.magnitude/.45f),1,12);
            for(int i=0;i<substeps;i++)controller.Move(motion/substeps);
            Vector3 actual=transform.position-before;actual.y=0;groundSpeed=actual.magnitude/Mathf.Max(.001f,Time.deltaTime);
            if (direction.sqrMagnitude > .02f && !combat) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 12);
            actor.Animate(groundSpeed, guarding);
            if(riding&&bikeModel){bikeModel.SetPositionAndRotation(transform.position,transform.rotation);wheelAngle+=actual.magnitude/.37f*Mathf.Rad2Deg;if(bikeFront)bikeFront.localRotation=Quaternion.Euler(wheelAngle,0,0);if(bikeBack)bikeBack.localRotation=Quaternion.Euler(wheelAngle,0,0);if(bikeCrank&&actor.animator){float phase=actor.animator.GetCurrentAnimatorStateInfo(0).normalizedTime;bikeCrank.localRotation=Quaternion.Euler(90-phase*360,0,0);}}
        }
        void LateUpdate()
        {
            if (!view) return;
            if(preview)
            {
                float angleTime=Time.unscaledTime*.16f;Vector3 focus=new Vector3(0,1.1f,1.5f);
                Vector3 shot=new Vector3(3.6f+Mathf.Sin(angleTime)*1.1f,2.45f,-5.7f+Mathf.Cos(angleTime)*.65f);
                view.transform.position=Vector3.Lerp(view.transform.position,shot,1-Mathf.Exp(-Time.unscaledDeltaTime*4));
                view.transform.rotation=Quaternion.Slerp(view.transform.rotation,Quaternion.LookRotation(focus-view.transform.position),1-Mathf.Exp(-Time.unscaledDeltaTime*5));return;
            }
            if(trainingView||workView)
            {
                Vector3 center=transform.position+Vector3.up*(trainingView&&actor.ExerciseKind==SpotKind.Pullups?1.30f:1.03f);
                // Keep the entire character above the training overlay. Prefer the face/side, never the back.
                float distance=trainingView?4.25f:3.85f;
                Vector3 focus=center+Vector3.down*(trainingView ? .24f:.04f);
                Vector3 Offset(float a)=>Quaternion.AngleAxis(a,Vector3.up)*transform.forward*distance+Vector3.up*.83f;
                if(!actionCamera||ClearCameraDistance(focus,Offset(chosenAngle))<distance*.66f)
                {
                    float bestScore=-100;
                    foreach(float a in new[]{65f,-65f,88f,-88f,35f,-35f,112f,-112f})
                    {
                        Vector3 off=Offset(a);float clear=ClearCameraDistance(focus,off);
                        float score=clear- Mathf.Abs(a)*.008f;
                        if(actionCamera&&Mathf.Sign(a)==Mathf.Sign(chosenAngle))score+=.20f;
                        if(score>bestScore){bestScore=score;chosenAngle=a;}
                    }
                }
                actionCamera=true;
                Vector3 direction=Offset(chosenAngle);
                Vector3 shot=focus+direction.normalized*ClearCameraDistance(focus,direction);
                PlaceCamera(focus,shot,9);view.fieldOfView=Mathf.Lerp(view.fieldOfView,56,1-Mathf.Exp(-Time.unscaledDeltaTime*6));return;
            }
            actionCamera=false;
            Vector3 target=transform.position+Vector3.up*1.22f;
            Quaternion angle=Quaternion.Euler(interior?Mathf.Min(pitch,19):pitch,yaw,0);
            float wanted=interior?2.65f:riding?5.8f:combat?4.15f:carrying?4.35f:4.55f+Mathf.InverseLerp(8,24,groundSpeed)*.95f;
            cameraDistance=Mathf.Lerp(cameraDistance,wanted,1-Mathf.Exp(-Time.unscaledDeltaTime*6));
            Vector3 offset=angle * (Vector3.back * cameraDistance + Vector3.right * .42f) + Vector3.up * .48f;
            Vector3 desired=target+offset.normalized*ClearCameraDistance(target,offset);
            PlaceCamera(target,desired,12);
            float fov=interior?66:58+Mathf.InverseLerp(4.8f,23.78f,groundSpeed)*14;
            view.fieldOfView=Mathf.Lerp(view.fieldOfView,fov,1-Mathf.Exp(-Time.unscaledDeltaTime*5));
        }
        float ClearCameraDistance(Vector3 focus,Vector3 offset)
        {
            if(offset.sqrMagnitude<.0001f)return 0;
            if(Physics.SphereCast(focus,.22f,offset.normalized,out RaycastHit hit,offset.magnitude,obstruction,QueryTriggerInteraction.Ignore))
                return Mathf.Clamp(hit.distance-.16f,.32f,offset.magnitude);
            return offset.magnitude;
        }
        void PlaceCamera(Vector3 focus,Vector3 desired,float rate)
        {
            Vector3 next=Vector3.Lerp(view.transform.position,desired,1-Mathf.Exp(-Time.unscaledDeltaTime*rate));
            Vector3 offset=next-focus;
            if(offset.sqrMagnitude>.0001f)
            {
                next=focus+offset.normalized*ClearCameraDistance(focus,offset);
                view.transform.position=next;
                view.transform.rotation=Quaternion.LookRotation(focus-next);
            }
        }
        // Short collision-aware approach so the hands meet the cargo instead of lifting it from a distance.
        public bool StepToJob(Vector3 target,float stopDistance)
        {
            jobStepFrame=Time.frameCount;jobStepSpeed=0;
            Vector3 delta=target-transform.position;delta.y=0;
            float distance=delta.magnitude;
            if(distance>.001f)
            {
                Quaternion facing=Quaternion.LookRotation(delta);
                transform.rotation=Quaternion.RotateTowards(transform.rotation,facing,720*Time.deltaTime);
                if(distance>stopDistance)
                {
                    float step=Mathf.Min(distance-stopDistance,2.1f*Time.deltaTime);
                    controller.Move(delta.normalized*step+Vector3.down*.5f*Time.deltaTime);
                    jobStepSpeed=2.1f;return false;
                }
                if(Quaternion.Angle(transform.rotation,facing)>5)return false;
            }
            return true;
        }
        public void StartDodge(){if(dodgeTime>0)return;dodgeTime=.38f;dodgeDirection=-transform.forward*.6f+transform.right*(Random.value>.5f ? .8f : -.8f);actor.Dodge();}
        public void TeleportInterior(Vector3 p,float heading)
        {
            Teleport(p);yaw=heading;pitch=interior?17:25;transform.rotation=Quaternion.Euler(0,heading,0);cameraDistance=interior?2.65f:4.55f;
            if(view){Vector3 focus=p+Vector3.up*1.22f;Vector3 off=Quaternion.Euler(pitch,yaw,0)*Vector3.back*cameraDistance+Vector3.up*.25f;view.transform.position=focus+off.normalized*ClearCameraDistance(focus,off);view.transform.rotation=Quaternion.LookRotation(focus-view.transform.position);}
        }
        public void Teleport(Vector3 p) { controller.enabled = false; transform.position = p; controller.enabled = true; vertical = 0; dodgeTime=0; Velocity = Vector3.zero;groundSpeed=0; }
    }
}
