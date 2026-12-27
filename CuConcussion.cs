namespace CasualtiesUnescaped
{
    /// <summary>
    /// When a badly hurt head knocks you out. C:U keeps you out until the head heals, but nothing heals by itself
    /// in Tarkov, so each concussion counts once: becoming concussed, or one more solid hit to the head later on.
    /// </summary>
    internal sealed class CuConcussion
    {
        /// <summary>
        /// The head must get better than this before it can count as newly concussed. A little below the limit of the
        /// moodle, so that health moving around that limit does not drop you again and again.
        /// </summary>
        private const float HealedBelow = 75f;

        /// <summary>A concussed head has 7 of 35 health left at most, so a hit you survive is never big.</summary>
        private const float SolidHit = 2f;

        /// <summary>Seconds awake before another hit can knock you out again.</summary>
        private const float AwakeBetween = 60f;

        private bool _concussed;
        private bool _hit;
        private float _pause;

        internal void Reset()
        {
            _concussed = false;
            _hit = false;
            _pause = 0f;
        }

        /// <summary>Only remembered here: the same hit may still turn out to be deadly.</summary>
        internal void OnHeadHit(float damage)
        {
            _hit |= damage >= SolidHit;
        }

        /// <summary>Call after each vitals step. True when you drop now.</summary>
        /// <param name="headDamage">0 to 100.</param>
        /// <param name="conscious">False while you are out already.</param>
        /// <param name="able">False at the start of a raid, while dying and in a last stand: noticed, but no knockout.</param>
        internal bool Step(bool concussed, float headDamage, bool conscious, bool able, float seconds)
        {
            bool hit = _hit;
            _hit = false;
            if (conscious && _pause > 0f)
            {
                _pause -= seconds;
            }

            if (!concussed)
            {
                _concussed = _concussed && headDamage >= HealedBelow;
                return false;
            }

            bool entered = !_concussed;
            _concussed = true;
            if (!able || (!entered && (!hit || !conscious || _pause > 0f)))
            {
                return false;
            }

            _pause = AwakeBetween;
            return true;
        }
    }
}
