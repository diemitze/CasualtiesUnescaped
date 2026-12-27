using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuFull : IHealthEffect
    {
    }

    public sealed class CuFull : CuEffect, ICuFull, IEffectTriggersUIPanel
    {
    }

    public interface ICuStuffed : IHealthEffect
    {
    }

    public sealed class CuStuffed : CuEffect, ICuStuffed, IEffectTriggersUIPanel
    {
    }

    public interface ICuWellHydrated : IHealthEffect
    {
    }

    public sealed class CuWellHydrated : CuEffect, ICuWellHydrated, IEffectTriggersUIPanel
    {
    }

    public interface ICuOverhydrated : IHealthEffect
    {
    }

    public sealed class CuOverhydrated : CuEffect, ICuOverhydrated, IEffectTriggersUIPanel
    {
    }

    public interface ICuWaterIntoxication : IHealthEffect
    {
    }

    public sealed class CuWaterIntoxication : CuEffect, ICuWaterIntoxication, IEffectTriggersUIPanel
    {
    }

    public interface ICuSlim : IHealthEffect
    {
    }

    public sealed class CuSlim : CuEffect, ICuSlim, IEffectTriggersUIPanel
    {
    }

    public interface ICuUnderweight : IHealthEffect
    {
    }

    public sealed class CuUnderweight : CuEffect, ICuUnderweight, IEffectTriggersUIPanel
    {
    }

    public interface ICuVeryUnderweight : IHealthEffect
    {
    }

    public sealed class CuVeryUnderweight : CuEffect, ICuVeryUnderweight, IEffectTriggersUIPanel
    {
    }

    public interface ICuEmaciated : IHealthEffect
    {
    }

    public sealed class CuEmaciated : CuEffect, ICuEmaciated, IEffectTriggersUIPanel
    {
    }

    public interface ICuChubby : IHealthEffect
    {
    }

    public sealed class CuChubby : CuEffect, ICuChubby, IEffectTriggersUIPanel
    {
    }

    public interface ICuOverweight : IHealthEffect
    {
    }

    public sealed class CuOverweight : CuEffect, ICuOverweight, IEffectTriggersUIPanel
    {
    }

    public interface ICuVeryOverweight : IHealthEffect
    {
    }

    public sealed class CuVeryOverweight : CuEffect, ICuVeryOverweight, IEffectTriggersUIPanel
    {
    }

    public interface ICuObese : IHealthEffect
    {
    }

    public sealed class CuObese : CuEffect, ICuObese, IEffectTriggersUIPanel
    {
    }

    public interface ICuAdrenaline : IHealthEffect
    {
    }

    public sealed class CuAdrenaline : CuEffect, ICuAdrenaline, IEffectTriggersUIPanel
    {
    }

    public interface ICuAdrenalineRush : IHealthEffect
    {
    }

    public sealed class CuAdrenalineRush : CuEffect, ICuAdrenalineRush, IEffectTriggersUIPanel
    {
    }
}
