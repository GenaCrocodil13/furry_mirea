Shader "Campus/Depth Text"
{
    Properties { _MainTex ("Font", 2D) = "white" {} _NightVisibility ("Minimum ink brightness", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest LEqual
        CGPROGRAM
        #pragma surface surf Lambert alpha:fade vertex:vert fullforwardshadows nolightmap nodynlightmap
        sampler2D _MainTex;
        float _NightVisibility;
        struct Input { float2 uv_MainTex; fixed4 color; };
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input,o);
            o.color=v.color;
        }
        void surf(Input i, inout SurfaceOutput o)
        {
            o.Albedo=i.color.rgb;
            o.Emission=i.color.rgb*_NightVisibility;
            o.Alpha=i.color.a*tex2D(_MainTex,i.uv_MainTex).a;
        }
        ENDCG
    }
    Fallback Off
}
