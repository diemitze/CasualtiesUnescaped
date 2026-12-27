using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuConfused : IHealthEffect
    {
    }

    public sealed class CuConfused : CuEffect, ICuConfused, IEffectTriggersUIPanel
    {
    }

    public interface ICuVeryConfused : IHealthEffect
    {
    }

    public sealed class CuVeryConfused : CuEffect, ICuVeryConfused, IEffectTriggersUIPanel
    {
    }

    public interface ICuFainting : IHealthEffect
    {
    }

    public sealed class CuFainting : CuEffect, ICuFainting, IEffectTriggersUIPanel
    {
    }

    public interface ICuIncapacitated : IHealthEffect
    {
    }

    public sealed class CuIncapacitated : CuEffect, ICuIncapacitated, IEffectTriggersUIPanel
    {
    }

    public interface ICuUnconscious : IHealthEffect
    {
    }

    public sealed class CuUnconscious : CuEffect, ICuUnconscious, IEffectTriggersUIPanel
    {
    }

    public interface ICuAsleep : IHealthEffect
    {
    }

    public sealed class CuAsleep : CuEffect, ICuAsleep, IEffectTriggersUIPanel
    {
    }

    public interface ICuBadSleep : IHealthEffect
    {
    }

    public sealed class CuBadSleep : CuEffect, ICuBadSleep, IEffectTriggersUIPanel
    {
    }
}
