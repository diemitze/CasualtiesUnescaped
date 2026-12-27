using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuDiscomfort : IHealthEffect
    {
    }

    public sealed class CuDiscomfort : CuEffect, ICuDiscomfort, IEffectTriggersUIPanel
    {
    }

    public interface ICuPain : IHealthEffect
    {
    }

    public sealed class CuPain : CuEffect, ICuPain, IEffectTriggersUIPanel
    {
    }

    public interface ICuSeverePain : IHealthEffect
    {
    }

    public sealed class CuSeverePain : CuEffect, ICuSeverePain, IEffectTriggersUIPanel
    {
    }

    public interface ICuAgony : IHealthEffect
    {
    }

    public sealed class CuAgony : CuEffect, ICuAgony, IEffectTriggersUIPanel
    {
    }

    public interface ICuMinorBleeding : IHealthEffect
    {
    }

    public sealed class CuMinorBleeding : CuEffect, ICuMinorBleeding, IEffectTriggersUIPanel
    {
    }

    public interface ICuBleeding : IHealthEffect
    {
    }

    public sealed class CuBleeding : CuEffect, ICuBleeding, IEffectTriggersUIPanel
    {
    }

    public interface ICuHeavyBleeding : IHealthEffect
    {
    }

    public sealed class CuHeavyBleeding : CuEffect, ICuHeavyBleeding, IEffectTriggersUIPanel
    {
    }

    public interface ICuCatastrophicBleeding : IHealthEffect
    {
    }

    public sealed class CuCatastrophicBleeding : CuEffect, ICuCatastrophicBleeding, IEffectTriggersUIPanel
    {
    }

    public interface ICuInfection : IHealthEffect
    {
    }

    public sealed class CuInfection : CuEffect, ICuInfection, IEffectTriggersUIPanel
    {
    }

    public interface ICuPainfulInfection : IHealthEffect
    {
    }

    public sealed class CuPainfulInfection : CuEffect, ICuPainfulInfection, IEffectTriggersUIPanel
    {
    }

    public interface ICuSevereInfection : IHealthEffect
    {
    }

    public sealed class CuSevereInfection : CuEffect, ICuSevereInfection, IEffectTriggersUIPanel
    {
    }

    public interface ICuLifeThreateningInfection : IHealthEffect
    {
    }

    public sealed class CuLifeThreateningInfection : CuEffect, ICuLifeThreateningInfection, IEffectTriggersUIPanel
    {
    }

    public interface ICuSepsis : IHealthEffect
    {
    }

    public sealed class CuSepsis : CuEffect, ICuSepsis, IEffectTriggersUIPanel
    {
    }

    public interface ICuSevereSepsis : IHealthEffect
    {
    }

    public sealed class CuSevereSepsis : CuEffect, ICuSevereSepsis, IEffectTriggersUIPanel
    {
    }

    public interface ICuSepticShock : IHealthEffect
    {
    }

    public sealed class CuSepticShock : CuEffect, ICuSepticShock, IEffectTriggersUIPanel
    {
    }
}
