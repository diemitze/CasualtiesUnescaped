using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuImpairedHearing : IHealthEffect
    {
    }

    public sealed class CuImpairedHearing : CuEffect, ICuImpairedHearing, IEffectTriggersUIPanel
    {
    }

    public interface ICuHearingLoss : IHealthEffect
    {
    }

    public sealed class CuHearingLoss : CuEffect, ICuHearingLoss, IEffectTriggersUIPanel
    {
    }

    public interface ICuSevereHearingLoss : IHealthEffect
    {
    }

    public sealed class CuSevereHearingLoss : CuEffect, ICuSevereHearingLoss, IEffectTriggersUIPanel
    {
    }
}
