Shader "District78/Character"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Original character texture", 2D) = "white" {}
        _Fabric ("Fabric highlight", Range(0,1)) = .3
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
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
            sampler2D _MainTex;float4 _MainTex_ST;fixed4 _Color;half _Fabric;
            struct appdata {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;};
            struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half3 n:TEXCOORD1;float3 world:TEXCOORD2;SHADOW_COORDS(3) UNITY_FOG_COORDS(4)};
            v2f vert(appdata v)
            {
                v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=TRANSFORM_TEX(v.uv,_MainTex);o.n=UnityObjectToWorldNormal(v.normal);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW(o);UNITY_TRANSFER_FOG(o,o.pos);return o;
            }
            fixed4 frag(v2f i):SV_Target
            {
                half3 n=normalize(i.n),l=normalize(UnityWorldSpaceLightDir(i.world)),v=normalize(UnityWorldSpaceViewDir(i.world));
                half shadow=SHADOW_ATTENUATION(i);half diffuse=smoothstep(-.12h,.86h,dot(n,l));
                half3 baseColor=tex2D(_MainTex,i.uv).rgb*_Color.rgb;
                half3 ambient=lerp(half3(.48,.50,.55),half3(.73,.76,.79),saturate(n.y*.5h+.5h));
                half3 lit=baseColor*(ambient+half3(.52,.44,.33)*diffuse*lerp(.18h,1,shadow));
                half rim=pow(1-saturate(dot(n,v)),3)*saturate(n.y*.65h+.35h);
                lit+=half3(.16,.18,.17)*rim*(.4h+_Fabric*.6h);
                fixed4 col=fixed4(saturate(lit),1);UNITY_APPLY_FOG(i.fogCoord,col);return col;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
