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
        float yaw, pitch = 12, vertical;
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
                float angleTime=Time.unscaledTime*.12f;Vector3 focus=new Vector3(3.2f,1.3f,4.0f);
                Vector3 shot=new Vector3(5.5f+Mathf.Sin(angleTime)*1.6f,3.8f,-8.7f+Mathf.Cos(angleTime)*.7f);
                view.transform.position=Vector3.Lerp(view.transform.position,shot,1-Mathf.Exp(-Time.unscaledDeltaTime*4));
                view.transform.rotation=Quaternion.Slerp(view.transform.rotation,Quaternion.LookRotation(focus-view.transform.position),1-Mathf.Exp(-Time.unscaledDeltaTime*5));return;
            }
            if(trainingView)
            {
                Vector3 center=transform.position+Vector3.up*1.1f;Vector3 shot=center+transform.right*2.7f+transform.forward*2.5f+Vector3.up*.35f;
                Vector3 off=shot-center;if(Physics.SphereCast(center,.15f,off.normalized,out RaycastHit trainingHit,off.magnitude,obstruction,QueryTriggerInteraction.Ignore))shot=center+off.normalized*Mathf.Max(.45f,trainingHit.distance-.18f);
                view.transform.position=Vector3.Lerp(view.transform.position,shot,1-Mathf.Exp(-Time.unscaledDeltaTime*8));view.transform.rotation=Quaternion.LookRotation(center-view.transform.position);return;
            }
            Vector3 target = transform.position + Vector3.up * 1.45f;
            Quaternion angle = Quaternion.Euler(pitch, yaw, 0);
            Vector3 desired = target - angle * Vector3.forward * 4.1f + angle * Vector3.right * .55f;
            Vector3 offset = desired - target;
            if (Physics.SphereCast(target, .19f, offset.normalized, out RaycastHit hit, offset.magnitude, obstruction, QueryTriggerInteraction.Ignore))
                desired = target + offset.normalized * Mathf.Max(.35f, hit.distance - .18f);
            view.transform.position = Vector3.Lerp(view.transform.position, desired, 1 - Mathf.Exp(-Time.unscaledDeltaTime * 15));
            Vector3 focusDirection=target-view.transform.position;
            if(focusDirection.sqrMagnitude>.0001f)view.transform.rotation=Quaternion.LookRotation(focusDirection);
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
