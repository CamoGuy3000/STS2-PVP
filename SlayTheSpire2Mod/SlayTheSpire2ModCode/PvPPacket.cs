using System.Text.Json;

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public class PvPPacket
    {
        public int SenderRole { get; set; }
        public int Damage { get; set; }
        // We will add Block and Debuff Dictionaries here in the next step!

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