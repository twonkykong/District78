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
                float3 sky=lerp(float3(.91,.85,.73),float3(.31,.59,.79),t);
                float2 q=d.xz/max(.16,d.y+.30);
                float cloud=sin(q.x*4.8+sin(q.y*3.1))*sin(q.y*5.2+sin(q.x*2.7));
                cloud+=.24*sin(q.x*13.0+q.y*8.0);
                float wisps=smoothstep(.57,.98,cloud)*smoothstep(.025,.20,d.y)*(1-smoothstep(.62,.95,d.y));
                sky=lerp(sky,float3(.96,.91,.80),wisps*.47);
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
