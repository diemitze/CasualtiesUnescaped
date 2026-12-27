using System;
using EFT.HealthSystem;
using HarmonyLib;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>
    /// A limp fall deals its own damage. Tarkov's damage for the same height, measured when the player is put
    /// back on the ground, must not come on top. Every failure lets Tarkov's through.
    /// </summary>
    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.HandleFall))]
    internal static class FallDamagePatch
    {
        private static bool _logged;

        private static bool Prefix(ActiveHealthController __instance, ref float __result)
        {
            try
            {
                CuVitalsSystem system = CasualtiesUnescapedPlugin.Vitals;
                if (system == null || !system.Fall.ReplacesFallDamage || !system.IsLocal(__instance))
                {
                    return true;
                }

                __result = 0f;
                return false;
            }
            catch (Exception exception)
            {
                if (!_logged)
                {
                    _logged = true;
                    CasualtiesUnescapedPlugin.LogSource?.LogError($"Casualties Unescaped: the fall damage check failed: {exception}");
                }

                return true;
            }
        }
    }
}
