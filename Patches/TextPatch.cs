using HarmonyLib;
using TMPro;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>
    /// Installed only once there is something to garble.
    /// </summary>
    [HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.PopulateTextProcessingArray))]
    internal static class TextPatch
    {
        private static void Postfix(TMP_Text __instance)
        {
            CasualtiesUnescapedPlugin.TextScramble?.OnParsed(__instance);
        }
    }
}
