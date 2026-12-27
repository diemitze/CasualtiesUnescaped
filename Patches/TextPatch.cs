using HarmonyLib;
using TMPro;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>
    /// TextMeshPro turns a label's text into the characters it draws. Every way to set, measure or draw text goes
    /// through here, before the letters are looked up in the font. Installed only once there is something to garble.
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
