using EFT.HealthSystem;

namespace CasualtiesUnescaped.Effects
{
    public interface ICuMildHypotension : IHealthEffect
    {
    }

    public sealed class CuMildHypotension : CuEffect, ICuMildHypotension, IEffectTriggersUIPanel
    {
    }

    public interface ICuHypotension : IHealthEffect
    {
    }

    public sealed class CuHypotension : CuEffect, ICuHypotension, IEffectTriggersUIPanel
    {
    }

    public interface ICuSevereHypotension : IHealthEffect
    {
    }

    public sealed class CuSevereHypotension : CuEffect, ICuSevereHypotension, IEffectTriggersUIPanel
    {
    }

    public interface ICuCirculatoryCollapse : IHealthEffect
    {
    }

    public sealed class CuCirculatoryCollapse : CuEffect, ICuCirculatoryCollapse, IEffectTriggersUIPanel
    {
    }

    public interface ICuMildHypoxemia : IHealthEffect
    {
    }

    public sealed class CuMildHypoxemia : CuEffect, ICuMildHypoxemia, IEffectTriggersUIPanel
    {
    }

    public interface ICuHypoxemia : IHealthEffect
    {
    }

    public sealed class CuHypoxemia : CuEffect, ICuHypoxemia, IEffectTriggersUIPanel
    {
    }

    public interface ICuSevereHypoxemia : IHealthEffect
    {
    }

    public sealed class CuSevereHypoxemia : CuEffect, ICuSevereHypoxemia, IEffectTriggersUIPanel
    {
    }

    public interface ICuCriticalHypoxemia : IHealthEffect
    {
    }

    public sealed class CuCriticalHypoxemia : CuEffect, ICuCriticalHypoxemia, IEffectTriggersUIPanel
    {
    }

    public interface ICuCognitiveImpairment : IHealthEffect
    {
    }

    public sealed class CuCognitiveImpairment : CuEffect, ICuCognitiveImpairment, IEffectTriggersUIPanel
    {
    }

    public interface ICuNeurologicalDamage : IHealthEffect
    {
    }

    public sealed class CuNeurologicalDamage : CuEffect, ICuNeurologicalDamage, IEffectTriggersUIPanel
    {
    }

    public interface ICuNeuroDeterioration : IHealthEffect
    {
    }

    public sealed class CuNeuroDeterioration : CuEffect, ICuNeuroDeterioration, IEffectTriggersUIPanel
    {
    }

    public interface ICuComatose : IHealthEffect
    {
    }

    public sealed class CuComatose : CuEffect, ICuComatose, IEffectTriggersUIPanel
    {
    }

    public interface ICuArrhythmia : IHealthEffect
    {
    }

    public sealed class CuArrhythmia : CuEffect, ICuArrhythmia, IEffectTriggersUIPanel
    {
    }

    public interface ICuVentricularTachycardia : IHealthEffect
    {
    }

    public sealed class CuVentricularTachycardia : CuEffect, ICuVentricularTachycardia, IEffectTriggersUIPanel
    {
    }

    public interface ICuVentricularFibrillation : IHealthEffect
    {
    }

    public sealed class CuVentricularFibrillation : CuEffect, ICuVentricularFibrillation, IEffectTriggersUIPanel
    {
    }

    public interface ICuCardiacArrest : IHealthEffect
    {
    }

    public sealed class CuCardiacArrest : CuEffect, ICuCardiacArrest, IEffectTriggersUIPanel
    {
    }

    public interface ICuLastStand : IHealthEffect
    {
    }

    public sealed class CuLastStand : CuEffect, ICuLastStand, IEffectTriggersUIPanel
    {
    }
}
