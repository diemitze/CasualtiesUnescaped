// Brain damage, drugs and withdrawal, rewritten from Casualties: Unknown's damage and aberration passes.
// Every value is zero (saturation: one) when healthy, and the mod then skips the pass.
#ifndef CU_BRAIN_CORE
#define CU_BRAIN_CORE

float4 _CuScreen;    // width, height
float  _CuTime;      // seconds
float  _Damage;      // 0..2, (brain damage / 0.7)^2
float  _Aberration;  // 0..3, colour split
float  _Distort;     // negative bulges the view like a fish eye, positive squeezes it
float  _Dim;         // 0..1.4, darkness closing in from the edges
float  _Saturation;  // 1 is normal

Texture2D _MainTex;  SamplerState sampler_MainTex;
Texture2D _BrainTex; SamplerState sampler_BrainTex;
Texture2D _WarpMask; SamplerState sampler_WarpMask;

static const float3 CuLumaWeights = float3(0.212673, 0.715152, 0.072175);

// Past the edge the view is mirrored, so that no smeared lines show.
float3 CuSource(float2 uv)
{
    uv = 1.0 - abs(1.0 - abs(uv));
    return _MainTex.SampleLevel(sampler_MainTex, uv, 0).rgb;
}

// Unity Shader Graph's Hue node, offset in turns.
float3 CuHue(float3 c, float offset)
{
    float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    float4 P = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
    float4 Q = lerp(float4(P.xyw, c.r), float4(c.r, P.yzx), step(P.x, c.r));
    float D = Q.x - min(Q.w, Q.y);
    float3 hsv = float3(abs(Q.z + (Q.w - Q.y) / (6.0 * D + 1e-10)), D / (Q.x + 1e-10), Q.x);
    float3 p = abs(frac(hsv.x + offset + float3(1.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0);
    return hsv.z * lerp(1.0, saturate(p - 1.0), hsv.y);
}

// Shader Graph's checkerboard as C:U sets it: cells of two pixels with soft edges.
float CuChecker(float2 pixel)
{
    float2 d = 4.0 * abs(frac(pixel * 0.25 + 0.25) - 0.5) - 1.0;
    float2 s = clamp(d * 1.4, -1.0, 1.0);
    return 0.5 + 0.461 * s.x * s.y;
}

// Before the main pass: double vision, moving stains and shifted colours.
float3 CuDamaged(float2 uv)
{
    float b = _Damage;
    float2 near = float2(0.002864 * b, 0.0);
    float2 far = float2(0.0086 * b, 0.0);
    float3 col = 0.3 * (CuSource(uv + near) + CuSource(uv - near)) + 0.2 * (CuSource(uv + far) + CuSource(uv - far));

    float luma = dot(col, CuLumaWeights);
    col = luma + (col - luma) * (CuChecker((uv + 0.5) * _CuScreen.xy) * b * 2.5 + 1.0);

    float stains = _BrainTex.Sample(sampler_BrainTex, uv * 0.5 + 0.01 * _CuTime).r
                 + _BrainTex.Sample(sampler_BrainTex, uv * 0.5 - 0.007 * _CuTime).r;
    col = (col - 0.217638) * ((stains * 0.5 - 0.025) * b * 3.0 + 1.0) + 0.217638;

    return max(CuHue(max(col, 0.0), 0.25 * b), 0.0);
}

// After the main pass: colour split, fish eye, dark edges and loud colours.
float3 CuDrugged(float2 uv)
{
    float2 ndc = uv * 2.0 - 1.0;
    float w = _WarpMask.Sample(sampler_WarpMask, uv).r;
    float2 bent = uv + ndc * w * _Distort;
    float split = w * _Aberration;
    float3 col = float3(CuSource(bent + float2(0.0, 0.1 * ndc.y) * split).r,
                        CuSource(bent + ndc * float2(-0.075, -0.075) * split).g,
                        CuSource(bent + ndc * float2(0.075, -0.075) * split).b);

    float2 dark = max(cos(ndc * _Dim), 0.0);
    col *= lerp(0.02, 1.0, dark.x * dark.y);

    float luma = dot(col, CuLumaWeights);
    return max(luma + (col - luma) * _Saturation, 0.0);
}
#endif
