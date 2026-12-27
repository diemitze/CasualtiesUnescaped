using System;
using EFT.HealthSystem;
using EFT.UI;
using HarmonyLib;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>
    /// Adds the severity background each time a HUD icon gets its effect. The game inlines
    /// StackedEffectIcon.Show into the HUD panel, so the patch sits on the method it calls.
    /// </summary>
    [HarmonyPatch(typeof(EffectIcon), nameof(EffectIcon.Show),
        new[] { typeof(EffectDescription), typeof(SimpleTooltip), typeof(bool) })]
    internal static class IconBackgroundPatch
    {
        private static void Postfix(EffectIcon __instance, EffectDescription variation)
        {
            try
            {
                // Only the HUD uses stacked icons; the inventory shares this method.
                if (__instance?.TryCast<StackedEffectIcon>() == null)
                {
                    return;
                }

                CasualtiesUnescapedPlugin.IconBackgrounds?.Apply(__instance, variation?.Type?.Name);
            }
            catch (Exception exception)
            {
                CasualtiesUnescapedPlugin.LogSource?.LogError($"Casualties Unescaped: icon background failed: {exception}");
            }
        }
    }
}
