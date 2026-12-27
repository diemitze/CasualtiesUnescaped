using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuAmputated : IHealthEffect
    {
    }

    public sealed class CuAmputated : CuEffect, ICuAmputated, IEffectTriggersUIPanel
    {
    }

    public interface ICuFracturedBone : IHealthEffect
    {
    }

    public sealed class CuFracturedBone : CuEffect, ICuFracturedBone, IEffectTriggersUIPanel
    {
    }

    public interface ICuConcussed : IHealthEffect
    {
    }

    public sealed class CuConcussed : CuEffect, ICuConcussed, IEffectTriggersUIPanel
    {
    }

    public interface ICuHemothorax : IHealthEffect
    {
    }

    public sealed class CuHemothorax : CuEffect, ICuHemothorax, IEffectTriggersUIPanel
    {
    }

    public interface ICuLungFailure : IHealthEffect
    {
    }

    public sealed class CuLungFailure : CuEffect, ICuLungFailure, IEffectTriggersUIPanel
    {
    }
}
