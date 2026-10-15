Shader "Hidden/CampusAtmosphere"
{
    Properties { _MainTex ("Scene", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 frag(v2f_img i) : SV_Target
            {
                float3 c = tex2D(_MainTex, i.uv).rgb;
                // Compress HDR flashlight highlights so nearby faces retain detail.
                c = max(c, 0);
                c = c / (1 + c);
                float luminance = dot(c, float3(.2126, .7152, .0722));
                c = lerp(luminance.xxx, c, .88);
                float2 p = (i.uv - .5) * 2;
                float vignette = 1 - smoothstep(.38, 1.4, length(p)) * .56;
                c *= vignette;
                return fixed4(c, 1);
            }
            ENDCG
        }
    }
}
