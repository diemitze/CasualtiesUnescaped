using EFT;
using EFTEffectManager;
using UnityEngine;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// Moving through barbed wire
    /// </summary>
    internal sealed class CuBarbs
    {
        private const float Chance = 0.3f;
        private const float HeavyShare = 0.15f;
        private const float ContactSeconds = 1.5f;
        private const float WoundPause = 12f;
        private const float StandingStill = 0.25f;

        private const float ScratchPain = 8f;
        private const float ScratchLimit = 30f;
        private const float LightPain = 25f;
        private const float HeavyPain = 42f;
        private const float WoundLimit = 65f;

        private readonly CuConfig _config;
        private readonly CuVitals _vitals;
        private readonly CuGlass _gear;
        private float _nextContact;
        private float _nextWound;

        internal CuBarbs(CuConfig config, CuVitals vitals, CuGlass gear)
        {
            _config = config;
            _vitals = vitals;
            _gear = gear;
        }

        internal bool Waiting => !_config.WireEnabled.Value || Time.time < _nextContact;

        internal void Reset()
        {
            _nextContact = _nextWound = 0f;
        }

        internal void Touch(Player player, EBodyPart part)
        {
            float speed = player.Velocity.magnitude;
            if (Waiting || speed < StandingStill || !(player.ActiveHealthController.DamageCoeff > 0f))
            {
                return;
            }

            float now = Time.time;
            _nextContact = now + ContactSeconds;
            float gear = _gear.GearLeaves(player, part);
            _vitals.HurtPart(part, ScratchPain * gear, ScratchLimit);

            // A part that already bleeds
            float pace = Mathf.Lerp(0.6f, 1.4f, Mathf.InverseLerp(0.5f, 4f, speed));
            float chance = Mathf.Clamp01(Chance * pace * gear * _config.WireChance.Value);
            if (now < _nextWound || UnityEngine.Random.value >= chance
                || EffectsManager.IsBleeding(player.ActiveHealthController, part))
            {
                return;
            }

            bool heavy = UnityEngine.Random.value < HeavyShare;
            if (!EffectsManager.ApplyBleed(player.ActiveHealthController, part, heavy))
            {
                return;
            }

            _nextWound = now + WoundPause;
            _vitals.HurtPart(part, heavy ? HeavyPain : LightPain, WoundLimit);
        }
    }
}
