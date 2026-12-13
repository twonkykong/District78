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
        bool waiting=true;
        void Start()
        {
            agent=GetComponent<NavMeshAgent>();agent.speed=speed;target=Random.Range(0,Mathf.Max(1,route==null?0:route.Length));
            resume=Time.time+delay;
            if(NavMesh.SamplePosition(transform.position,out NavMeshHit hit,2,NavMesh.AllAreas))agent.Warp(hit.position);
        }
        void Update()
        {
            if(!agent||!agent.isOnNavMesh||route==null||route.Length==0){actor.Animate(0);return;}
            actor.Animate(agent.velocity.magnitude);
            if(waiting)
            {
                if(Time.time<resume)return;
                for(int tries=0;tries<route.Length;tries++)
                {
                    target=(target+1+Random.Range(0,2))%route.Length;
                    if(!NavMesh.SamplePosition(route[target],out NavMeshHit hit,2,NavMesh.AllAreas))continue;
                    var path=new NavMeshPath();
                    if(!agent.CalculatePath(hit.position,path)||path.status!=NavMeshPathStatus.PathComplete)continue;
                    agent.isStopped=false;agent.SetPath(path);waiting=false;nextCheck=Time.time+18;return;
                }
                resume=Time.time+2;return;
            }
            if(player&&Vector3.Distance(player.position,transform.position)<.95f){agent.isStopped=true;return;}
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
