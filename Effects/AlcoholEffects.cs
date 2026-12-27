using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuTipsy : IHealthEffect
    {
    }

    public sealed class CuTipsy : CuEffect, ICuTipsy, IEffectTriggersUIPanel
    {
    }

    public interface ICuDrunk : IHealthEffect
    {
    }

    public sealed class CuDrunk : CuEffect, ICuDrunk, IEffectTriggersUIPanel
    {
    }

    public interface ICuWasted : IHealthEffect
    {
    }

    public sealed class CuWasted : CuEffect, ICuWasted, IEffectTriggersUIPanel
    {
    }

    public interface ICuAlcoholPoisoning : IHealthEffect
    {
    }

    public sealed class CuAlcoholPoisoning : CuEffect, ICuAlcoholPoisoning, IEffectTriggersUIPanel
    {
    }

    public interface ICuHangover : IHealthEffect
    {
    }

    public sealed class CuHangover : CuEffect, ICuHangover, IEffectTriggersUIPanel
    {
    }
}
