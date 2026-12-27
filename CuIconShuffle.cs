using System;
using System.Collections.Generic;
using BepInEx.Logging;
using EFT.UI;
using EFT.UI.DragAndDrop;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// Shows items with each other's pictures. Only the picture of a view on the screen is exchanged: the item, its
    /// icon and the icon cache are never touched, so nothing of this can be saved or sent. One icon always gets the
    /// same wrong one, of the same size if there is any.
    /// </summary>
    internal sealed class CuIconShuffle
    {
        private const float SweepInterval = 1f;

        private sealed class Shown
        {
            internal Image Image;
            internal ItemIcon Icon;
            internal Sprite Put;
            internal bool Aspect;
        }

        private readonly ManualLogSource _log;
        private readonly Func<bool> _install;
        private readonly Dictionary<IntPtr, Shown> _shown = new Dictionary<IntPtr, Shown>();
        private readonly Dictionary<IntPtr, Sprite> _known = new Dictionary<IntPtr, Sprite>();
        private readonly Dictionary<IntPtr, Sprite> _swaps = new Dictionary<IntPtr, Sprite>();
        private readonly List<Sprite> _candidates = new List<Sprite>();
        private bool _active;
        private bool _installed;
        private bool _failed;
        private float _nextSweep;

        /// <param name="install">Puts the hooks in place. Called once, the first time it is needed.</param>
        internal CuIconShuffle(ManualLogSource log, Func<bool> install)
        {
            _log = log;
            _install = install;
        }

        internal void Begin()
        {
            if (_active || _failed)
            {
                return;
            }

            if (!_installed)
            {
                // Without the hooks the sweep still finds everything, up to a second late.
                _installed = true;
                _install();
            }

            _active = true;
            _nextSweep = 0f;
            Guarded(() => Sweep(true));
        }

        internal void Tick()
        {
            if (_active && Cursor.visible && Time.unscaledTime >= _nextSweep)
            {
                _nextSweep = Time.unscaledTime + SweepInterval;
                Guarded(() => Sweep(false));
            }
        }

        /// <summary>Every picture goes back. Safe to call at any time.</summary>
        internal void End()
        {
            _active = false;
            foreach (Shown shown in _shown.Values)
            {
                try
                {
                    Restore(shown);
                }
                catch (Exception exception)
                {
                    _log.LogError($"Casualties Unescaped: an item icon could not be put back: {exception}");
                }
            }

            _shown.Clear();
            _known.Clear();
            _swaps.Clear();
        }

        internal void OnShown(ItemView view)
        {
            if (_active)
            {
                Guarded(() => Apply(view.MainImage, view._itemIcon));
            }
        }

        internal void OnShown(ItemIconView view)
        {
            if (_active)
            {
                Guarded(() => Apply(view.MainImage, view.ItemIcon));
            }
        }

        private void Guarded(Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                _failed = true;
                _log.LogError($"Casualties Unescaped: swapping item icons failed, turned off: {exception}");
                End();
            }
        }

        /// <param name="learn">Look at everything once before the first swap, for a better mix.</param>
        private void Sweep(bool learn)
        {
            var gone = new List<IntPtr>();
            foreach (KeyValuePair<IntPtr, Shown> pair in _shown)
            {
                if (pair.Value.Image == null)
                {
                    gone.Add(pair.Key);
                }
            }

            foreach (IntPtr key in gone)
            {
                _shown.Remove(key);
            }

            FindObjectsInactive which = learn ? FindObjectsInactive.Include : FindObjectsInactive.Exclude;
            var views = new List<(Image, ItemIcon)>();
            foreach (UnityEngine.Object found in UnityEngine.Object.FindObjectsByType(Il2CppType.Of<ItemView>(), which, FindObjectsSortMode.None))
            {
                ItemView view = found.TryCast<ItemView>();
                if (view != null)
                {
                    views.Add((view.MainImage, view._itemIcon));
                }
            }

            foreach (UnityEngine.Object found in UnityEngine.Object.FindObjectsByType(Il2CppType.Of<ItemIconView>(), which, FindObjectsSortMode.None))
            {
                ItemIconView view = found.TryCast<ItemIconView>();
                if (view != null)
                {
                    views.Add((view.MainImage, view.ItemIcon));
                }
            }

            foreach ((Image _, ItemIcon icon) in views)
            {
                Learn(icon?.Sprite);
            }

            foreach ((Image image, ItemIcon icon) in views)
            {
                Apply(image, icon);
            }
        }

        private void Learn(Sprite sprite)
        {
            if (sprite != null)
            {
                _known[sprite.Pointer] = sprite;
            }
        }

        private void Apply(Image image, ItemIcon icon)
        {
            Sprite real = image == null ? null : icon?.Sprite;
            if (real == null)
            {
                return;
            }

            Learn(real);
            _shown.TryGetValue(image.Pointer, out Shown shown);
            Sprite now = image.sprite;
            bool isReal = now != null && now.Pointer == real.Pointer;
            bool isOurs = shown != null && (now == null || now.Pointer == shown.Put.Pointer);
            if (!isReal && !isOurs)
            {
                // The view shows something else on purpose.
                return;
            }

            Sprite wrong = WrongFor(real);
            if (wrong == null || (now != null && now.Pointer == wrong.Pointer))
            {
                return;
            }

            if (shown == null)
            {
                shown = new Shown { Image = image, Aspect = image.preserveAspect };
                _shown[image.Pointer] = shown;
            }

            shown.Icon = icon;
            shown.Put = wrong;
            image.preserveAspect = shown.Aspect || !SameSize(real, wrong);
            image.sprite = wrong;
        }

        private static void Restore(Shown shown)
        {
            if (shown.Image == null)
            {
                return;
            }

            shown.Image.preserveAspect = shown.Aspect;
            Sprite now = shown.Image.sprite;
            if (now == null || now.Pointer == shown.Put.Pointer)
            {
                shown.Image.sprite = shown.Icon.Sprite;
            }
        }

        private Sprite WrongFor(Sprite real)
        {
            if (_swaps.TryGetValue(real.Pointer, out Sprite wrong) && wrong != null)
            {
                return wrong;
            }

            // Same size if possible, else the most similar shape.
            _candidates.Clear();
            float shape = Shape(real);
            float best = float.MaxValue;
            foreach (Sprite other in _known.Values)
            {
                if (other == null || other.Pointer == real.Pointer)
                {
                    continue;
                }

                float off = SameSize(real, other) ? -1f : Mathf.Abs(Shape(other) - shape);
                if (off < best - 0.001f)
                {
                    best = off;
                    _candidates.Clear();
                }

                if (off <= best + 0.001f)
                {
                    _candidates.Add(other);
                }
            }

            if (_candidates.Count == 0)
            {
                return null;
            }

            wrong = _candidates[UnityEngine.Random.Range(0, _candidates.Count)];
            _swaps[real.Pointer] = wrong;
            return wrong;
        }

        private static float Shape(Sprite sprite)
        {
            Rect rect = sprite.rect;
            return Mathf.Log(Mathf.Max(1f, rect.width) / Mathf.Max(1f, rect.height));
        }

        private static bool SameSize(Sprite one, Sprite other)
        {
            Rect a = one.rect;
            Rect b = other.rect;
            return Mathf.Abs(a.width - b.width) < 1.5f && Mathf.Abs(a.height - b.height) < 1.5f;
        }
    }
}
