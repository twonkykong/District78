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
                if(t.GetComponent<Collider>()||t.GetComponentInParent<DistrictActor>())continue;
                string n=t.name;
                if(n=="Trunk"){var c=t.gameObject.AddComponent<CapsuleCollider>();c.height=1;c.radius=.5f;continue;}
                if(n=="Seat slat"||n=="Back slat"||n=="Post"||n.StartsWith("Upright",StringComparison.Ordinal)||n=="Corner post"||n=="Locker"||n=="Swing frame"||n=="Storage side"||n=="Noticeboard post"||n=="Noticeboard frame"||n=="Counter"||n=="Shelf frame")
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
                var capsule=actor.gameObject.AddComponent<CapsuleCollider>();capsule.center=Vector3.up*.89f;capsule.height=1.78f;capsule.radius=.28f;
                var resident=actor.GetComponent<DistrictResident>();
                if(resident)
                {
                    var agent=actor.GetComponent<NavMeshAgent>();if(!agent)agent=actor.gameObject.AddComponent<NavMeshAgent>();
                    agent.height=1.78f;agent.radius=.28f;agent.speed=resident.speed;agent.stoppingDistance=.35f;agent.angularSpeed=300;agent.acceleration=6;
                    resident.player=player.transform;
                }
            }
            var rivalController=rival.gameObject.AddComponent<CharacterController>();rivalController.height=1.8f;rivalController.radius=.28f;rivalController.center=Vector3.up*.9f;
            // Build from scene collider geometry, excluding actors and moving props. Persist data as an ordinary asset.
            var markups=new List<NavMeshBuildMarkup>();
            foreach(var actor in world.GetComponentsInChildren<DistrictActor>(true))markups.Add(new NavMeshBuildMarkup{root=actor.transform,ignoreFromBuild=true});
            foreach(var door in world.GetComponentsInChildren<DistrictDoor>(true))markups.Add(new NavMeshBuildMarkup{root=door.transform,ignoreFromBuild=true});
            foreach(var body in world.GetComponentsInChildren<Rigidbody>(true))markups.Add(new NavMeshBuildMarkup{root=body.transform,ignoreFromBuild=true});
            var sources=new List<NavMeshBuildSource>();
            UnityEngine.AI.NavMeshBuilder.CollectSources(world,~0,NavMeshCollectGeometry.PhysicsColliders,0,markups,sources);
            var settings=NavMesh.GetSettingsByID(0);settings.agentRadius=.29f;settings.agentHeight=1.75f;settings.agentClimb=.32f;settings.agentSlope=45;
            var data=UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings,sources,new Bounds(Vector3.zero,new Vector3(118,30,118)),Vector3.zero,Quaternion.identity);
            if(!data)throw new InvalidOperationException("NavMesh baking failed.");
            Directory.CreateDirectory("Assets/Navigation");AssetDatabase.Refresh();
            const string path="Assets/Navigation/YardNavMesh.asset";
            if(AssetDatabase.LoadAssetAtPath<NavMeshData>(path))AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(data,path);
            world.gameObject.AddComponent<DistrictNavigation>().data=data;
            Debug.Log("[District78] Baked navigation from "+sources.Count+" collider sources.");
        }
    }
}
