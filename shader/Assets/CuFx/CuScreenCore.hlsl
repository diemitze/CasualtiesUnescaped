// Pain, low mood, cold, heat, sickness, fading consciousness and sleep, rewritten from Casualties: Unknown's recovered screen shaders.
// Works in linear colour, like the original.
#ifndef CU_SCREEN_CORE
#define CU_SCREEN_CORE

float4 _CuScreen;   // width, height
float  _CuTime;     // seconds
float  _Pain;       // 0..1, already throbbing
float  _Insanity;   // 0..1, clamp01(-mood / 100)
float  _PainWarp;   // 0..0.125, clamp01((pain - 50) * 0.0025)
float  _Frost;      // 0..1, clamp01((34 - temperature) * 0.17)
float  _Heat;       // 0..1, clamp01((temperature - 38.5) * 0.25)
float  _Sickness;   // 0..1
float  _Blur;       // 0..1.5, (1 - consciousness / 100) * 1.5
float  _Strength;   // 0..1, blends the whole effect in
float  _PainZoom;   // half width of the pain pattern
float  _Black;      // 0..0.965, how far the view has gone black
float  _EyesClosed; // 0..1, how far the dark ring has closed in

Texture2D _MainTex;     SamplerState sampler_MainTex;
Texture2D _PainImage;   SamplerState sampler_PainImage;
Texture2D _PainNoise;   SamplerState sampler_PainNoise;
Texture2D _PainGrain;   SamplerState sampler_PainGrain;
Texture2D _MoodOverlay; SamplerState sampler_MoodOverlay;
Texture2D _IceOverlay;  SamplerState sampler_IceOverlay;
Texture2D _WarpMask;    SamplerState sampler_WarpMask;
Texture2D _SleepVignette; SamplerState sampler_SleepVignette;

// Unity Shader Graph's deterministic value noise (Hash_Tchou_2_1), which C:U uses.
float CuHash(float2 i)
{
    uint2 v = (uint2)(int2)round(i);
    v.y ^= 1103515245u;
    v.x += v.y;
    v.x *= v.y;
    v.x ^= v.x >> 5u;
    v.x *= 0x27d4eb2du;
    return float(v.x >> 8u) * (1.0 / 16777215.0);
}

float CuValueNoise(float2 uv)
{
    float2 i = floor(uv);
    float2 f = frac(uv);
    f = f * f * (3.0 - 2.0 * f);
    float a = lerp(CuHash(i), CuHash(i + float2(1, 0)), f.x);
    float b = lerp(CuHash(i + float2(0, 1)), CuHash(i + float2(1, 1)), f.x);
    return lerp(a, b, f.y);
}

float CuSimpleNoise(float2 uv, float scale)
{
    uv *= scale;
    return CuValueNoise(uv) * 0.125 + CuValueNoise(uv * 0.5) * 0.25 + CuValueNoise(uv * 0.25) * 0.5;
}

// Unity Shader Graph's deterministic gradient noise, without its + 0.5.
float2 CuGradientDir(float2 i)
{
    float h = CuHash(i);
    return normalize(float2(h - floor(h + 0.5), abs(h) - 0.5));
}

float CuGradientNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float d00 = dot(CuGradientDir(i), f);
    float d01 = dot(CuGradientDir(i + float2(0, 1)), f - float2(0, 1));
    float d10 = dot(CuGradientDir(i + float2(1, 0)), f - float2(1, 0));
    float d11 = dot(CuGradientDir(i + float2(1, 1)), f - float2(1, 1));
    f = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    return lerp(lerp(d00, d01, f.y), lerp(d10, d11, f.y), f.x);
}

// Unity Shader Graph's White Balance, warm side only.
float3 CuWarm(float3 col, float temperature)
{
    float3 lms = float3(dot(col, float3(0.390405, 0.549941, 0.00892632)),
                        dot(col, float3(0.0708416, 0.963172, 0.00135775)),
                        dot(col, float3(0.0231082, 0.128021, 0.936245)));
    float x = 0.31271 - temperature * 0.05;
    float y = 2.87 * x - 3.0 * x * x - 0.27509507;
    float X = x / y;
    float Z = (1.0 - x - y) / y;
    float3 w = float3(0.7328 * X + 0.4296 - 0.1624 * Z,
                      -0.7036 * X + 1.6975 + 0.0061 * Z,
                      0.0030 * X + 0.0136 + 0.9834 * Z);
    lms *= float3(0.949237, 1.03542, 1.08728) / w;
    return float3(dot(lms, float3(2.85847, -1.62879, -0.0248910)),
                  dot(lms, float3(-0.210182, 1.15820, 0.000324281)),
                  dot(lms, float3(-0.0418120, -0.118169, 1.06867)));
}

float3 CuView(float2 uv)
{
    return _MainTex.Sample(sampler_MainTex, uv).rgb;
}

// Fading consciousness: C:U's 16 taps, none in the centre of the view.
float3 CuBlurredView(float2 uv, float radius)
{
    float b = saturate(_Blur * radius - 0.1) * _Strength;
    if (_Blur <= 0.0) return CuView(uv);
    float a = 0.015 * b;
    float d = 0.0212136 * b;
    float3 sum = 0.0;
    [unroll] for (int ring = 0; ring < 2; ring++)
    {
        sum += CuView(uv + float2(a, 0)) + CuView(uv + float2(-a, 0)) + CuView(uv + float2(0, a)) + CuView(uv + float2(0, -a));
        sum += CuView(uv + float2(d, d)) + CuView(uv + float2(-d, d)) + CuView(uv + float2(d, -d)) + CuView(uv + float2(-d, -d));
        a *= 0.5;
        d *= 0.5;
    }
    return sum * 0.0625;
}

// How much blood covers this spot. A higher mip gives a softer edge.
float CuPainMask(float2 uv, float mip, float edge, float soft)
{
    float k = saturate((_PainImage.SampleLevel(sampler_PainImage, uv, mip).r - edge) / soft);
    return k * k * (3.0 - 2.0 * k);
}

float3 CuScreen(float2 uv)
{
    float aspect = _CuScreen.y / _CuScreen.x;
    float2 screenUv = uv;

    // Strong pain pulls the edges of the view inwards.
    uv -= (uv * 2.0 - 1.0) * _WarpMask.Sample(sampler_WarpMask, uv).r * _PainWarp * _Strength;
    float2 ndc = uv * 2.0 - 1.0;

    // Heat: the view shimmers. Overlays below keep the steady coordinates.
    float2 view = uv;
    if (_Heat > 0.0)
        view += CuGradientNoise((uv * float2(1.0, aspect) + 0.05 * _CuTime) * 3.0) * _Heat * 0.015 * _Strength;
    float2 vndc = view * 2.0 - 1.0;

    float3 plain = CuView(view);
    float3 col = CuBlurredView(view, length(vndc));

    // Low mood: two swaying copies of the view, away from the centre.
    // C:U also blends these unswayed copies in at good mood, which cancels its own
    // blur near the edges. Here they come in with the sway instead.
    float swayIn = saturate((_Insanity - 0.25) / 0.6);
    float sway = swayIn * 0.015 * _Strength;
    if (sway > 0.0)
    {
        float2 o = float2(sin(_CuTime * 4.0), cos(_CuTime * 4.0 + 3.14159265)) * sway;
        float3 two = 0.5 * (CuView(view + o)
                          + CuView(view - o));
        col = lerp(col, two, saturate((length(vndc) - 0.4) * 1.35) * saturate(swayIn * 4.0));
    }

    // Sickness: drifting blotches that turn colours inside out near the edges.
    if (_Sickness > 0.0)
    {
        float n = CuSimpleNoise(view + 0.03 * _CuTime, 34.6) - 0.5;
        float len = length(float4(vndc * _Sickness, 0.0, 0.0) + n * 0.8);
        float3 bad = abs(len * float3(0.0429802, 0.0196905, 0.0695575) - col);
        col += (len - 0.5) * _Sickness * 5.0 * (bad - col);
    }

    // Cold: ice creeps in from the edges.
    if (_Frost > 0.0)
        col = max(col, _IceOverlay.Sample(sampler_IceOverlay, uv).rgb - (1.0 - _Frost));

    // Heat: colours turn orange.
    if (_Heat > 0.0)
        col = CuWarm(col, _Heat * 1.6666667);

    // Low mood: a crawling dark overlay that closes in.
    if (_Insanity > 0.0)
    {
        float2 p = uv * float2(1.0, aspect);
        float2 n = float2(CuSimpleNoise(p - 0.01 * _CuTime, 60.0),
                          CuSimpleNoise(p + 0.015 * _CuTime, 50.0)) - 0.5;
        float2 ouv = uv * (0.3 + 0.95 * _Insanity) + n * 0.1 + (0.333 - 0.458 * _Insanity);
        float4 ov = _MoodOverlay.Sample(sampler_MoodOverlay, ouv);
        float inv = 1.0 - _Insanity;
        col = lerp(col, ov.rgb, ov.a * (1.0 - inv * inv * inv));
    }

    // Pain: blood creeps in from the edges and green and blue drain away.
    // C:U paints flat, bright red. Here the blood filters the light behind it, so it is never
    // brighter than the scene, and two layers with a wet surface give it depth.
    if (_Pain > 0.0)
    {
        float p2 = _Pain * _Pain;
        float2 n = uv * float2(1.0, aspect) + 0.02 * _CuTime;
        float grain = _PainGrain.Sample(sampler_PainGrain, n * 20.0).r;
        float noise = _PainNoise.Sample(sampler_PainNoise, n * 0.45).r;
        float2 zoom = ndc * float2(_PainZoom, _PainZoom * aspect);
        float2 wobble = 0.5 + (noise - 0.5) * 0.025;

        // C:U floods the whole view at full pain. Holding back a little keeps the shapes readable.
        float reach = p2 - 0.27 * p2 * p2 * p2 * p2;

        // Far layer: soft, reaches further in, and moves less with each throb.
        float deep = CuPainMask(zoom * (0.0125 + 0.004 * _Pain) + wobble, 4.5, 0.95 - reach, 0.6);
        // Near layer: C:U's own blotches.
        float2 nuv = zoom * (0.01 + 0.008 * _Pain) + wobble;
        float front = CuPainMask(nuv, 0.0, 1.05 - reach - grain * p2, 0.3);
        // Its surface slope, from a slightly smoothed copy.
        float2 e = float2(0.006, 0.0);
        float2 slope = float2(CuPainMask(nuv + e.xy, 2.0, 1.05 - reach, 0.5) - CuPainMask(nuv - e.xy, 2.0, 1.05 - reach, 0.5),
                              CuPainMask(nuv + e.yx, 2.0, 1.05 - reach, 0.5) - CuPainMask(nuv - e.yx, 2.0, 1.05 - reach, 0.5));

        float thick = (deep * 0.55 + front * (0.9 + 0.5 * front)) * _Pain;
        float light = max(dot(col, float3(0.2126, 0.7152, 0.0722)), 0.02);
        // Light that gets through: thin blood is red, thick blood is nearly black.
        float3 through = lerp(col, light * float3(1.6, 0.5, 0.45), saturate(thick)) * exp(-thick * float3(0.5, 2.1, 2.2));
        // Lit from above: bright on one flank, shaded on the other.
        float relief = clamp(slope.y * 1.6 - slope.x * 0.6, -1.0, 1.0) * front * _Pain;
        through *= 1.0 + relief * 0.75;
        through += light * float3(0.5, 0.1, 0.09) * pow(saturate(relief), 3.0);
        col = through * float3(1.0, 1.0 - 0.85 * p2, 1.0 - 0.85 * p2);
    }

    // Low mood: colours turn dull and off.
    float3 odd = float3(dot(col, float3(0.98, -0.01, 0.17)),
                        dot(col, float3(0.24, 0.79, -0.01)),
                        dot(col, float3(0.29, 0.09, 0.66)));
    col = lerp(col, odd, 2.0 * _Insanity);

    col = lerp(plain, max(col, 0.0), _Strength);

    // Fading out and sleep: C:U draws a black layer and a dark ring on top of everything.
    float ring = _SleepVignette.Sample(sampler_SleepVignette, screenUv).a * _EyesClosed;
    return col * (1.0 - _Black * _Strength) * (1.0 - ring * _Strength);
}
#endif
