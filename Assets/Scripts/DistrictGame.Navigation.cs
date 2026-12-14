using System.Collections.Generic;
using UnityEngine;
namespace District78
{
    public sealed partial class DistrictGame
    {
        public Material navigationGold,navigationEdge;
        Transform navigationTarget,navigationArrow,navigationBeacon;
        Vector3 navigationDirection;
        Mesh navigationMesh;
        bool arrowReady;
        void SetNavigation(Transform target,Vector3 direction)
        {
            if(navigationTarget!=target)arrowReady=false;
            navigationTarget=target;navigationDirection=direction;
            if(!target)HideNavigationMeshes();
        }
        void HideNavigationMeshes()
        {
            if(navigationArrow&&navigationArrow.gameObject.activeSelf)navigationArrow.gameObject.SetActive(false);
            if(navigationBeacon&&navigationBeacon.gameObject.activeSelf)navigationBeacon.gameObject.SetActive(false);
        }
        public void RenderNavigation()
        {
            if(!started||mode!=Mode.World||ads.Busy){HideNavigationMeshes();return;}
            RenderRadar();
            if(!navigationTarget||!navigationTarget.gameObject.activeInHierarchy||!motor.view||!navigationGold){HideNavigationMeshes();return;}
            Vector3 player=motor.transform.position,delta=navigationTarget.position-player;
            Vector3 heading=navigationDirection;heading.y=0;
            float distance=delta.magnitude;
            if(!navigationArrow)CreateNavigationMeshes();
            float t=Time.unscaledTime,bob=Mathf.Sin(t*4.2f)*.10f;
            bool showArrow=heading.sqrMagnitude>.04f&&distance>2.2f;
            if(navigationArrow.gameObject.activeSelf!=showArrow)navigationArrow.gameObject.SetActive(showArrow);
            if(showArrow)
            {
                Quaternion target=Quaternion.LookRotation(heading,Vector3.up);
                if(!arrowReady){navigationArrow.rotation=target;arrowReady=true;}
                else navigationArrow.rotation=Quaternion.RotateTowards(navigationArrow.rotation,target,420*Time.unscaledDeltaTime);
                navigationArrow.position=player+Vector3.up*(2.85f+bob);
                navigationArrow.localScale=Vector3.one*.91f;
            }
            bool showBeacon=distance<38&&Mathf.Abs(delta.y)<5;
            if(navigationBeacon.gameObject.activeSelf!=showBeacon)navigationBeacon.gameObject.SetActive(showBeacon);
            if(showBeacon)
            {
                navigationBeacon.position=navigationTarget.position+Vector3.up*(2.95f+bob);
                navigationBeacon.rotation=Quaternion.Euler(90,t*36,0);
                navigationBeacon.localScale=Vector3.one*.77f;
            }
        }
        void CreateNavigationMeshes()
        {
            // Shared extruded low-poly arrow, no collider and no additional texture.
            Vector2[] outline={new Vector2(-.20f,-.52f),new Vector2(.20f,-.52f),new Vector2(.20f,.06f),new Vector2(.48f,.06f),new Vector2(0,.69f),new Vector2(-.48f,.06f),new Vector2(-.20f,.06f)};
            int[] cap={0,1,2,0,2,6,5,3,4};
            var vertices=new List<Vector3>();var uv=new List<Vector2>();var face=new List<int>();var edge=new List<int>();
            Vector3 P(int i,float y)=>new Vector3(outline[i].x,y,outline[i].y);
            void Tri(Vector3 a,Vector3 b,Vector3 c,List<int> indices)
            {
                int i=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);
                uv.Add(new Vector2(a.x+.5f,a.z+.52f));uv.Add(new Vector2(b.x+.5f,b.z+.52f));uv.Add(new Vector2(c.x+.5f,c.z+.52f));
                indices.Add(i);indices.Add(i+1);indices.Add(i+2);
            }
            for(int i=0;i<cap.Length;i+=3)
            {
                int a=cap[i],b=cap[i+1],c=cap[i+2];
                Tri(P(a,.12f),P(c,.12f),P(b,.12f),face);
                Tri(P(a,-.12f),P(b,-.12f),P(c,-.12f),face);
            }
            for(int i=0;i<outline.Length;i++)
            {
                int j=(i+1)%outline.Length;
                Tri(P(i,-.12f),P(i,.12f),P(j,.12f),edge);
                Tri(P(i,-.12f),P(j,.12f),P(j,-.12f),edge);
            }
            navigationMesh=new Mesh{name="District 3D waypoint"};navigationMesh.SetVertices(vertices);navigationMesh.SetUVs(0,uv);navigationMesh.subMeshCount=2;
            navigationMesh.SetTriangles(face,0);navigationMesh.SetTriangles(edge,1);navigationMesh.RecalculateNormals();navigationMesh.RecalculateBounds();
            Transform Make(string name)
            {
                var g=new GameObject(name);g.transform.SetParent(transform,false);
                g.AddComponent<MeshFilter>().sharedMesh=navigationMesh;
                var renderer=g.AddComponent<MeshRenderer>();renderer.sharedMaterials=new[]{navigationGold,navigationEdge?navigationEdge:navigationGold};
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;g.layer=2;
                g.SetActive(false);return g.transform;
            }
            navigationArrow=Make("3D route arrow");navigationBeacon=Make("3D destination beacon");
        }
        public void ReleaseNavigationMesh(){if(navigationMesh)Destroy(navigationMesh);}
    }
}
