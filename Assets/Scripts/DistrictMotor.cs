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
        float yaw, pitch = 16, vertical;
        float cameraDistance=3.25f;
        public float speed = 4.1f;
        void Awake() { controller = GetComponent<CharacterController>(); yaw = transform.eulerAngles.y; }
        void Update()
        {
            if (!canMove) { Velocity = Vector3.zero; actor.Animate(Time.frameCount-jobStepFrame<=1?jobStepSpeed:0, guarding); return; }
            Vector2 input = new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0), (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
            if (stick) input += stick.Value;
            input = Vector2.ClampMagnitude(input, 1);
            bool mouseLook = Input.GetMouseButton(1) && !combat && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());
            if (mouseLook) { yaw += Input.GetAxisRaw("Mouse X") * 3; pitch -= Input.GetAxisRaw("Mouse Y") * 2; }
            if (look) { Vector2 v = look.ConsumeLook(); yaw += v.x * .16f; pitch -= v.y * .12f; }
            pitch = Mathf.Clamp(pitch, 5, 58);
            Vector3 direction = Quaternion.Euler(0, yaw, 0) * new Vector3(input.x,0,input.y);
            float run = combat ? 2.7f : carrying ? 2.7f : speed * (Input.GetKey(KeyCode.LeftShift) ? 1.4f : 1);
            Velocity = Vector3.Lerp(Velocity, direction * run, 1 - Mathf.Exp(-Time.deltaTime * 12));
            if (controller.isGrounded && vertical < 0) vertical = -2;
            vertical -= 19 * Time.deltaTime;
            if(dodgeTime>0){float t=Mathf.Clamp01(dodgeTime/.38f);controller.Move(dodgeDirection*4.3f*Mathf.Sin(t*Mathf.PI)*Time.deltaTime);dodgeTime-=Time.deltaTime;}
            controller.Move((Velocity + Vector3.up * vertical) * Time.deltaTime);
            if (direction.sqrMagnitude > .02f && !combat) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 12);
            actor.Animate(Velocity.magnitude, guarding);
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
            if(trainingView)
            {
                Vector3 center=transform.position+Vector3.up*1.08f;
                Vector3 best=center+transform.right*2.7f+transform.forward*1.7f+Vector3.up*.28f;float bestScore=-1;
                // Prefer an unobstructed three-quarter angle rather than looking through equipment.
                foreach(float a in new[]{65f,-65f,105f,-105f,150f,-150f})
                {
                    Vector3 off=Quaternion.AngleAxis(a,Vector3.up)*transform.forward*3.1f+Vector3.up*.36f;
                    float clear=ClearCameraDistance(center,off);
                    Vector3 candidate=center+off.normalized*clear;
                    float score=clear-.12f*Vector3.Distance(candidate,view.transform.position);
                    if(score>bestScore){bestScore=score;best=candidate;}
                }
                PlaceCamera(center,best,10);view.fieldOfView=Mathf.Lerp(view.fieldOfView,52,1-Mathf.Exp(-Time.unscaledDeltaTime*6));return;
            }
            Vector3 target=transform.position+Vector3.up*1.16f;
            Quaternion angle=Quaternion.Euler(pitch,yaw,0);
            float wanted=combat?3.55f:carrying?3.45f:3.05f;
            cameraDistance=Mathf.Lerp(cameraDistance,wanted,1-Mathf.Exp(-Time.unscaledDeltaTime*6));
            Vector3 offset=angle * (Vector3.back * cameraDistance + Vector3.right * .42f) + Vector3.up * .20f;
            Vector3 desired=target+offset.normalized*ClearCameraDistance(target,offset);
            PlaceCamera(target,desired,12);
            float fov=Velocity.magnitude>4.5f?59:55;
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
        public void Teleport(Vector3 p) { controller.enabled = false; transform.position = p; controller.enabled = true; vertical = 0; dodgeTime=0; Velocity = Vector3.zero; }
    }
}
