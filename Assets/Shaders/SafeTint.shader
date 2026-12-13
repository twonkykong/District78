Shader "District78/SafeTint"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_ST; fixed4 _Color;
            struct a {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;};
            struct v {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half light:TEXCOORD1;};
            v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=TRANSFORM_TEX(i.uv,_MainTex);o.light=.55h+.45h*saturate(dot(UnityObjectToWorldNormal(i.normal),normalize(float3(-.4,.8,-.4))));return o;}
            fixed4 frag(v i):SV_Target{return fixed4(tex2D(_MainTex,i.uv).rgb*_Color.rgb*i.light,1);}
            ENDCG
        }
    }
    Fallback Off
}
