using System;
using UnityEditor;
using UnityEngine;

namespace District78.Editor
{
    // Build an editable morph from the existing CC0 rig's bind poses.
    // The animation hierarchy and bind poses are never changed.
    internal static class D78CharacterShape
    {
        const string Shape="D78_Athletic";
        internal static void Build(SkinnedMeshRenderer skin,int modelId,int meshIndex)
        {
            Mesh source=skin.sharedMesh;
            if(!source)return;
            string path="Assets/Meshes/Athletic_"+modelId+"_"+meshIndex+".asset";
            var saved=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(saved&&saved.GetBlendShapeIndex(Shape)>=0){skin.sharedMesh=saved;return;}
            if(!source.isReadable)throw new InvalidOperationException("Unreadable character mesh "+source.name);
            var mesh=UnityEngine.Object.Instantiate(source);mesh.name="District78 athletic "+modelId+" "+meshIndex;
            var bones=skin.bones;var bind=mesh.bindposes;var weights=mesh.boneWeights;var verts=mesh.vertices;
            if(bones.Length==0||bind.Length!=bones.Length||weights.Length!=verts.Length)
            {UnityEngine.Object.DestroyImmediate(mesh);return;}
            var centers=new Vector3[bones.Length];var axes=new Vector3[bones.Length];var gains=new float[bones.Length];
            for(int i=0;i<bones.Length;i++)centers[i]=bind[i].inverse.MultiplyPoint3x4(Vector3.zero);
            for(int i=0;i<bones.Length;i++)
            {
                if(!bones[i])continue;
                string n=bones[i].name.ToLowerInvariant();
                string child=n.Contains("upperarm")?"lowerarm":n.Contains("lowerarm")?"middlehand":n.Contains("upperleg")?"lowerleg":n.Contains("lowerleg")?"foot":n.Contains("hips")?"torso":n.Contains("torso")?"neck":"";
                gains[i]=n.Contains("upperarm") ? .47f:n.Contains("lowerarm") ? .28f:n.Contains("upperleg") ? .35f:n.Contains("lowerleg") ? .22f:n.Contains("torso") ? .40f:n.Contains("hips") ? .20f:0;
                if(gains[i]==0)continue;
                int best=-1;float min=float.MaxValue;
                for(int j=0;j<bones.Length;j++)
                {
                    if(!bones[j]||j==i||child.Length==0||!bones[j].name.ToLowerInvariant().Contains(child))continue;
                    if((n.EndsWith(".l")&&!bones[j].name.ToLowerInvariant().EndsWith(".l"))||(n.EndsWith(".r")&&!bones[j].name.ToLowerInvariant().EndsWith(".r")))continue;
                    float dist=(centers[j]-centers[i]).sqrMagnitude;if(dist<min){min=dist;best=j;}
                }
                if(best<0||min<1e-10f){gains[i]=0;continue;}
                axes[i]=(centers[best]-centers[i]).normalized;
            }
            var delta=new Vector3[verts.Length];
            for(int v=0;v<verts.Length;v++)
            {
                var w=weights[v];Vector3 point=verts[v];
                Vector3 Shift(int i,float weight)
                {
                    if(i<0||i>=gains.Length||weight<=0||gains[i]<=0)return Vector3.zero;
                    Vector3 d=point-centers[i];
                    Vector3 radial=d-Vector3.Project(d,axes[i]);
                    return radial*(gains[i]*weight);
                }
                delta[v]=Shift(w.boneIndex0,w.weight0)+Shift(w.boneIndex1,w.weight1)+Shift(w.boneIndex2,w.weight2)+Shift(w.boneIndex3,w.weight3);
            }
            var zero=new Vector3[verts.Length];var originalNormals=mesh.normals;
            var shaped=new Vector3[verts.Length];for(int i=0;i<verts.Length;i++)shaped[i]=verts[i]+delta[i];
            var normalDelta=new Vector3[verts.Length];
            if(originalNormals.Length==verts.Length)
            {
                mesh.vertices=shaped;mesh.RecalculateNormals();var normals=mesh.normals;
                for(int i=0;i<verts.Length;i++)normalDelta[i]=normals[i]-originalNormals[i];
                mesh.vertices=verts;mesh.normals=originalNormals;
            }
            mesh.AddBlendShapeFrame(Shape,100,delta,normalDelta,zero);
            mesh.RecalculateBounds();var bounds=mesh.bounds;bounds.Expand(bounds.size*.40f);mesh.bounds=bounds;
            if(saved){EditorUtility.CopySerialized(mesh,saved);UnityEngine.Object.DestroyImmediate(mesh);mesh=saved;EditorUtility.SetDirty(mesh);}
            else AssetDatabase.CreateAsset(mesh,path);
            skin.sharedMesh=mesh;
        }
    }
}
