Shader "District78/Courtyard"
{
    Properties
    {
        _Color ("Base Tint", Color) = (1,1,1,1)
        _MainTex ("Surface", 2D) = "white" {}
        _GroundDetail ("Ground variation", Range(0,1)) = 0
        _Weathering ("Facade weathering", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            half _GroundDetail,_Weathering;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 normal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                SHADOW_COORDS(3)
                UNITY_FOG_COORDS(4)
            };
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv,_MainTex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld,v.vertex).xyz;
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half3 l = normalize(UnityWorldSpaceLightDir(i.worldPos));
                half ndl = saturate(dot(n,l));
                half shadow = SHADOW_ATTENUATION(i);
                half3 baseColor = tex2D(_MainTex,i.uv).rgb * _Color.rgb;
                // Broad-scale variation breaks the repeating UV grid without an extra texture sample.
                float2 p=i.worldPos.xz;
                half patch=(sin(p.x*.61+sin(p.y*.35)*2)*sin(p.y*.52+p.x*.18))*.5h+.5h;
                baseColor*=lerp(1,lerp(.93h,1.08h,patch),_GroundDetail);
                half facade=sin(i.worldPos.x*.77+i.worldPos.z*.58+sin(i.worldPos.y*1.9))*.5h+.5h;
                baseColor*=lerp(1,lerp(.94h,1.03h,facade),_Weathering);
                half sky=saturate(n.y*.5h+.5h);
                half3 ambient=lerp(half3(.48,.54,.63),half3(.72,.79,.87),sky);
                half3 sunlight=half3(.58,.47,.32)*smoothstep(0,.85h,ndl)*lerp(.13h,1,shadow);
                half3 lit=baseColor*(ambient+sunlight);
                fixed4 col=fixed4(saturate(lit),1);
                UNITY_APPLY_FOG(i.fogCoord,col);
                return col;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
