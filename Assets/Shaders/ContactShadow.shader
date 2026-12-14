Shader "District78/ContactShadow"
{
    Properties { _Color ("Shadow", Color) = (.12,.13,.10,.46) }
    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Offset -1,-1
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color;
            struct a{float4 vertex:POSITION;float2 uv:TEXCOORD0;};
            struct v{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
            v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.uv;return o;}
            fixed4 frag(v i):SV_Target
            {
                float2 p=(i.uv-.5)*2;float a=1-smoothstep(.02,1,dot(p,p));return fixed4(_Color.rgb,_Color.a*a*a);
            }
            ENDCG
        }
    }
}
