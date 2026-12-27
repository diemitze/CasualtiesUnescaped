using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuChilly : IHealthEffect
    {
    }

    public sealed class CuChilly : CuEffect, ICuChilly, IEffectTriggersUIPanel
    {
    }

    public interface ICuCold : IHealthEffect
    {
    }

    public sealed class CuCold : CuEffect, ICuCold, IEffectTriggersUIPanel
    {
    }

    public interface ICuHypothermia : IHealthEffect
    {
    }

    public sealed class CuHypothermia : CuEffect, ICuHypothermia, IEffectTriggersUIPanel
    {
    }

    public interface ICuFreezingToDeath : IHealthEffect
    {
    }

    public sealed class CuFreezingToDeath : CuEffect, ICuFreezingToDeath, IEffectTriggersUIPanel
    {
    }

    public interface ICuWarm : IHealthEffect
    {
    }

    public sealed class CuWarm : CuEffect, ICuWarm, IEffectTriggersUIPanel
    {
    }

    public interface ICuHot : IHealthEffect
    {
    }

    public sealed class CuHot : CuEffect, ICuHot, IEffectTriggersUIPanel
    {
    }

    public interface ICuHyperthermia : IHealthEffect
    {
    }

    public sealed class CuHyperthermia : CuEffect, ICuHyperthermia, IEffectTriggersUIPanel
    {
    }

    public interface ICuHeatstroke : IHealthEffect
    {
    }

    public sealed class CuHeatstroke : CuEffect, ICuHeatstroke, IEffectTriggersUIPanel
    {
    }
}
