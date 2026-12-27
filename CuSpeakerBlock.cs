using System;
using BepInEx.Logging;
using EFT;

namespace CasualtiesUnescaped
{
    /// <summary>
    /// Keeps the player's voice silent while out cold. The game counts blocks, so this blocks once and
    /// unblocks once, on the same speaker, whatever happens to the player in between.
    /// </summary>
    internal sealed class CuSpeakerBlock
    {
        private readonly ManualLogSource _log;
        private BaseSpeaker _speaker;
        private Player _player;
        private bool _failed;

        internal CuSpeakerBlock(ManualLogSource log)
        {
            _log = log;
        }

        internal bool Active => _speaker != null;

        /// <summary>Call every frame while the player is alive.</summary>
        internal void Tick(Player player, bool silent)
        {
            if (_speaker != null && player != _player)
            {
                Release(false);
            }

            if (silent && _speaker == null && !_failed)
            {
                Block(player);
            }
            else if (!silent)
            {
                _failed = false;
                Release(true);
            }
        }

        private void Block(Player player)
        {
            BaseSpeaker speaker = null;
            try
            {
                speaker = player.Speaker;
                speaker.Block();
            }
            catch (Exception exception)
            {
                // Not tried again until the next time out.
                _failed = true;
                _log.LogError($"Casualties Unescaped: could not silence the voice: {exception}");
                return;
            }

            _speaker = speaker;
            _player = player;
            Attempt("stopping the voice", () => speaker.Shut());
            Attempt("cutting the current line", () => player.OnSpeakerRelease(true));
        }

        /// <summary>Safe to call at any time. <paramref name="breathe"/>: let the game restart heavy breathing.</summary>
        internal void Release(bool breathe)
        {
            if (_speaker == null)
            {
                return;
            }

            BaseSpeaker speaker = _speaker;
            Player player = _player;
            _speaker = null;
            _player = null;
            Attempt("giving the voice back", () => speaker.Unblock());
            if (player == null)
            {
                return;
            }

            // The game believes the heavy breathing still plays, and would not start it again.
            Attempt("restarting the breathing", () =>
            {
                player.HeavyBreath = false;
                if (breathe)
                {
                    player.UpdateBreathStatus();
                }
            });
        }

        private void Attempt(string what, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                _log.LogError($"Casualties Unescaped: {what} failed: {exception}");
            }
        }
    }
}
