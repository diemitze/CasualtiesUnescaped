using EFT;

namespace CasualtiesUnescaped.Coop
{
    /// <summary>
    /// What the optional Fika add-on (CasualtiesUnescaped.Fika.dll) provides. The mod writes and reads its own messages,
    /// the add-on only carries them, so nothing in here knows Fika.
    /// </summary>
    public interface ICuNetwork
    {
        /// <summary>This game runs the raid, with or without a player of its own.</summary>
        bool IsHost { get; }

        /// <summary>A host without a screen. Its own player is only a placeholder.</summary>
        bool IsHeadless { get; }

        /// <summary>Host only: how many games are connected.</summary>
        int PeerCount { get; }

        /// <summary>The number every game knows a player by. Negative when there is none.</summary>
        int IdOf(Player player);

        /// <summary>Null while this game has not spawned that player.</summary>
        Player Find(int id);

        /// <summary>Lying on the ground in Fika's own way, waiting to be revived.</summary>
        bool IsDowned(Player player);

        bool IsConnected(object peer);

        /// <summary>A client always sends to the host, whatever <paramref name="peer"/> is.</summary>
        void Send(object peer, byte[] message, bool reliable);

        /// <summary>Lets this mod's effects through to the other players, or holds them back.</summary>
        /// <returns>False when this version of Fika offers no way to do that.</returns>
        bool ShareEffects(string[] names, bool share);

        /// <summary>A line on the screen.</summary>
        void Warn(string text);
    }
}
