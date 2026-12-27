// Dirt on the lens after a blast. C:U hands lensdirt.png to its bloom, which lights the specks up with whatever is
// bright on screen. The game's own bloom cannot be used for that, so the light is gathered here instead.
#ifndef CU_DIRT_CORE
#define CU_DIRT_CORE

float _Dirt; // 0..1

Texture2D _MainTex; SamplerState sampler_MainTex;
Texture2D _DirtTex; SamplerState sampler_DirtTex;

static const float3 CuDirtLuma = float3(0.212673, 0.715152, 0.072175);

// A very soft copy of the screen around a point.
float3 CuGlow(float2 uv)
{
    static const float2 ring[8] =
    {
        float2(1.0, 0.0), float2(0.707, 0.707), float2(0.0, 1.0), float2(-0.707, 0.707),
        float2(-1.0, 0.0), float2(-0.707, -0.707), float2(0.0, -1.0), float2(0.707, -0.707)
    };
    float3 sum = 0.0;
    for (int i = 0; i < 8; i++)
    {
        sum += min(_MainTex.SampleLevel(sampler_MainTex, saturate(uv + ring[i] * float2(0.06, 0.1)), 0).rgb, 4.0);
        sum += min(_MainTex.SampleLevel(sampler_MainTex, saturate(uv + ring[i].yx * float2(0.16, 0.26)), 0).rgb, 4.0);
    }
    return sum / 16.0;
}

float3 CuDirty(float2 uv)
{
    float3 col = _MainTex.SampleLevel(sampler_MainTex, uv, 0).rgb;
    float3 dirt = _DirtTex.Sample(sampler_DirtTex, uv).rgb;
    float speck = saturate(dot(dirt, CuDirtLuma) * 2.0);
    float3 light = CuGlow(uv);

    // Specks block a little of the view and shine in its light. The small constant keeps them visible in the dark.
    col *= 1.0 - 0.6 * speck * _Dirt;
    return col + dirt * (light * 4.5 + 0.03) * _Dirt;
}
#endif
