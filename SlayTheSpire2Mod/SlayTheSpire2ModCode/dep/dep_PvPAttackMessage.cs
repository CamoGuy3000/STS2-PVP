//using MegaCrit.Sts2.Core.Multiplayer.Messages;
//using MegaCrit.Sts2.Core.Multiplayer.Serialization;
//using MegaCrit.Sts2.Core.Multiplayer.Transport;
//using MegaCrit.Sts2.Core.Logging;

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    // The struct defines the exact shape of our custom packet
//    public record struct PvPAttackMessage : INetMessage, IPacketSerializable
//    {
//        // Our payload!
//        public int Damage;

//        // Tell the engine to send this to the other player
//        public bool ShouldBroadcast => true;

//        // Combat data is important! Ensure Steam guarantees delivery.
//        public NetTransferMode Mode => NetTransferMode.Reliable;

//        public LogLevel LogLevel => LogLevel.Info;

//        // How the game turns the data into bytes for the internet
//        public void Serialize(PacketWriter writer)
//        {
//            writer.WriteInt(Damage);
//        }

//        // How the receiving computer turns the bytes back into data
//        public void Deserialize(PacketReader reader)
//        {
//            Damage = reader.ReadInt();
//        }
//    }
//}