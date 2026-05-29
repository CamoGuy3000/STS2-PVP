using MegaCrit.Sts2.Core.Models; // Ensure this matches where ModelId lives

namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
{
    public class PvPAction
    {
        public string Type { get; set; }
        // Changed from string to ModelId!
        public ModelId PowerId { get; set; }
        public int Amount { get; set; }
    }
}