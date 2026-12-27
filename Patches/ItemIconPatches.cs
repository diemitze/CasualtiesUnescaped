using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>An item in a grid, a slot or the quick bar got its picture. Installed only once there is something to swap.</summary>
    [HarmonyPatch(typeof(ItemView), nameof(ItemView.IconChangedHandler))]
    internal static class ItemViewIconPatch
    {
        private static void Postfix(ItemView __instance)
        {
            CasualtiesUnescapedPlugin.Vitals?.Hollow.Icons.OnShown(__instance);
        }
    }

    /// <summary>The same for the plain item pictures in windows and lists.</summary>
    [HarmonyPatch(typeof(ItemIconView), nameof(ItemIconView.OnIconChanged))]
    internal static class PlainIconPatch
    {
        private static void Postfix(ItemIconView __instance)
        {
            CasualtiesUnescapedPlugin.Vitals?.Hollow.Icons.OnShown(__instance);
        }
    }
}
