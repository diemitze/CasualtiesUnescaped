using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// How high the moodle row sits. In the raid: always at the same place at the bottom, whatever else is shown.
    /// On the inventory screens: wherever it covers the fewest items and buttons, found by asking the game's
    /// own interface what lies under it, one height per frame.
    /// </summary>
    internal sealed class CuMoodleSpot
    {
        private const float Bottom = 14f;

        private const int Heights = 12;
        private const float HeightStep = 26f;
        private const int Columns = 8;
        private const float RescanInterval = 3f;

        private readonly int[] _cost = new int[Heights];
        private float _nextScan;
        private int _scan = -1;
        private int _best;
        private float _height = Bottom;
        private bool _inMenu;

        /// <summary>Returns the lower edge of the row in canvas units.</summary>
        internal float Tick(bool menu, Vector2 row, float canvasScale)
        {
            if (menu != _inMenu)
            {
                _inMenu = menu;
                _scan = menu ? 0 : -1;
                _height = HeightOf(_best);
            }

            if (!menu)
            {
                return Bottom;
            }

            Scan(row, canvasScale);
            _height = Mathf.Lerp(_height, HeightOf(_best), Time.unscaledDeltaTime * 10f);
            return _height;
        }

        private static float HeightOf(int index)
        {
            return 6f + index * HeightStep;
        }

        private void Scan(Vector2 row, float canvasScale)
        {
            if (_scan < 0)
            {
                if (Time.unscaledTime < _nextScan)
                {
                    return;
                }

                _scan = 0;
            }

            _cost[_scan] = CostAt(HeightOf(_scan), row, canvasScale);
            _scan++;
            if (_scan < Heights)
            {
                return;
            }

            _scan = -1;
            _nextScan = Time.unscaledTime + RescanInterval;
            int best = 0;
            for (int i = 1; i < Heights; i++)
            {
                if (_cost[i] < _cost[best])
                {
                    best = i;
                }
            }

            // Stay put unless it is clearly better elsewhere.
            if (_cost[best] < _cost[_best] * 0.6f)
            {
                _best = best;
            }
        }

        private static int CostAt(float height, Vector2 row, float canvasScale)
        {
            EventSystem events = EventSystem.current;
            if (events == null)
            {
                return 0;
            }

            int cost = 0;
            var pointer = new PointerEventData(events);
            var hits = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
            float width = row.x * canvasScale;
            for (int line = 0; line < 2; line++)
            {
                float y = (height + row.y * (line == 0 ? 0.15f : 0.85f)) * canvasScale;
                for (int column = 0; column < Columns; column++)
                {
                    pointer.position = new Vector2(Screen.width * 0.5f + width * ((column + 0.5f) / Columns - 0.5f), y);
                    hits.Clear();
                    events.RaycastAll(pointer, hits);
                    if (hits.Count > 0)
                    {
                        // Only the topmost can be clicked.
                        cost += CostOf(hits[0].gameObject);
                    }
                }
            }

            return cost;
        }

        private static int CostOf(GameObject target)
        {
            if (target == null)
            {
                return 0;
            }

            if (target.GetComponentInParent<Selectable>() != null || target.GetComponentInParent<ItemView>() != null)
            {
                return 3;
            }

            return target.GetComponentInParent<SlotView>() != null || target.GetComponentInParent<GridView>() != null ? 1 : 0;
        }
    }
}
