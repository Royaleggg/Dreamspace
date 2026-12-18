using System;
using System.Collections.Generic;

namespace Dreamspace.Npcs
{
    // A read-only view of one visitor's discoveries. Old saves can reconstruct their leads from existing flags.
    public static class NpcJournal
    {
        public readonly struct Entry
        {
            public readonly string Id, Title, Summary, ResidentId;
            public readonly bool Complete;
            internal Entry(string id, string title, string summary, string residentId, bool complete)
            {
                Id = id;
                Title = title;
                Summary = summary;
                ResidentId = residentId;
                Complete = complete;
            }
        }

        public static int Bronze(NpcMemory memory) => TideWatch.Balance(memory);
        public static string Status(NpcMemory memory) => TideWatch.Status(memory);
        public static string Work(NpcMemory memory) => TideWatch.Details(memory);

        // Call on opening the journal or after a decision. No polling, clock dependency or persisted quest cursor.
        public static IReadOnlyList<Entry> Entries(NpcMemory memory)
        {
            if (memory == null) throw new ArgumentNullException(nameof(memory));
            var leads = new List<Entry>();
            var finished = new List<Entry>();
            bool Has(string flag) => memory.Has(flag);
            void Add(string id, string title, string residentId, string summary, bool complete = false)
            {
                (complete ? finished : leads).Add(new Entry(id, title, summary, residentId, complete));
            }

            void Watch()
            {
                if (Has("watch_account"))
                    Add("watch", "The tide watch", "clerk", TideWatch.Record(memory), true);
                else Add("watch", "The tide watch", TideWatch.Next(memory), TideWatch.Summary(memory));
            }
            bool working = TideWatch.Signed(memory) || TideWatch.Calls(memory) > 0;
            if (working) Watch();

            const string arch = "The last ferry";
            if (Has("tess_love")) Add("arch", arch, "tess", "Tessaly knows Seravin still carries the song. He wrote it where he keeps the names he loves.", true);
            else if (Has("sera_song")) Add("arch", arch, "tess", "Tell Tessaly where Seravin wrote the notes. She may know why he used to come into her shop.");
            else if (Has("lyra_note")) Add("arch", arch, "sera", "Take Lyra’s three notes to Seravin. Remember to wait for the answering whistle.");
            else if (Has("tess_wire")) Add("arch", arch, "lyra", "Tessaly’s receiver picked up a tune. Hum the three notes to Lyra at the cove.");
            else if (Has("sera_call")) Add("arch", arch, "tess", "Seravin came away from Tessaly’s shop with two ferry tickets. Ask her who the second one was for.");
            else Add("arch", arch, "sera", "Look through the silent arch with Seravin. Ask him what he sees from his side.");

            if (Has("bor_bell"))
                Add("bell", "The Ferryman’s Bell", "bor", "The bell rang clear. Borim can repeat the lesson. Lyra heard it from a place few people can reach.", true);
            else Add("bell", "The Ferryman’s Bell", "bor", "Borim needs a steady hand at the anvil. Ask him to teach you how to forge a bell.");
            if (!working) Watch();

            const string shelf = "The low shelf";
            if (Has("pip_toast")) Add("shelf", shelf, "mara", "Mara’s shelf is open. For once Pip found two clean mugs at the same time.", true);
            else if (Has("mara_open")) Add("shelf", shelf, "pip", "The free shelf is open. Pip has been practicing a toast for Mara.");
            else if (Has("bor_rack")) Add("shelf", shelf, "mara", "Take the rack to Mara. Borim says she can keep her money.");
            else if (Has("mara_order")) Add("shelf", shelf, "bor", "Ask Borim to make a low rack with round corners. The boy who broke the jar should be able to reach it.");
            else if (Has("pip_jars")) Add("shelf", shelf, "mara", "Pip saved the clear jars. Ask Mara about the shelf outside her door.");

            const string letter = "The unopened letter";
            if (Has("bol_reply")) Add("letter", letter, "bol", "Bolin wrote first. His brother has a place to sleep if he ever comes home.", true);
            else if (Has("dusk_brother")) Add("letter", letter, "bol", "Dusk agreed to carry a reply if he finds the road open. Tell Bolin exactly what he said.");
            else if (Has("bol_wait") || Has("bol_amends")) Add("letter", letter, "dusk", "Ask Dusk whether he still rides the road to Bolin’s brother.");
            else if (Has("bol_push")) Add("letter", letter, "bol", "Bolin will open the letter in his own time. I owe him an apology.");

            const string blade = "A blade with no edge";
            if (Has("van_answer")) Add("hilt", blade, "van", "The rune gave the hilt a blade. The same wood across the shoulders would give it wings.", true);
            else if (Has("bor_hilt")) Add("hilt", blade, "van", "Return to Vandrel with the bare hilt. Leave room for the rune to work.");
            else if (Has("van_trial")) Add("hilt", blade, "bor", "Vandrel sent me to Borim for a blade with no edge.");

            const string wind = "Three sails";
            if (Has("ayl_safe")) Add("sails", wind, "ayl", "All three boats came through. Aylin spotted her brother on the last one.", true);
            else if (Has("lyra_calm")) Add("sails", wind, "ayl", "Lyra sang them through the reef. Ask Aylin to count the sails.");
            else if (Has("ayl_storm")) Add("sails", wind, "lyra", "Aylin saw three boats south of the reef. Take word of the storm to Lyra.");

            const string report = "Two Voices";
            if (Has("press_hagno_hold")) Add("voices", report, "tess", "Wren sealed the copy under two thumbprints. Tessaly still has the bill.", true);
            else if (Has("press_hagno_call")) Add("voices", report, "tess", "Wren printed a request for witnesses and withheld the coat. Tessaly is watching the replies.", true);
            else if (Has("tess_hagno")) Add("voices", report, "press", "Show Wren the two accounts of Rennard’s death. Leave the receiver out of the paper.");

            const string lamps = "Thirteen lamps";
            if (Has("orra_paid")) Add("lamps", lamps, "miner", "The mine paid the apprentice. Orra had to turn in her keys.", true);
            else if (Has("orra_fund")) Add("lamps", lamps, "miner", "Every worker signed. Orra kept her keys. The crew will stay above ground until the girl is paid.", true);
            else if (Has("kit_streets") || Has("kit_doors")) Add("lamps", lamps, "miner", "Kit finished the round. Ask Orra what happened to the thirteenth wage.");
            else if (Has("press_named")) Add("lamps", lamps, "crier", "Help Kit read the signed complaint where the paymaster can hear it.");
            else if (Has("press_shield")) Add("lamps", lamps, "crier", "Help Kit slip a petition under each door. Keep Orra’s name private.");
            else if (Has("edric_roll")) Add("lamps", lamps, "press", "Edric certified the missing wage. Ask Wren what it would cost Orra to print it.");
            else if (Has("saff_wash")) Add("lamps", lamps, "clerk", "Take the restored mark to Edric at the registry. He keeps the original contracts.");
            else if (Has("orra_slate")) Add("lamps", lamps, "alch", "Saff might be able to bring the missing mark back on Orra’s lamp slate.");

            const string cart = "The supper round";
            if (Has("fen_share")) Add("cart", cart, "wood", "Fen has Thursdays off. The volunteers share the soup round now.", true);
            else if (Has("bea_supper")) Add("cart", cart, "wood", "Take a bowl back to Fen. He always forgets his own supper.");
            else if (Has("ivo_roots")) Add("cart", cart, "cook", "Take Nell’s fish and Ivo’s prize turnips to Bea at the kettle.");
            else if (Has("nell_catch")) Add("cart", cart, "farm", "Nell’s catch needs to feed thirteen people. Ask Ivo for the sweetest roots he has.");
            else if (Has("lio_lane")) Add("cart", cart, "fish", "The first stop on Lio’s route is Nell’s basket. Ask how many people it will feed.");
            else if (Has("tamsin_cart")) Add("cart", cart, "guide", "The wheel runs true again. Ask Lio for a gentler route up the hill.");
            else if (Has("fen_board")) Add("cart", cart, "carp", "Take Fen’s straight-grained ash to Tamsin for the soup cart.");

            const string hour = "A sound from tomorrow";
            if (Has("chronus_kept")) Add("hour", hour, "chronus", "Silens holds the sound. Chronus can let tomorrow surprise him.", true);
            else if (Has("chronus_help")) Add("hour", hour, "chronus", "We helped the families unpack. A bell by itself promises no crossing.", true);
            else if (Has("chronus_cost")) Add("hour", hour, "chronus", "The tickets were sold. Chronus could use a second pair of hands helping families unpack.");
            else if (Has("vesper_sale")) Add("hour", hour, "chronus", "The merchant sold the sound to a ticket printer. Warn Chronus.");
            else if (Has("silens_trade")) Add("hour", hour, "vesper", "Ask Vesper at the twilight market what tomorrow’s bell would fetch.");
            else if (Has("silens_hush")) Add("hour", hour, "chronus", "Tell Chronus that Silens sealed the bell away.");
            else if (Has("chronus_grain")) Add("hour", hour, "silens", "Show Master Silens the grain that fell the wrong way.");

            const string wax = "The missing pans";
            if (Has("vela_archive")) Add("wax", wax, "vela", "Vela distributed copies of the king’s admission. The question of the theft remains open.", true);
            else if (Has("vela_quiet")) Add("wax", wax, "vela", "Vela showed me where to look in the household accounts. We kept the audience private.", true);
            else if (Has("king_record")) Add("wax", wax, "vela", "Take the signed transcript to Vela.");
            else if (Has("king_quiet")) Add("wax", wax, "vela", "Ask Vela how much the court spent on salt last winter.");
            else if (Has("cain_ledger")) Add("wax", wax, "king", "Cain paid the researchers. Ask Aldric what he promised them.");
            else if (Has("sorel_receipt")) Add("wax", wax, "cain", "Show Cain the receipt from Sorel’s hearth.");
            else if (Has("vela_loss")) Add("wax", wax, "vela", "Vela entered my name in the ledger. I admitted helping Sorel burn the receipt.", true);
            else if (Has("sorel_burn")) Add("wax", wax, "vela", "The receipt went into Sorel’s fire. The paper trail ends at the hearth.", true);
            else if (Has("vela_seal") || Has("vela_accuse") || Has("vela_witness")) Add("wax", wax, "sorel", "Search Sorel’s archive for a record of the payments.");
            else if (Has("dusk_ally") || Has("dusk_expose") || Has("sera_alarm")) Add("wax", wax, "vela", "Speak to Councilor Vela about the evidence. A witness is only a starting point.");

            const string hall = "The orchestra steps";
            if (Has("kleen_ashes") && Has("kleen_price")) Add("hall", hall, "kleen", "Kleen recognized both stories. He still remembers what lay beneath the hat.", true);
            else if (Has("less_ashes") && !Has("kleen_ashes")) Add("hall", hall, "kleen", "The acolyte indicated a circle of ash. Kleen may recognize the place.");
            else if (Has("iss_peace") && !Has("kleen_price")) Add("hall", hall, "kleen", "Issinor thanked someone on the orchestra steps. Kleen was there that night.");
            else if (Has("kleen_ashes")) Add("hall", hall, "iss", "Leave room on the orchestra steps. The young man there seems willing to share the silence.");
            else if (Has("kleen_price")) Add("hall", hall, "less", "Wait beside the acolyte in the fog. Give him time.");

            leads.AddRange(finished);
            return leads.AsReadOnly();
        }
    }
}
