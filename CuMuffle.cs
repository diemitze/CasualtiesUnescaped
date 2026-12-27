using UnityEngine;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// Dulls the world's sound while you drift off, with a filter on the game's audio listener.
    /// The soundtrack bypasses listener effects, so it stays clear.
    /// </summary>
    internal sealed class CuMuffle
    {
        private const float SearchInterval = 1f;
        private const float ClearLevel = 99f;

        private AudioListener _listener;
        private AudioLowPassFilter _filter;
        private float _nextSearch;

        /// <summary>Call every frame. The worse of the two decides, as in C:U; 100 = clear.</summary>
        internal void Tick(float level, float brain)
        {
            if (level >= ClearLevel && brain >= ClearLevel)
            {
                if (_filter != null && _filter.enabled)
                {
                    _filter.enabled = false;
                }

                return;
            }

            if (!EnsureFilter())
            {
                return;
            }

            float share = Mathf.Clamp01(Mathf.Min(Mathf.Clamp(level / 100f, 0.3f, 1f), brain / 100f));
            _filter.cutoffFrequency = Mathf.Lerp(50f, 22000f, share * share);
            if (!_filter.enabled)
            {
                _filter.enabled = true;
            }
        }

        internal void Dispose()
        {
            if (_filter != null)
            {
                Object.Destroy(_filter);
            }

            _filter = null;
            _listener = null;
        }

        private bool EnsureFilter()
        {
            if (_filter != null && _listener != null && _listener.isActiveAndEnabled)
            {
                return true;
            }

            if (Time.unscaledTime < _nextSearch)
            {
                return false;
            }

            _nextSearch = Time.unscaledTime + SearchInterval;
            Dispose();
            foreach (AudioListener listener in Object.FindObjectsOfType<AudioListener>())
            {
                if (listener != null && listener.isActiveAndEnabled)
                {
                    _listener = listener;
                    _filter = listener.gameObject.AddComponent<AudioLowPassFilter>();
                    break;
                }
            }

            return _filter != null;
        }
    }
}
