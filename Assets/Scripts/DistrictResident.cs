using UnityEngine;
using UnityEngine.AI;

namespace District78
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class DistrictResident : MonoBehaviour
    {
        public DistrictActor actor;
        public Transform player;
        public Vector3[] route;
        public int role;
        public float delay,speed=1;
        NavMeshAgent agent;
        int target;
        float resume,nextCheck;
        float yieldUntil;
        public float activeDistance=48f;
        bool sleeping;
        NavMeshPath cachedPath;
        bool waiting=true;
        void Start()
        {
            agent=GetComponent<NavMeshAgent>();agent.speed=speed;agent.avoidancePriority=55+Mathf.Abs(gameObject.GetInstanceID()%35);target=Random.Range(0,Mathf.Max(1,route==null?0:route.Length));
            resume=Time.time+delay;
            if(NavMesh.SamplePosition(transform.position,out NavMeshHit hit,2,NavMesh.AllAreas))agent.Warp(hit.position);
        }
        void Update()
        {
            if(!agent||!agent.isOnNavMesh||route==null||route.Length==0){actor.Animate(0);return;}
            // Pause pathfinding for distant residents, preserving their local route.
            if(player&&(player.position-transform.position).sqrMagnitude>activeDistance*activeDistance)
            {if(!sleeping){sleeping=true;agent.isStopped=true;actor.Animate(0);}return;}
            if(sleeping){sleeping=false;waiting=true;resume=Time.time+Random.Range(.1f,1.3f);}
            // Residents yield laterally on the NavMesh; player cannot be physically trapped.
            if(player)
            {
                Vector3 away=transform.position-player.position;away.y=0;
                if(away.sqrMagnitude<1.25f*1.25f)
                {
                    if(away.sqrMagnitude<.0001f)away=transform.right;
                    Vector3 side=Vector3.Cross(Vector3.up,away.normalized);
                    Vector3 desired=transform.position+(away.normalized+side*.65f).normalized*.8f;
                    if(NavMesh.SamplePosition(desired,out NavMeshHit escape,.6f,NavMesh.AllAreas)&&!agent.Raycast(escape.position,out _))
                    {
                        agent.isStopped=true;Vector3 step=Vector3.MoveTowards(transform.position,escape.position,2.1f*Time.deltaTime)-transform.position;
                        agent.Move(step);actor.Animate(step.magnitude/Mathf.Max(.001f,Time.deltaTime));yieldUntil=Time.time+.35f;return;
                    }
                }
            }
            if(Time.time<yieldUntil){actor.Animate(0);return;}
            if(waiting)agent.isStopped=true;
            actor.Animate(agent.velocity.magnitude);
            if(waiting)
            {
                if(Time.time<resume)return;
                for(int tries=0;tries<route.Length;tries++)
                {
                    target=(target+1)%route.Length;
                    if(!NavMesh.SamplePosition(route[target],out NavMeshHit hit,2,NavMesh.AllAreas))continue;
                    if(cachedPath==null)cachedPath=new NavMeshPath();var path=cachedPath;
                    if(!agent.CalculatePath(hit.position,path)||path.status!=NavMeshPathStatus.PathComplete)continue;
                    agent.isStopped=false;agent.SetPath(path);waiting=false;nextCheck=Time.time+Mathf.Max(18,path.corners.Length*5);return;
                }
                resume=Time.time+2;return;
            }
            if(player&&Vector3.Distance(player.position,transform.position)<.75f){agent.isStopped=true;actor.Animate(0);return;}
            if(agent.isStopped)agent.isStopped=false;
            if(agent.pathPending)return;
            if(agent.remainingDistance<agent.stoppingDistance+.15f||Time.time>nextCheck||agent.pathStatus!=NavMeshPathStatus.PathComplete)
            {
                agent.isStopped=true;waiting=true;resume=Time.time+Random.Range(2f,6f);
                if(role==1)actor.Gesture("Clap");else if(role==2)actor.Gesture("Guard");
            }
        }
    }
}
