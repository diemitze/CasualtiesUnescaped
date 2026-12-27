using System;
using HarmonyLib;
using UnityEngine;

namespace CasualtiesUnescaped.Patches
{
    /// <summary>
    /// Barbed wire asks each body part inside it for its share of damage. The game's own small damage, its sound and
    /// its slowdown stay as they are.
    /// </summary>
    [HarmonyPatch(typeof(BodyPartCollider), nameof(BodyPartCollider.ProceedBarb))]
    internal static class WirePatch
    {
        private static bool _failed;

        private static void Postfix(BodyPartCollider __instance)
        {
            CuVitalsSystem vitals = CasualtiesUnescapedPlugin.Vitals;
            if (_failed || vitals == null || !vitals.WantsWire)
            {
                return;
            }

            try
            {
                Collider body = __instance.Collider;
                if (body != null && LocalBody.Owns(vitals, body))
                {
                    vitals.OnBarbedWire(__instance.BodyPartType);
                }
            }
            catch (Exception exception)
            {
                _failed = true;
                CasualtiesUnescapedPlugin.LogSource?.LogError($"Casualties Unescaped: barbed wire handling failed: {exception}");
            }
        }
    }
}
