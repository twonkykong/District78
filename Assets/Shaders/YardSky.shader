Shader "District78/Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct a { float4 vertex : POSITION; };
            struct v { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            v vert(a i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.ray=i.vertex.xyz;return o;}
            fixed4 frag(v i):SV_Target
            {
                float3 d=normalize(i.ray);
                float t=saturate(d.y*1.4);
                float3 sky=lerp(float3(.83,.88,.86),float3(.33,.63,.88),t);
                float sun=saturate(dot(d,normalize(float3(-.5,.37,.5))));
                sky+=float3(.20,.12,.045)*pow(sun,12);
                sky=lerp(sky,float3(1,.91,.68),pow(sun,180));
                return fixed4(saturate(sky),1);
            }
            ENDCG
        }
    }
    Fallback Off
}
