using System;
using System.Collections.Generic;
using CasualtiesUnescaped.Coop;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Fika.Core.Main.ClientClasses;
using Fika.Core.Main.GameMode;
using Fika.Core.Main.ObservedClasses.HandsControllers;
using Fika.Core.Main.Players;
using Fika.Core.Networking.Packets.FirearmController.SubPackets;
using HarmonyLib;

namespace CasualtiesUnescaped.Fika
{
    /// <summary>
    /// Shots of other players and, on a client, of bots. Fika plays them without the game's own Shot, which is where the
    /// mod listens for everything else.
    /// </summary>
    [HarmonyPatch(typeof(ObservedFirearmController), nameof(ObservedFirearmController.HandleShotInfoPacket))]
    internal static class ObservedShotPatch
    {
        private static readonly Dictionary<string, Ammo> Known = new Dictionary<string, Ammo>();
        private static bool _failed;

        private static void Postfix(ObservedFirearmController __instance, in ShotInfoPacket packet)
        {
            if (_failed)
            {
                return;
            }

            try
            {
                Player shooter = __instance._player;
                if (shooter != null)
                {
                    CuCoop.ReportShot(shooter, AmmoOf(packet.AmmoTemplate), __instance.IsSilenced);
                }
            }
            catch (Exception exception)
            {
                _failed = true;
                CuFikaPlugin.LogSource?.LogError($"Casualties Unescaped: hearing the shots of others failed: {exception}");
            }
        }

        /// <summary>Only its weight and speed are read, so one of each kind is enough.</summary>
        private static Ammo AmmoOf(MongoID template)
        {
            string key = template.ToString();
            if (!Known.TryGetValue(key, out Ammo ammo))
            {
                ammo = Singleton<ItemFactory>.Instance.CreateItem(MongoID.Generate(), template, null)?.TryCast<Ammo>();
                Known[key] = ammo;
            }

            return ammo;
        }
    }

    /// <summary>The same as for the game's own raids: whoever is dying when it ends does not count as a survivor.</summary>
    [HarmonyPatch(typeof(CoopGame), nameof(CoopGame.Stop))]
    internal static class RaidStopPatch
    {
        [HarmonyPriority(Priority.First)]
        private static void Prefix(ref ExitStatus exitStatus, ref string exitName)
        {
            try
            {
                if (exitStatus != ExitStatus.Killed && exitStatus != ExitStatus.Left && CuCoop.EndRaidWhileDying())
                {
                    exitStatus = ExitStatus.Killed;
                    exitName = null;
                }
            }
            catch (Exception exception)
            {
                CuFikaPlugin.LogSource?.LogError($"Casualties Unescaped: could not turn a raid end into a death: {exception}");
            }
        }
    }

    /// <summary>The time to be revived is over. This death is final, the mod must not make it a second dying.</summary>
    [HarmonyPatch(typeof(ClientHealthController), nameof(ClientHealthController.BleedOut))]
    internal static class BleedOutPatch
    {
        private static void Prefix()
        {
            CuCoop.BleedingOut = true;
        }

        private static void Finalizer()
        {
            CuCoop.BleedingOut = false;
        }
    }

    /// <summary>
    /// Fika takes a player out of the raid here, long before Stop. A dying one stays behind. Without an exit it is the clock
    /// that has run out, and that must go through.
    /// </summary>
    [HarmonyPatch(typeof(CoopGame), nameof(CoopGame.Extract))]
    internal static class ExtractPatch
    {
        [HarmonyPriority(Priority.First)]
        private static bool Prefix(FikaPlayer player, ExfiltrationPoint exfiltrationPoint, TransitPoint transitPoint)
        {
            try
            {
                if (player == null || !player.IsYourPlayer || !CuCoop.EndRaidWhileDying())
                {
                    return true;
                }

                return exfiltrationPoint == null && transitPoint == null;
            }
            catch (Exception exception)
            {
                CuFikaPlugin.LogSource?.LogError($"Casualties Unescaped: could not turn an extraction into a death: {exception}");
                return true;
            }
        }
    }
}
