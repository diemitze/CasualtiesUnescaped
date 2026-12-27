using System;
using EFT;
using UnityEngine;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// Things any part of the mod can make the local player's body do
    /// </summary>
    public static class CuBodyActs
    {
        /// <summary>True while the player can make a sound: in a raid, alive, awake and not dying.</summary>
        public static bool CanSpeak
        {
            get
            {
                try
                {
                    CuVitalsSystem system = CasualtiesUnescapedPlugin.Vitals;
                    return system != null && system.CanSpeak;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        /// <returns>True when the game was asked to play it</returns>
        public static bool SayPain()
        {
            return Say(EPhraseTrigger.OnBeingHurt);
        }

        /// <summary>
        /// A cough, or the wheezing breath of the badly injured when the voice has no cough.
        /// </summary>
        /// <returns>True when a sound started.</returns>
        public static bool SayCough()
        {
            return Try(player => player.Speaker.Play(EPhraseTrigger.OnCough, player.HealthStatus, true) != null
                                 || player.Speaker.Play(EPhraseTrigger.OnBreath, ETagStatus.BadlyInjured, true) != null);
        }

        /// <summary>Any voice line, as if the player had chosen it. Bots can hear it.</summary>
        public static bool Say(EPhraseTrigger phrase)
        {
            return Try(player =>
            {
                player.Say(phrase, true);
                return true;
            });
        }

        /// <summary>
        /// Shakes the picture, not the aim, and fades out over the given time
        /// </summary>
        /// <param name="strength">0 to 1. 0.2 is a shiver, 1 is violent.</param>
        /// <param name="seconds">How long, at most 30.</param>
        public static bool Shake(float strength, float seconds)
        {
            try
            {
                CuScreenFx screen = CasualtiesUnescapedPlugin.ScreenFx;
                if (screen == null || CasualtiesUnescapedPlugin.Vitals?.IsTracking != true || !(strength > 0f) || !(seconds > 0f))
                {
                    return false;
                }

                screen.Shake(Mathf.Min(strength, 1f), Mathf.Min(seconds, 30f));
                return true;
            }
            catch (Exception exception)
            {
                Log(exception);
                return false;
            }
        }

        private static bool Try(Func<Player, bool> action)
        {
            try
            {
                Player player = CanSpeak ? CasualtiesUnescapedPlugin.Vitals.LocalPlayer : null;
                return player != null && player.Speaker != null && action(player);
            }
            catch (Exception exception)
            {
                Log(exception);
                return false;
            }
        }

        private static void Log(Exception exception)
        {
            CasualtiesUnescapedPlugin.LogSource?.LogError($"Casualties Unescaped: a body action failed: {exception}");
        }
    }
}
