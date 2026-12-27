using EFT.UI;
using UnityEngine;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// Hides the effect icons next to the body figure of Tarkov's raid HUD, and nothing else. They only turn
    /// transparent: the game keeps updating them, so letting go shows them exactly as they would have been.
    /// </summary>
    internal sealed class CuGameStrip
    {
        private const float SearchInterval = 1f;

        private CharacterHealthPanel _panel;
        private CanvasGroup _group;
        private bool _added;
        private float _alpha = 1f;
        private float _nextSearch;

        /// <summary>Call every frame while the icons must stay hidden.</summary>
        internal void Hide()
        {
            if (_panel == null)
            {
                Restore();
                if (Time.unscaledTime < _nextSearch)
                {
                    return;
                }

                _nextSearch = Time.unscaledTime + SearchInterval;
                _panel = Object.FindObjectOfType<CharacterHealthPanel>();
                if (_panel == null)
                {
                    return;
                }
            }

            if (_group == null)
            {
                GameObject strip = _panel._effectsPanel;
                if (strip == null)
                {
                    return;
                }

                _group = strip.GetComponent<CanvasGroup>();
                _added = _group == null;
                if (_added)
                {
                    _group = strip.AddComponent<CanvasGroup>();
                    _group.interactable = false;
                    _group.blocksRaycasts = false;
                }
                else
                {
                    _alpha = _group.alpha;
                }
            }

            if (_group.alpha != 0f)
            {
                _group.alpha = 0f;
            }
        }

        /// <summary>Safe to call at any time, also after the game removed the panel.</summary>
        internal void Restore()
        {
            if (_group != null)
            {
                _group.alpha = _added ? 1f : _alpha;
                if (_added)
                {
                    Object.Destroy(_group);
                }
            }

            _group = null;
            _added = false;
            _alpha = 1f;
            _panel = null;
        }
    }
}
