// Both eyes gone, rewritten from Casualties: Unknown's damage pass (_EyeDamage = 2) and blur pass (+2).
// There, sight fades by 0.067 per block of distance from the character, colour goes first, and the view blurs
// away from the character. Here the distance is the real one, taken from the depth buffer.
#ifndef CU_BLIND_CORE
#define CU_BLIND_CORE

float4 _CuLens;   // tangent of half the view angle across and up, near plane, far plane
float  _Blind;    // 0..1, how much of the look is shown
float  _Sight;    // metres until it is black

Texture2D _MainTex;            SamplerState sampler_MainTex;
Texture2D _CameraDepthTexture; SamplerState sampler_CameraDepthTexture;

// Distance as a share of the sight range. The rim of the screen counts as half the range away, as the view
// of C:U shows it, so the look closes in from the sides too.
float CuFar(float2 uv)
{
    float2 ndc = uv * 2.0 - 1.0;
    float d = _CameraDepthTexture.SampleLevel(sampler_CameraDepthTexture, uv, 0).r;
    #if !defined(UNITY_REVERSED_Z)
    d = 1.0 - d;
    #endif
    float eye = _CuLens.z * _CuLens.w / (_CuLens.z + d * (_CuLens.w - _CuLens.z));
    float metres = eye * length(float3(ndc * _CuLens.xy, 1.0));
    float share = metres / _Sight;
    float rim = length(ndc) * 0.5;
    return sqrt(share * share + rim * rim);
}

float3 CuBlind(float2 uv)
{
    float3 plain = _MainTex.SampleLevel(sampler_MainTex, uv, 0).rgb;
    float here = CuFar(uv);
    float b = saturate(2.0 * max(here, length(uv * 2.0 - 1.0)) - 0.1);

    // C:U's 16 taps. The sight is averaged with them, or near things would have a hard black outline.
    float a = 0.015 * b;
    float d = 0.0212136 * b;
    float3 sum = 0.0;
    float sight = 0.0;
    [unroll] for (int ring = 0; ring < 2; ring++)
    {
        float2 taps[8] = { float2(a, 0), float2(-a, 0), float2(0, a), float2(0, -a),
                           float2(d, d), float2(-d, d), float2(d, -d), float2(-d, -d) };
        [unroll] for (int i = 0; i < 8; i++)
        {
            sum += _MainTex.SampleLevel(sampler_MainTex, uv + taps[i], 0).rgb;
            sight += saturate(1.0 - CuFar(uv + taps[i]));
        }
        a *= 0.5;
        d *= 0.5;
    }
    float3 col = sum * 0.0625;
    sight *= 0.0625;

    float luma = dot(col, float3(0.212673, 0.715152, 0.072175));
    float k = saturate((sight - 0.5) * 2.040816);
    col = luma + (col - luma) * (k * k * (3.0 - 2.0 * k));
    return lerp(plain, max(col * sight, 0.0), _Blind);
}
#endif
