using System;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace CasualtiesUnescaped.Fika
{
    /// <summary>Carries one message of the mod. Fika reuses the struct, so reading always sets the field.</summary>
    public struct CuPacket : INetSerializable
    {
        private const int MostBytes = 1000;

        public byte[] Data;

        public void Serialize(NetDataWriter writer)
        {
            byte[] data = Data ?? Array.Empty<byte>();
            writer.Put((ushort)data.Length);
            writer.Put(data);
        }

        public void Deserialize(NetDataReader reader)
        {
            int length = reader.GetUShort();
            Data = Array.Empty<byte>();
            if (length > MostBytes || length > reader.AvailableBytes)
            {
                reader.SkipBytes(reader.AvailableBytes);
                return;
            }

            var data = new byte[length];
            reader.GetBytes(data, length);
            Data = data;
        }
    }
}
