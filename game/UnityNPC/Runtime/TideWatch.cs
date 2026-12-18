using System;

namespace Dreamspace.Npcs
{
    // One shift across three households. The player can change jobs or take a break between any two calls.
    // Each call has exactly one outcome, which doubles as a receipt. No wall clock or passive pay.
    static class TideWatch
    {
        internal static int Calls(NpcMemory m)
        {
            if (!(m.Has("watch_fish") || m.Has("watch_chest") || m.Has("watch_voice"))) return 0;
            if (!(m.Has("watch_floor") || m.Has("watch_ramp") || m.Has("watch_bunk") || m.Has("watch_wheels"))) return 1;
            if (!(m.Has("watch_roll") || m.Has("watch_split") || m.Has("watch_share") || m.Has("watch_kettle"))) return 2;
            return 3;
        }

        internal static bool Crown(NpcMemory m) => m.watchTerms == "crown";
        internal static bool Independent(NpcMemory m) => m.watchTerms == "independent";
        internal static bool Signed(NpcMemory m) => Crown(m) || Independent(m);
        internal static bool Done(NpcMemory m) => Calls(m) == 3;
        internal static bool Available(NpcMemory m, int number) => Signed(m) && Calls(m) == number - 1;
        internal static bool CanSign(NpcMemory m) => !Crown(m) && !Done(m);
        internal static bool CanCamp(NpcMemory m) => !Independent(m) && !Done(m);

        static int CrownPayCount(NpcMemory m) => Math.Min(Calls(m), Math.Max(0, m.crownCalls));
        static bool Served(NpcMemory m) => Calls(m) > m.watchStart;
        static bool Covered(NpcMemory m) => Crown(m) && Served(m) && CrownPayCount(m) > 0;
        internal static bool Ate(NpcMemory m) => m.Has("watch_meal") || m.Has("watch_bowl");
        internal static bool Housed(NpcMemory m) => m.Has("watch_key") || m.Has("watch_room") || m.Has("watch_tent");
        internal static bool Supper(NpcMemory m) => Covered(m) && !Ate(m) && !m.Has("watch_share");
        internal static bool Bunk(NpcMemory m) => Covered(m) && !Housed(m) && !m.Has("watch_bunk");
        internal static bool CanEat(NpcMemory m) => !Ate(m) && (Supper(m) || Balance(m) >= 2);
        internal static bool CanSleep(NpcMemory m) => !Housed(m) && (Bunk(m) || Balance(m) >= 3);
        internal static bool CanPitch(NpcMemory m) => Independent(m) && Served(m) && !Housed(m);

        internal static int Earned(NpcMemory m) => 7 * Calls(m) - 3 * CrownPayCount(m);

        internal static int Balance(NpcMemory m)
        {
            // The Crown pays four per call and covers a meal and a bed. Lio pays seven in cash.
            int purse = Earned(m);
            if (m.Has("watch_wheels")) purse -= 5;
            if (m.Has("watch_kettle")) purse -= 5;
            if (m.Has("watch_bowl")) purse -= 2;
            if (m.Has("watch_room")) purse -= 3;
            return Math.Max(0, purse);
        }

        internal static void Normalize(NpcMemory m)
        {
            if (!Signed(m)) m.watchTerms = "";
            m.crownCalls = CrownPayCount(m);
            m.watchStart = Signed(m) ? Math.Min(Calls(m), Math.Max(0, m.watchStart)) : 0;
        }

        // A new employer covers expenses after the next call. Changing crews cannot restore forfeited board.
        static void Join(NpcMemory m, string terms)
        {
            m.watchTerms = terms;
            m.watchStart = Signed(m) ? Calls(m) : 0;
        }
        internal static void Sign(NpcMemory m) => Join(m, "crown");
        internal static void Camp(NpcMemory m) => Join(m, "independent");
        internal static void Resign(NpcMemory m) => Join(m, "");

        // Called before the result flag is added. Only committed choices change wages.
        internal static void FinishCall(NpcMemory m)
        {
            m.crownCalls = CrownPayCount(m) + (Crown(m) ? 1 : 0);
        }

        internal static string Status(NpcMemory m)
        {
            if (Crown(m)) return "Crown watch";
            if (Independent(m)) return "Independent";
            return Done(m) ? "Watch complete" : "Off duty";
        }

        internal static string Next(NpcMemory m)
        {
            if (!Signed(m)) return "clerk";
            return Calls(m) switch { 0 => "fish", 1 => "carp", 2 => "cook", _ => "clerk" };
        }

        internal static string Summary(NpcMemory m)
        {
            int count = Calls(m);
            if (!Signed(m) && count < 3)
                return count == 0
                    ? "Ask Edric about the tide watch. The Crown offers a bunk and supper. Lio pays more if you camp."
                    : "The watch is on hold. Edric can put you back on the roll. Lio can find you a spot on his crew.";
            return count switch
            {
                0 => "Nell needs a hand at the landing before the tide covers the sandbar.",
                1 => "Tamsin has a pile of short boards and two places that need them. Find her at the workshop.",
                2 => "Report to Bea at the kitchen. There are more hands on the watch than names on the roll.",
                _ => "Three calls answered. Edric has the last page of the register. Ask how the village fared."
            };
        }

        internal static string Details(NpcMemory m)
        {
            int count = Calls(m);
            if (count == 0)
            {
                if (Crown(m)) return "4 bronze per call. First call earns a bunk and supper while signed on. Return the key to Edric to leave.";
                if (Independent(m)) return "7 bronze per call. Lio can lend you a tent after the first call. Buy your own supper at Bea’s.";
                return "Tide watch • Edric offers a bunk, supper and 4 bronze a call. Lio pays 7 if you find your own board.";
            }
            string bed = m.Has("watch_tent") ? "Camped" : Housed(m) ? "Slept indoors" :
                Bunk(m) ? "Bunk at Edric’s" : CanPitch(m) ? "Tent at Lio’s" :
                Independent(m) ? "Tent after next call" :
                Crown(m) && !Served(m) && !m.Has("watch_bunk") ? "Bunk after next call" : "No bed";
            string meal = Ate(m) ? "Fed" : Supper(m) ? "Supper at Bea’s" :
                Crown(m) && !Served(m) ? "Supper after next call" : "Own meals";
            string terms = count == 3 ? "Shift finished" : Crown(m) ? "4 bronze a call" : Independent(m) ? "7 bronze a call" : "Paused";
            return $"{count}/3 calls  ·  {terms}  ·  {bed}  ·  {meal}";
        }

        internal static string Record(NpcMemory m)
        {
            string shore = m.Has("watch_voice") ? "Nell kept her mother’s voice." :
                m.Has("watch_chest") ? "All six ferry calls survived." : "The chest sank. We saved the fish.";
            string wood = m.Has("watch_wheels") ? "Cots took the long lane." :
                m.Has("watch_bunk") ? "My bunk became a ramp." :
                m.Has("watch_ramp") ? "The cots rolled outside." : "The camp stayed dry.";
            string table = m.Has("watch_share") ? "My ticket opened the stores." :
                m.Has("watch_kettle") ? "Five bronze filled every bowl." :
                m.Has("watch_split") ? "Everyone shared one pot." : "Five left with hot bread.";
            return $"{shore} {wood} {table} Edric added five names.";
        }
    }
}
