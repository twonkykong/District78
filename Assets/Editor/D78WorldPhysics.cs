using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEditor;

namespace District78.Editor
{
    internal static class D78WorldPhysics
    {
        public static void Build(Transform world,DistrictActor player,DistrictActor rival)
        {
            foreach(var t in world.GetComponentsInChildren<Transform>(true))
            {
                var spot=t.GetComponentInParent<DistrictSpot>();
                if(spot&&(spot.kind==SpotKind.Checkpoint||spot.kind==SpotKind.AlbumItem))continue;
                if(t.GetComponent<Collider>()||t.GetComponentInParent<DistrictActor>())continue;
                string n=t.name;
                if(n=="Trunk"){var c=t.gameObject.AddComponent<CapsuleCollider>();c.height=1;c.radius=.5f;continue;}
                if(n=="Seat slat"||n=="Back slat"||n=="Post"||n.StartsWith("Upright",StringComparison.Ordinal)||n=="Corner post"||n=="Locker"||n=="Swing frame"||n=="Swing seat"||n=="Storage side"||n=="Noticeboard post"||n=="Noticeboard frame"||n=="Notice frame"||n=="Notice post"||n=="Counter"||n=="Shelf frame"||n=="Shelter column"||n=="Delivery pallet"||n=="Low flower border"||n=="Soil border"||n=="Painted playground tyre"||n=="Churn body"||n=="Bin body")
                    t.gameObject.AddComponent<BoxCollider>();
                if(n=="fence-low"||n=="planter")
                {
                    var rr=t.GetComponentsInChildren<Renderer>();if(rr.Length==0)continue;
                    var bounds=rr[0].bounds;foreach(var renderer in rr)bounds.Encapsulate(renderer.bounds);
                    var box=t.gameObject.AddComponent<BoxCollider>();box.center=t.InverseTransformPoint(bounds.center);
                    var size=bounds.size;if(Mathf.Abs(t.right.z)>.7f)size=new Vector3(size.z,size.y,size.x);
                    box.size=new Vector3(size.x/Mathf.Abs(t.lossyScale.x),size.y/Mathf.Abs(t.lossyScale.y),size.z/Mathf.Abs(t.lossyScale.z));
                }
            }
            foreach(var actor in world.GetComponentsInChildren<DistrictActor>(true))
            {
                var capsule=actor.gameObject.AddComponent<CapsuleCollider>();capsule.height=2.02f;capsule.center=Vector3.up*1.01f;capsule.radius=.37f;
                // Noncombat pedestrians are soft obstacles only. Keep static world and arena collisions solid.
                capsule.isTrigger=true;
                if(actor.animator)actor.animator.cullingMode=AnimatorCullingMode.CullUpdateTransforms;
                foreach(var t in actor.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;
                var resident=actor.GetComponent<DistrictResident>();
                if(resident)
                {
                    var agent=actor.GetComponent<NavMeshAgent>();if(!agent)agent=actor.gameObject.AddComponent<NavMeshAgent>();
                    agent.height=2.02f;agent.radius=.35f;agent.speed=resident.speed;agent.stoppingDistance=.35f;agent.angularSpeed=300;agent.acceleration=6;
                    resident.player=player.transform;
                }
            }
            var rivalController=rival.gameObject.AddComponent<CharacterController>();rivalController.height=2.04f;rivalController.radius=.37f;rivalController.center=Vector3.up*1.02f;
            // Build from scene collider geometry, excluding actors and moving props. Persist data as an ordinary asset.
            var markups=new List<NavMeshBuildMarkup>();
            foreach(var actor in world.GetComponentsInChildren<DistrictActor>(true))markups.Add(new NavMeshBuildMarkup{root=actor.transform,ignoreFromBuild=true});
            foreach(var door in world.GetComponentsInChildren<DistrictDoor>(true))markups.Add(new NavMeshBuildMarkup{root=door.transform,ignoreFromBuild=true});
            foreach(var body in world.GetComponentsInChildren<Rigidbody>(true))markups.Add(new NavMeshBuildMarkup{root=body.transform,ignoreFromBuild=true});
            var sources=new List<NavMeshBuildSource>();
            UnityEngine.AI.NavMeshBuilder.CollectSources(world,~0,NavMeshCollectGeometry.PhysicsColliders,0,markups,sources);
            var settings=NavMesh.GetSettingsByID(0);settings.agentRadius=.36f;settings.agentHeight=2f;settings.agentClimb=.32f;settings.agentSlope=45;
            var data=UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings,sources,new Bounds(Vector3.zero,new Vector3(202,30,202)),Vector3.zero,Quaternion.identity);
            if(!data)throw new InvalidOperationException("NavMesh baking failed.");
            Directory.CreateDirectory("Assets/Navigation");AssetDatabase.Refresh();
            const string path="Assets/Navigation/YardNavMesh.asset";
            if(AssetDatabase.LoadAssetAtPath<NavMeshData>(path))AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(data,path);
            // Diagnostic checks run against the newly baked data during installation,
            // not against stale scene navigation. They do not alter any quest state.
            var test=NavMesh.AddNavMeshData(data);
            try
            {
                if(NavMesh.SamplePosition(player.transform.position,out NavMeshHit origin,2f,NavMesh.AllAreas))
                {
                    var route=new NavMeshPath();
                    foreach(var s in world.GetComponentsInChildren<DistrictSpot>(true))
                    {
                        if(s.kind!=SpotKind.Crew&&s.kind!=SpotKind.Quest&&s.kind!=SpotKind.Memory&&s.kind!=SpotKind.Reaction&&s.kind!=SpotKind.Courier&&s.kind!=SpotKind.ApartmentEntry&&s.kind!=SpotKind.ClubOffice&&s.kind!=SpotKind.Speed)continue;
                        bool reachable=NavMesh.SamplePosition(s.transform.position,out NavMeshHit target,.65f,NavMesh.AllAreas)
                            &&NavMesh.CalculatePath(origin.position,target.position,NavMesh.AllAreas,route)
                            &&route.status==NavMeshPathStatus.PathComplete;
                        if(reachable)Debug.Log("[District78] Reachable story interaction: "+s.russian);
                        else Debug.LogWarning("[District78] Check access to story interaction: "+s.russian);
                    }
                    foreach(float x in new[]{0f,5.25f})
                    {
                        bool reachable=NavMesh.SamplePosition(new Vector3(x,0,23),out NavMeshHit south,.65f,NavMesh.AllAreas)
                            &&NavMesh.SamplePosition(new Vector3(x,0,25),out NavMeshHit north,.65f,NavMesh.AllAreas)
                            &&NavMesh.CalculatePath(south.position,north.position,NavMesh.AllAreas,route)
                            &&route.status==NavMeshPathStatus.PathComplete;
                        if(!reachable)Debug.LogWarning("[District78] Check playground entrance at x="+x);
                    }
                }
                else Debug.LogWarning("[District78] Could not sample player spawn for story access checks.");
            }
            finally{if(test.valid)test.Remove();}
            world.gameObject.AddComponent<DistrictNavigation>().data=data;
            Debug.Log("[District78] Baked navigation from "+sources.Count+" collider sources.");
        }
    }
}
