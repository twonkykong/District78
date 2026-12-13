Shader "District78/WorldText" {
Properties { _MainTex ("Font", 2D) = "white" {} }
SubShader {
Tags {"Queue"="Transparent" "RenderType"="Transparent"}
Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
struct a {float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
struct v {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.uv;o.color=i.color;return o;}
fixed4 frag(v i):SV_Target {fixed4 c=i.color;c.a*=tex2D(_MainTex,i.uv).a;return c;}
ENDCG
}
}
Fallback Off
}
