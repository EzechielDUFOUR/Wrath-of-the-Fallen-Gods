Shader "Custom/TerrainShader"
{
    Properties
    {
        _GrassTex ("Grass Texture", 2D) = "white" {}
        _RockTex ("Rock Texture", 2D) = "white" {}

        _MinHeight ("Min Height", Float) = -150
        _MaxHeight ("Max Height", Float) = 0

        _BlendStrength ("Blend Strength", Float) = 10
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            sampler2D _GrassTex;
            sampler2D _RockTex;

            float _MinHeight;
            float _MaxHeight;
            float _BlendStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float height : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                float3 worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.height = worldPos.y;

                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float h = saturate((i.height - _MinHeight) / (_MaxHeight - _MinHeight));

                // transition douce
                float blend = smoothstep(0.5 - 0.5/_BlendStrength, 0.5 + 0.5/_BlendStrength, h);

                fixed4 grass = tex2D(_GrassTex, i.uv * 10);
                fixed4 rock = tex2D(_RockTex, i.uv * 10);

                return lerp(rock, grass, blend);
            }
            ENDCG
        }
    }
}