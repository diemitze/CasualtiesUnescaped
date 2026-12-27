// Drunk: two clean pictures sliding apart and together again. Not from Casualties: Unknown.
#ifndef CU_DOUBLE_CORE
#define CU_DOUBLE_CORE

float  _CuTime;      // seconds
float  _Double;      // 0..1, how far the pictures are apart

Texture2D _MainTex;  SamplerState sampler_MainTex;

// Past the edge the view is mirrored, so that no smeared lines show.
float3 CuDoubleSource(float2 uv)
{
    uv = 1.0 - abs(1.0 - abs(uv));
    return _MainTex.SampleLevel(sampler_MainTex, uv, 0).rgb;
}

float3 CuDoubled(float2 uv)
{
    float far = _Double * (0.0075 + 0.0045 * sin(_CuTime * 0.9));
    float2 way = float2(far, far * 0.5 * sin(_CuTime * 0.55));
    return 0.55 * CuDoubleSource(uv + way) + 0.45 * CuDoubleSource(uv - way);
}
#endif
