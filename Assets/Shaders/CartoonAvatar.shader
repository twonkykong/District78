Shader "District78/CartoonAvatar"
{
    Properties { _Color ("Outfit tint", Color)=(1,1,1,1) }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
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
            fixed4 _Color;
            struct appdata {float4 vertex:POSITION;float3 normal:NORMAL;fixed4 color:COLOR;};
            struct v2f {float4 pos:SV_POSITION;half3 n:TEXCOORD0;float3 world:TEXCOORD1;fixed4 color:COLOR;SHADOW_COORDS(2) UNITY_FOG_COORDS(3)};
            v2f vert(appdata v)
            {
                v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.color=v.color;TRANSFER_SHADOW(o);UNITY_TRANSFER_FOG(o,o.pos);return o;
            }
            fixed4 frag(v2f i):SV_Target
            {
                half3 n=normalize(i.n),l=normalize(UnityWorldSpaceLightDir(i.world)),v=normalize(UnityWorldSpaceViewDir(i.world));
                half shadow=SHADOW_ATTENUATION(i);half diffuse=smoothstep(-.2h,.85h,dot(n,l));
                half3 ambient=lerp(half3(.48,.54,.65),half3(.76,.80,.85),saturate(n.y*.5h+.5h));
                half3 lit=i.color.rgb*lerp(half3(1,1,1),_Color.rgb,1-i.color.a)*(ambient+half3(.55,.45,.32)*diffuse*lerp(.2h,1,shadow));
                half rim=pow(1-saturate(dot(n,v)),3)*saturate(n.y*.55h+.45h);
                lit+=half3(.17,.18,.20)*rim;
                fixed4 col=fixed4(saturate(lit),1);UNITY_APPLY_FOG(i.fogCoord,col);return col;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
