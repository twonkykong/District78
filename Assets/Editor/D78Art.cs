using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace District78.Editor
{
    internal static class D78Art
    {
        public const string Root = "Assets";
        static Shader surfaceShader;
        static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        public static Material Wall, Brick, Roof, Glass, Frame, Asphalt, Path, Grass, Metal, Wood, Skin, Hair, Pants, Shoes, Red, Blue, Cream, Green, Gold, White;
        public static Sprite Panel, ButtonSprite, Circle, Stick, Mark, Icon;
        public static Font UiFont;
        public static AudioClip Music, Ambience, Step, Hit, Success, Click;
        public static void Generate()
        {
            foreach(string d in new[]{"Materials","Textures","Meshes","Sprites","Audio","Prefabs","Scenes"}) Directory.CreateDirectory(Root+"/"+d);
            AssetDatabase.Refresh(); materials.Clear(); meshes.Clear();worldFont=null;
            surfaceShader=Shader.Find("District78/Courtyard");
            if(!surfaceShader||!surfaceShader.isSupported||ShaderUtil.ShaderHasError(surfaceShader)){surfaceShader=Shader.Find("District78/SafeTint");Debug.LogWarning("[District78] Using SafeTint shader fallback.");}
            if(!surfaceShader||!surfaceShader.isSupported||ShaderUtil.ShaderHasError(surfaceShader))throw new InvalidOperationException("No supported tinted world shader.");
            Wall=M("plaster",0xc2aa85,true); Brick=M("brick",0x945b45,true); Roof=M("roof",0x424945,true);
            Glass=M("glass",0x395b69,false); Frame=M("frame",0xe4cfaa,true); Asphalt=M("asphalt",0x666860,true); Path=M("path",0xb5ab94,true);
            Grass=M("grass",0x697b4a,true); Metal=M("metal",0x3e5555,false); Wood=M("wood",0x916345,true); Skin=M("skin",0xc58c67,false);
            Hair=M("hair",0x45332a,false); Pants=M("pants",0x303d48,false); Shoes=M("shoes",0xd3cbb6,false);
            Red=M("red",0x9b443a,false); Blue=M("blue",0x385d67,false); Cream=M("cream",0xe9d9b8,false); Green=M("green",0x6a8457,false);
            Gold=M("gold",0xd2a14e,false); White=M("white",0xf2e5ce,false);
            Panel=SpriteAsset("paper",256,128,0); ButtonSprite=SpriteAsset("button",256,96,1); Circle=SpriteAsset("circle",128,128,2); Stick=SpriteAsset("knob",128,128,3); Mark=SpriteAsset("marker",64,64,4); Icon=SpriteAsset("badge",128,128,5);
            UiFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/GolosText.ttf");
            if(!UiFont)UiFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Music=Wave("evening_loop",16f,0);Ambience=Wave("courtyard_air",8f,1);Step=Wave("step",.17f,2);
            Hit=Wave("impact",.22f,3);Success=Wave("success",.65f,4);Click=Wave("click",.095f,5);
        }
        static Material worldFont;
        public static Material WorldFont()
        {
            if(worldFont)return worldFont;
            string path=Root+"/Materials/world_text.mat";worldFont=AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader=Shader.Find("District78/WorldText");if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException("WorldText shader failed.");
            if(!worldFont){worldFont=new Material(shader);AssetDatabase.CreateAsset(worldFont,path);}
            worldFont.shader=Shader.Find("District78/WorldText");worldFont.mainTexture=UiFont.material.mainTexture;EditorUtility.SetDirty(worldFont);return worldFont;
        }
        public static Color C(int rgb) => new Color(((rgb>>16)&255)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f);
        static Material M(string name,int rgb,bool texture)
        {
            string path=Root+"/Materials/"+name+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader=surfaceShader;
            var mat=existing?existing:new Material(shader){name=name};mat.shader=shader;mat.SetColor("_Color",C(rgb));mat.mainTexture=null;mat.mainTextureScale=Vector2.one;
            if(texture)
            {
                string tp=Root+"/Textures/"+name+".png";var tex=new Texture2D(256,256,TextureFormat.RGB24,false);
                var rng=new System.Random(rgb);
                for(int y=0;y<256;y++)for(int x=0;x<256;x++)
                {
                    float n=.84f+(float)rng.NextDouble()*.12f;float band=Mathf.PerlinNoise(x*.065f,y*.065f);
                    if(name=="brick" && (y%16<2 || (x+(y/16%2)*16)%32<2))n*=.68f;
                    if(name=="asphalt")n*=.84f+.18f*Mathf.PerlinNoise(x*.16f,y*.16f);
                    if(name=="plaster")n*=.88f+.12f*Mathf.PerlinNoise(x*.025f,y*.04f);
                    if(name=="wood")n*=.80f+.18f*Mathf.PerlinNoise(x*.16f,y*.015f);
                    if(name=="grass")n*=.80f+.20f*Mathf.PerlinNoise(x*.09f,y*.08f);
                    if(name=="path" && (x%32==0||y%32==0))n*=.68f;
                    n*=.88f+band*.14f;n=Mathf.Clamp01(n);tex.SetPixel(x,y,new Color(n,n,n));
                }
                tex.Apply();File.WriteAllBytes(tp,tex.EncodeToPNG());Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(tp,ImportAssetOptions.ForceSynchronousImport);
                mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(tp);mat.mainTextureScale=Vector2.one*(name=="grass"?110:name=="asphalt"?36:name=="path"?16:3);
            }
            if(!existing)AssetDatabase.CreateAsset(mat,path);else EditorUtility.SetDirty(mat);materials[name]=mat;return mat;
        }
        static Sprite SpriteAsset(string name,int w,int h,int type)
        {
            string path=Root+"/Sprites/"+name+".png";
            {
                var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
                for(int y=0;y<h;y++)for(int x=0;x<w;x++)
                {
                    float u=(x+.5f)/w,v=(y+.5f)/h;float d;
                    if(type==2||type==3||type==5)d=.47f-Vector2.Distance(new Vector2(u,v),new Vector2(.5f,.5f));
                    else if(type==4)d=.42f-(Mathf.Abs(u-.5f)+Mathf.Abs(v-.5f));
                    else {float rad=12;Vector2 q=new Vector2(Mathf.Abs(x-w*.5f)-w*.5f+rad,Mathf.Abs(y-h*.5f)-h*.5f+rad);d=(rad-new Vector2(Mathf.Max(0,q.x),Mathf.Max(0,q.y)).magnitude)/Mathf.Min(w,h);}
                    float a=Mathf.Clamp01(d*Mathf.Min(w,h));float edge=Mathf.Clamp01(d*35);
                    float noise=(Mathf.PerlinNoise(x*.17f,y*.17f)-.5f)*.045f;
                    float shade=Mathf.Clamp01(.82f+v*.16f+noise-(1-edge)*.12f);
                    if(type==5 && (Mathf.Abs(u-.5f)<.035f||Mathf.Abs(v-.5f)<.035f))shade=.55f;
                    if(type==2 && d>.035f && d<.065f)shade=.6f;
                    tex.SetPixel(x,y,new Color(shade,shade,shade,a));
                }
                tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
            }
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
            if(type<2)importer.spriteBorder=new Vector4(16,16,16,16);importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        static AudioClip Wave(string name,float seconds,int kind)
        {
            string path=Root+"/Audio/"+name+".wav";
            if(!File.Exists(path))
            {
                int rate=22050,n=Mathf.RoundToInt(rate*seconds);var rand=new System.Random(78+kind);
                using(var fs=File.Create(path))using(var b=new BinaryWriter(fs))
                {
                    b.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));b.Write(36+n*2);b.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));b.Write(16);b.Write((short)1);b.Write((short)1);b.Write(rate);b.Write(rate*2);b.Write((short)2);b.Write((short)16);b.Write(System.Text.Encoding.ASCII.GetBytes("data"));b.Write(n*2);
                    float smooth=0;
                    for(int i=0;i<n;i++)
                    {
                        float t=i/(float)rate;float noise=(float)rand.NextDouble()*2-1;smooth=Mathf.Lerp(smooth,noise,.045f);
                        float env=Mathf.Clamp01(t*65)*Mathf.Clamp01((seconds-t)*35),s=0;
                        if(kind==0)
                        {
                            float beat=t%2;int chord=Mathf.FloorToInt(t/4)%4;float[] roots={110,130.81f,146.83f,98};
                            float r=roots[chord];float pulse=Mathf.Exp(-beat*2.7f);
                            s=(Mathf.Sin(t*r*6.28318f)+.4f*Mathf.Sin(t*r*1.5f*6.28318f)+.24f*Mathf.Sin(t*r*2.5f*6.28318f))*.09f*pulse+.035f*Mathf.Sin(t*r*.5f*6.28318f)*Mathf.Sin(beat*1.57f);
                        }
                        if(kind==1)s=smooth*.17f+Mathf.Sin(t*6.28318f*42)*.009f;
                        if(kind==2)s=(smooth*.65f+noise*.12f)*Mathf.Exp(-t*27);
                        if(kind==3)s=(Mathf.Sin(t*(110-t*180)*6.28318f)*.42f+noise*.21f)*Mathf.Exp(-t*22);
                        if(kind==4){float note=t<.18f?523.25f:t<.36f?659.25f:783.99f;s=.25f*Mathf.Sin(t*note*6.28318f)*Mathf.Exp(-(t%.18f)*7);}
                        if(kind==5)s=(noise*.25f+Mathf.Sin(t*900*6.28318f)*.12f)*Mathf.Exp(-t*65);
                        b.Write((short)(Mathf.Clamp(s*env,-1,1)*32760));
                    }
                }
            }
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        public static GameObject Node(string name,Transform parent,Vector3 p)
        {
            var go=new GameObject(name);if(parent)go.transform.SetParent(parent,false);go.transform.localPosition=p;return go;
        }
        static Mesh SaveMesh(string name,Mesh mesh)
        {
            string path=Root+"/Meshes/"+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            mesh.name=name;mesh.RecalculateNormals();mesh.RecalculateBounds();
            if(old){EditorUtility.CopySerialized(mesh,old);Object.DestroyImmediate(mesh);EditorUtility.SetDirty(old);return old;}
            AssetDatabase.CreateAsset(mesh,path);return mesh;
        }
        static Mesh BoxMesh()
        {
            if(meshes.TryGetValue("beveled",out var old))return old;
            // Each face is an independent UV island.
            var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
            Vector3[] normals={Vector3.forward,Vector3.back,Vector3.right,Vector3.left,Vector3.up,Vector3.down};
            foreach(Vector3 n in normals)
            {
                Vector3 a=Mathf.Abs(n.y)>.9f?Vector3.right:Vector3.Cross(Vector3.up,n);
                Vector3 b=Vector3.Cross(n,a);int o=v.Count;
                v.Add(n*.5f-a*.5f-b*.5f);v.Add(n*.5f+a*.5f-b*.5f);v.Add(n*.5f+a*.5f+b*.5f);v.Add(n*.5f-a*.5f+b*.5f);
                uv.Add(Vector2.zero);uv.Add(Vector2.right);uv.Add(Vector2.one);uv.Add(Vector2.up);
                tri.AddRange(new[]{o,o+1,o+2,o,o+2,o+3});
            }
            var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);
            return meshes["beveled"]=SaveMesh("architectural_panel",m);
        }
        public static GameObject Part(string name,Transform parent,Vector3 p,Vector3 size,Material mat,bool collider=false)
        {
            var go=Node(name,parent,p);go.transform.localScale=size;go.AddComponent<MeshFilter>().sharedMesh=BoxMesh();go.AddComponent<MeshRenderer>().sharedMaterial=mat;
            if(collider)go.AddComponent<BoxCollider>();return go;
        }
        static Mesh Profile(string id,float[] radii,float[] heights,int sides=12)
        {
            if(meshes.TryGetValue(id,out var old))return old;
            var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
            for(int y=0;y<radii.Length;y++)for(int i=0;i<=sides;i++)
            {
                float a=i*2*Mathf.PI/sides;v.Add(new Vector3(Mathf.Cos(a)*radii[y],heights[y],Mathf.Sin(a)*radii[y]));uv.Add(new Vector2(i/(float)sides,y/(float)(radii.Length-1)));
            }
            for(int y=0;y<radii.Length-1;y++)for(int i=0;i<sides;i++){int a=y*(sides+1)+i,b=a+sides+1;tri.AddRange(new[]{a,b,a+1,a+1,b,b+1});}
            var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);
            return meshes[id]=SaveMesh(id,m);
        }
        public static GameObject Form(string name,Transform parent,Vector3 p,Vector3 size,Material mat,string shape="round")
        {
            Mesh m;
            switch(shape)
            {
                case "torso":m=Profile("tailored_jacket",new[]{.02f,.36f,.42f,.48f,.42f,.29f,.015f},new[]{-.5f,-.46f,-.17f,.24f,.39f,.48f,.5f},16);break;
                case "limb":m=Profile("tailored_limb",new[]{.015f,.37f,.48f,.41f,.34f,.02f},new[]{-.5f,-.46f,-.32f,.15f,.45f,.5f},12);break;
                case "tube":m=Profile("tube",new[]{0f,.5f,.5f,0f},new[]{-.5f,-.5f,.5f,.5f},12);break;
                case "head":m=Profile("head",new[]{.015f,.27f,.43f,.48f,.48f,.4f,.24f,.015f},new[]{-.5f,-.45f,-.27f,-.02f,.21f,.36f,.46f,.5f},16);break;
                default:m=Profile("rounded_prop",new[]{.01f,.31f,.46f,.5f,.46f,.31f,.01f},new[]{-.5f,-.4f,-.23f,0,.23f,.4f,.5f},14);break;
            }
            var go=Node(name,parent,p);go.transform.localScale=size;go.AddComponent<MeshFilter>().sharedMesh=m;go.AddComponent<MeshRenderer>().sharedMaterial=mat;return go;
        }
        public static GameObject Rod(string name,Transform parent,Vector3 a,Vector3 b,float width,Material mat)
        {
            var go=Form(name,parent,(a+b)*.5f,new Vector3(width,Vector3.Distance(a,b),width),mat,"tube");go.transform.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);return go;
        }
        public static DistrictActor Person(string name,Material jacket,bool female=false)
        {
            string modelPath="Assets/Models/Characters/"+(female?"kenney_female":"kenney_skater")+".fbx";
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Models/Characters/"+(female?"kenney_female":"kenney_skater")+".png");
            if(!prefab||!tex){Debug.LogError("[District78] Character FBX or texture missing. Using emergency character.");return ProceduralPerson(name,jacket);}
            var root=Node(name,null,Vector3.zero);
            var rig=Node("Character Visual",root.transform,Vector3.zero);
            var model=(GameObject)PrefabUtility.InstantiatePrefab(prefab,rig.transform);
            model.transform.localPosition=Vector3.zero;
            model.transform.localRotation=Quaternion.identity;
            var skins=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if(skins.Length==0){Object.DestroyImmediate(root);Debug.LogError("[District78] FBX has no skinned mesh.");return ProceduralPerson(name,jacket);}
            var bounds=skins[0].bounds;foreach(var skin in skins)bounds.Encapsulate(skin.bounds);
            model.transform.localScale*=(female?1.69f:1.83f)/Mathf.Max(.001f,bounds.size.y);
            bounds=skins[0].bounds;foreach(var skin in skins)bounds.Encapsulate(skin.bounds);
            model.transform.localPosition+=new Vector3(-bounds.center.x,-bounds.min.y,-bounds.center.z);
            string matName=jacket==Red?"player_clothing":jacket==Blue?"rival_clothing":"neighbor_clothing";
            if(female)matName+="_female";
            string matPath=Root+"/Materials/"+matName+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if(!mat){mat=new Material(surfaceShader);AssetDatabase.CreateAsset(mat,matPath);}
            mat.shader=surfaceShader;mat.color=jacket==Red?Color.white:jacket==Blue?C(0xc5d5e0):C(0xdad1af);mat.mainTexture=tex;mat.mainTextureScale=Vector2.one;EditorUtility.SetDirty(mat);
            foreach(var skin in skins){var slots=skin.sharedMaterials;for(int i=0;i<slots.Length;i++)slots[i]=mat;skin.sharedMaterials=slots;skin.updateWhenOffscreen=false;var expanded=skin.localBounds;expanded.Expand(expanded.size*.45f);skin.localBounds=expanded;}
            foreach(var anim in model.GetComponentsInChildren<Animator>(true))anim.enabled=false;
            foreach(var anim in model.GetComponentsInChildren<Animation>(true))anim.enabled=false;
            var actor=root.AddComponent<DistrictActor>();actor.visual=rig.transform;actor.jacket=skins[0];
            Transform Find(string n){foreach(var bone in model.GetComponentsInChildren<Transform>(true))if(bone.name==n||bone.name.EndsWith(":"+n,StringComparison.Ordinal))return bone;return null;}
            actor.torso=Find("Spine");actor.leftArm=Find("LeftArm");actor.rightArm=Find("RightArm");actor.leftLeg=Find("LeftUpLeg");actor.rightLeg=Find("RightUpLeg");
            actor.leftForearm=Find("LeftForeArm");actor.rightForearm=Find("RightForeArm");actor.leftShin=Find("LeftLeg");actor.rightShin=Find("RightLeg");
            actor.leftHand=Find("LeftHand");actor.rightHand=Find("RightHand");actor.leftFoot=Find("LeftFoot");actor.rightFoot=Find("RightFoot");
            actor.skinnedRig=actor.leftArm&&actor.rightArm&&actor.leftLeg&&actor.rightLeg&&actor.leftForearm&&actor.rightForearm&&actor.leftShin&&actor.rightShin&&actor.leftHand&&actor.rightHand&&actor.leftFoot&&actor.rightFoot;
            if(!actor.skinnedRig){Object.DestroyImmediate(root);Debug.LogError("[District78] Character FBX bone mapping incomplete.");return ProceduralPerson(name,jacket);}
            actor.InitializeRig();
            return actor;
        }
        static DistrictActor ProceduralPerson(string name,Material jacket)
        {
            var root=Node(name,null,Vector3.zero);var actor=root.AddComponent<DistrictActor>();actor.visual=Node("Rig",root.transform,Vector3.zero).transform;
            Transform rig=actor.visual;actor.torso=Node("Upper body",rig,new Vector3(0,1.23f,0)).transform;
            actor.jacket=Form("Tailored tracksuit",actor.torso,Vector3.zero,new Vector3(.65f,.73f,.39f),jacket,"torso").GetComponent<Renderer>();
            Part("Zipper",actor.torso,new Vector3(0,.01f,.19f),new Vector3(.018f,.49f,.014f),Cream);
            Form("Ribbed waist",actor.torso,new Vector3(0,-.28f,0),new Vector3(.48f,.12f,.34f),jacket,"tube");
            Form("Standing collar",actor.torso,new Vector3(0,.34f,0),new Vector3(.25f,.14f,.25f),jacket,"tube");
            for(int s=-1;s<=1;s+=2){var pocket=Part("Pocket welt",actor.torso,new Vector3(s*.16f,-.17f,.18f),new Vector3(.13f,.018f,.016f),Roof);pocket.transform.localRotation=Quaternion.Euler(0,0,s*24);}
            Part("Back number panel",actor.torso,new Vector3(0,.07f,-.19f),new Vector3(.24f,.14f,.012f),jacket);
            Form("Hips",rig,new Vector3(0,.91f,0),new Vector3(.53f,.3f,.33f),Pants,"torso");
            Form("Neck",rig,new Vector3(0,1.59f,0),new Vector3(.19f,.17f,.19f),Skin,"tube");
            Transform head=Node("Head",rig,new Vector3(0,1.78f,0)).transform;
            Form("Face",head,Vector3.zero,new Vector3(.33f,.39f,.33f),Skin,"head");
            Form("Hair",head,new Vector3(0,.13f,-.035f),new Vector3(.35f,.2f,.35f),Hair,"head");
            for(int i=-1;i<=1;i+=2)
            {
                Form("Ear",head,new Vector3(i*.16f,-.02f,0),new Vector3(.085f,.13f,.08f),Skin);
                Part("Eye",head,new Vector3(i*.065f,.025f,.15f),new Vector3(.043f,.022f,.019f),Hair);
                Part("Brow",head,new Vector3(i*.065f,.065f,.15f),new Vector3(.06f,.018f,.019f),Hair);
                Transform arm=Node(i<0?"Arm L":"Arm R",rig,new Vector3(i*.32f,1.46f,0)).transform;
                Form("Sleeve",arm,new Vector3(i*.035f,-.23f,0),new Vector3(.21f,.54f,.23f),jacket,"limb");
                Part("Sleeve stripe",arm,new Vector3(i*.09f,-.23f,.09f),new Vector3(.029f,.37f,.02f),Cream);
                Form("Ribbed cuff",arm,new Vector3(i*.035f,-.45f,0),new Vector3(.15f,.085f,.17f),jacket,"tube");
                Form("Hand",arm,new Vector3(i*.035f,-.54f,0),new Vector3(.135f,.16f,.145f),Skin,"head");
                Transform leg=Node(i<0?"Leg L":"Leg R",rig,new Vector3(i*.145f,.86f,0)).transform;
                Form("Track pants",leg,new Vector3(0,-.35f,0),new Vector3(.255f,.72f,.28f),Pants,"limb");
                Form("Sneaker",leg,new Vector3(0,-.72f,.065f),new Vector3(.24f,.19f,.39f),Shoes);
                Part("Sole",leg,new Vector3(0,-.79f,.065f),new Vector3(.21f,.035f,.34f),Roof);
                if(i<0){actor.leftArm=arm;actor.leftLeg=leg;}else{actor.rightArm=arm;actor.rightLeg=leg;}
            }
            Form("Nose",head,new Vector3(0,-.025f,.152f),new Vector3(.07f,.09f,.09f),Skin);
            Part("Mouth",head,new Vector3(0,-.085f,.148f),new Vector3(.08f,.013f,.02f),Hair);
            return actor;
        }
        public static GameObject Imported(string file,Transform parent,Vector3 pos,float height,Material overrideMaterial=null)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Kenney/"+file+".fbx");
            if(!prefab)throw new InvalidOperationException("Missing Kenney model "+file);
            var wrapper=Node(file,parent,pos);var model=(GameObject)PrefabUtility.InstantiatePrefab(prefab,wrapper.transform);
            model.transform.localPosition=Vector3.zero;
            var renderers=model.GetComponentsInChildren<Renderer>();if(renderers.Length==0)throw new InvalidOperationException("No renderer: "+file);Bounds bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            float scale=height/Mathf.Max(.01f,bounds.size.y);model.transform.localScale*=scale;
            bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            model.transform.position+=wrapper.transform.position-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            foreach(var r in renderers)
            {
                var original=r.sharedMaterials;
                for(int i=0;i<original.Length;i++)
                {
                    if(overrideMaterial){original[i]=overrideMaterial;continue;}
                    var palette=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Models/Kenney/Textures/colormap.png");
                    string key="kenney_palette";
                    if(!materials.TryGetValue(key,out var remap))
                    {
                        string path=Root+"/Materials/"+key+".mat";remap=AssetDatabase.LoadAssetAtPath<Material>(path);
                        if(!remap){remap=new Material(surfaceShader);AssetDatabase.CreateAsset(remap,path);}
                        remap.shader=surfaceShader;remap.color=Color.white;remap.mainTexture=palette;EditorUtility.SetDirty(remap);
                        materials[key]=remap;
                    }
                    original[i]=remap;
                }
                r.sharedMaterials=original;
            }
            return wrapper;
        }
    }
}
