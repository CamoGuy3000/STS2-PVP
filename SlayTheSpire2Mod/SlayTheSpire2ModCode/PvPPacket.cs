using System.Collections.Generic;
using System.Text.Json;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public class PvPPacket
    {
        public int SenderRole { get; set; }
        public List<PvPAction> Actions { get; set; } = new List<PvPAction>();

        public byte[] Serialize()
        {
            string json = JsonSerializer.Serialize(this);
            return System.Text.Encoding.UTF8.GetBytes(json);
        }

        public static PvPPacket Deserialize(byte[] data)
        {
            string json = System.Text.Encoding.UTF8.GetString(data);
            return JsonSerializer.Deserialize<PvPPacket>(json);
        }
    }
}