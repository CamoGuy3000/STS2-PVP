////using MegaCrit.Sts2.Core.Models;
////using MegaCrit.Sts2.Core.Models.Monsters;
////using MegaCrit.Sts2.Core.Rooms;
////using System.Collections.Generic;

////namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
////{
////    public sealed class PvPEncounter : EncounterModel
////    {
////        public override RoomType RoomType => RoomType.Monster;
////        //public override IReadOnlyList<string> Slots => new string[] { "front" };

////        public override bool HasScene => true;

////        public override IEnumerable<MonsterModel> AllPossibleMonsters => [ModelDb.Monster<PvPPlayerMonster>()];

////        protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
////        {
////            //return [(ModelDb.Monster<PvPPlayerMonster>().ToMutable(), "front")];
////            return [(ModelDb.Monster<PvPPlayerMonster>().ToMutable(), null)];
////        }
////    }

////    //public sealed class PvPEncounter : EncounterModel
////    //{
////    //    public override RoomType RoomType => RoomType.Monster;

////    //    public override IEnumerable<MonsterModel> AllPossibleMonsters => [ModelDb.Monster<Mawler>()];

////    //    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
////    //    {
////    //        return [(ModelDb.Monster<Mawler>().ToMutable(), null)];
////    //    }
////    //}
////}




//using MegaCrit.Sts2.Core.Models;
//using MegaCrit.Sts2.Core.Rooms;
//using System.Collections.Generic;

//namespace SlayTheSpire2Mod.SlayTheSpire2ModCode
//{
//    public sealed class PvPEncounter : EncounterModel
//    {
//        public override RoomType RoomType => RoomType.Monster;
//        public override IReadOnlyList<string> Slots => new string[] { "front" };

//        // This triggers the Harmony patch above
//        public override bool HasScene => true;

//        public override IEnumerable<MonsterModel> AllPossibleMonsters => [ModelDb.Monster<PvPPlayerMonster>()];

//        protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
//        {
//            // MUST be "front" so the hitbox aligns with the Axebots room marker
//            return [(ModelDb.Monster<PvPPlayerMonster>().ToMutable(), "front")];
//        }
//    }
//}