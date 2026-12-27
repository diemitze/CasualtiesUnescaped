using System;
using EFT;
using EFT.Ballistics;
using HarmonyLib;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>
    /// Tarkov only tells listeners how much damage armour took, not whether it stopped the bullet. The damage itself
    /// knows, so it is looked at just before it is dealt. Nothing is changed.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.ApplyDamageInfo))]
    internal static class ArmorHitPatch
    {
        private const EDamageType Projectiles = EDamageType.Bullet | EDamageType.GrenadeFragment | EDamageType.Sniper
                                                | EDamageType.SniperBlackDivision | EDamageType.MachineGunner | EDamageType.Btr;

        private static bool _failed;

        /// <summary>Fika sends a hit from another game without saying that it was blunt, but it does say what stopped it.</summary>
        private static bool StoppedElsewhere(DamageInfo damage)
        {
            return Coop.CuCoop.Active && damage.BlockedBy.HasValue;
        }

        private static void Prefix(Player __instance, DamageInfo __0, EBodyPart __1)
        {
            CuVitalsSystem vitals = CasualtiesUnescapedPlugin.Vitals;
            if (_failed || vitals == null || !vitals.IsLocal(__instance))
            {
                return;
            }

            try
            {
                if (__0 != null && (__0.DamageType & Projectiles) != 0 && (__0.Blunt || StoppedElsewhere(__0)))
                {
                    vitals.OnArmorStopped(__0, __1);
                }
            }
            catch (Exception exception)
            {
                _failed = true;
                CasualtiesUnescapedPlugin.LogSource?.LogError($"Casualties Unescaped: reading a stopped bullet failed: {exception}");
            }
        }
    }
}
