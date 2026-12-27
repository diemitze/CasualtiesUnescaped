using EFT.UI;
using HarmonyLib;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>
    /// Keeps Tarkov's body figure on screen while a deadly moodle is up. EFTEffectManager does this for the
    /// loops it plays, but those are off while this mod's own row shows them.
    /// </summary>
    [HarmonyPatch(typeof(CharacterHealthPanel), nameof(CharacterHealthPanel.AnyCriticalEffects), MethodType.Getter)]
    internal static class HealthPanelCriticalPatch
    {
        private static void Postfix(ref bool __result)
        {
            if (!__result && CasualtiesUnescapedPlugin.Vitals != null)
            {
                __result = CasualtiesUnescapedPlugin.Vitals.HoldsHealthPanel;
            }
        }
    }
}
