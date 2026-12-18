using System;

namespace Dreamspace.Npcs
{
    public static class NpcSchedule
    {
        // Business hours govern trade. NPCs can still talk after hours.
        public static bool IsOpen(int opens, int closes, DateTime local)
        {
            if (opens < 0 || opens > 23) throw new ArgumentOutOfRangeException(nameof(opens));
            if (closes < 0 || closes > 24) throw new ArgumentOutOfRangeException(nameof(closes));
            if (opens == closes) return true;
            return opens < closes
                ? local.Hour >= opens && local.Hour < closes
                : local.Hour >= opens || local.Hour < closes;
        }

        // Calculate Gregorian Easter for the supplied year so holiday tests need no system clock.
        private static DateTime Easter(int year)
        {
            int a = year % 19, b = year / 100, c = year % 100;
            int h = (19 * a + b - b / 4 - (b - (b + 8) / 25 + 1) / 3 + 15) % 30;
            int l = (32 + 2 * (b % 4) + 2 * (c / 4) - h - c % 4) % 7;
            int n = h + l - 7 * ((a + 11 * h + 22 * l) / 451) + 114;
            return new DateTime(year, n / 31, n % 31 + 1);
        }

        public static string Occasion(DateTime local)
        {
            int distance = local.DayOfYear - Easter(local.Year).DayOfYear;
            if (distance == 0) return "Sacred Hunt";
            if (distance == -46) return "Vex’s Night";
            if (distance >= -49 && distance <= -47) return "Feast of a Thousand Masks";
            switch (100 * local.Month + local.Day)
            {
                case 101: return "Reawakening of the Core";
                case 105: return "Creator’s Day";
                case 321: return "Dance of the Auroras";
                case 612: return "Festival of Bonds";
                case 624: return "Harvest Festival";
                case 907: return "Nytherra’s Liberation";
                case 1031: return "Night of Masks";
                case 1102: return "Night of Souls";
                case 1225: return "Festival of the Creator";
                default: return "";
            }
        }

        public static string Greeting(string id, int opens, int closes, DateTime local, NpcMemory memory)
        {
            string holiday = Occasion(local);
            bool night = local.Hour >= 19 || local.Hour < 6;
            bool ash = holiday == "Vex’s Night";
            bool souls = holiday == "Night of Souls";
            bool freedom = holiday == "Nytherra’s Liberation";
            // Both spirits keep their silence even on feast days.
            if (id == "less")
                return ash || souls ? "The acolyte opens his hands. The marks are gone." : "His fingertips brush the ashes.";
            if (id == "iss")
                return night || ash || souls ? "The young man smiles through the mist." : "He waves from the bottom step.";

            if (id == "silens") return "For a moment you can hear the blood moving in your ears.";
            if (id == "vesper") return "A voice comes from the folds of the hood.";
            if (id == "chronus")
            {
                if (memory?.Has("chronus_kept")==true) return "He looks up, startled.";
                if (memory?.Has("chronus_cost")==true) return "A stack of tickets curls in the steam from the kettle.";
                return memory?.Has("chronus_grain")==true ? "I wondered which of us would get here first." : "The old man pours the tea before you knock.";
            }
            if (id == "bor" && memory?.Has("bor_bell")==true) return "Hear that? Your bell. I know it from three streets away.";
            if (ash && id == "kleen") return "Tonight even my shadow speaks in someone else’s voice.";
            if (ash && id == "mara") return "If you see ash in the water, don’t drink it. Come find me.";
            if (ash && id == "pip") return "A shot of Bottled Night? It pours black today, even without the berries.";
            if (souls && id == "mara") return "I left flowers today for the people I couldn’t save.";
            if (freedom && id == "king") return "Only a rightful reign can last.";
            if (freedom && id == "bor") return "Today my hammer keeps time with the Great March!";
            if (freedom && id == "vela") return "I still have the list of cities that marched for the South.";
            if (holiday == "Feast of a Thousand Masks" && id == "dusk") return "It’s the one day I look like everyone else.";
            if (holiday == "Festival of Bonds" && id == "pip") return "Does Mara like flowers? I’m doing a little botanical research.";
            if (holiday == "Creator’s Day" && id == "sera") return "Years ago today, I heard that voice in meditation.";

            int trust = memory?.Trust(id) ?? 0;
            int visits = memory?.Visits(id) ?? 0;
            if (visits > 1)
            {
                if (id == "sera" && memory.Has("sera_alarm")) return "For a moment I thought you were the Royal Guard.";
                if (id == "sera" && memory.Has("sera_song")) return "Those three notes… I can still read them on my cuff.";
                if (id == "sera" && memory.Has("sera_secret")) return "You’ve kept my secret, and I never even gave you the name.";
                if (id == "pip" && memory.Has("pip_sorry")) return "He shifts his diary to make room for your glass.";
                if (id == "pip" && memory.Has("pip_peek")) return "I keep my journal under lock and key now.";
                if (id == "pip" && memory.Has("pip_private")) return "I put my mug over the dedication. Just in case.";
                if (id == "mara" && memory.Has("mara_volunteer")) return "Remember which note turns the medicine blue?";
                if (id == "mara" && memory.Has("mara_pay")) return "Mara hands you a clean apron.";
                if (id == "mara" && memory.Has("mara_open")) return "That shelf’s been emptied twice today already!";
                if (id == "tess" && memory.Has("tess_love")) return "I found ink that won’t run in the rain. Now I just need the nerve.";
                if (id == "bol" && memory.Has("bol_amends")) return "He lets you turn the page.";
                if (id == "miner" && memory.Has("orra_paid")) return "Orra tests the edge of an old pick.";
                if (id == "miner" && memory.Has("orra_fund")) return "Thirteen lamps hang cold on the wall.";
                if (id == "clerk" && memory.Has("watch_account")) return "A second page now hangs from a bit of red thread.";
                if (id == "fish" && memory.Has("watch_fish")) return "Nell wrings the last of the salt water from her sleeve.";
                if (id == "fish" && memory.Has("watch_voice")) return "There’s a loop of silver wire on the table.";
                if (id == "fish" && memory.Has("watch_chest")) return "Nell kneels by the chest.";
            }
            string trade = id switch {
                "miner" => trust>0?"I saved you the hook next to mine.":"A lamp ticks against a brass buckle.",
                "alch" => trust>0?"I let the last drop dry. Look what it left behind.":"A blue stain creeps across the counter.",
                "clerk" => trust>0?"I keep your papers under the blotter. Safer there.":"Three inkpots, carefully labeled. One holds a daisy.",
                "press" => trust>0?"You get the first copy. Mind your cuffs.":"Someone’s crossed out the headline three times.",
                "crier" => trust>0?"Take the dry one. It’s yours.":"Kit pins the handbills down with one elbow.",
                "wood" => trust>0?"The good bench is free. Sit.":"Fen shakes sawdust out of his sleeves.",
                "carp" => trust>0?"I still owe you a ride.":"A ribbon of pine curls off the plane.",
                "guide" => trust>0?"There’s one turn I leave off the printed route. I’ll show you.":"Lio turns the map right side up.",
                "fish" => trust>0?"Tide’s coming in. Roll up those trousers.":"A silver scale glints on Nell’s cheek.",
                "farm" => trust>0?"Come inside. I’ve left the mud on mine too.":"Ivo brushes dirt off a blue ribbon.",
                "cook" => trust>0?"I hoped you’d turn up before the bread went cold.":"Bea offers a wooden spoon, handle first.",
                _ => ""
            };
            if(trade!="" && trust>=0)return trade;
            if (trust < 0)
            {
                switch (id)
                {
                    case "bol": return "Bolin keeps one hand on his notebook.";
                    case "dusk": return "He leaves the door wide open.";
                    case "vela": return "The clerk stays. Let’s hear it.";
                    case "king": return "The guard stops you at the foot of the stairs.";
                    case "cain": return "Cain counts the pages before he looks up.";
                    case "sorel": return "He moves his chair between you and the hearth.";
                    default: return "Go ahead. I’m listening.";
                }
            }
            if (!IsOpen(opens, closes, local))
            {
                switch (id)
                {
                    case "pip": return "Even the foam’s gone to bed. Pull up a chair anyway.";
                    case "bor": return "The forge is cold. I can hear you now.";
                    case "van": return "I’ve put the tools away. What would you like to know?";
                    case "mara": return "I’ve closed up for the day. Are you in pain?";
                    case "tess": return "Till’s closed. Gossip’s on the house.";
                    default: return "I’m done for the day, but I’ve got a minute.";
                }
            }

            if (trust > 0)
            {
                switch (id)
                {
                    case "sera": return "Laundry day. Not this cuff, though. You’re on it.";
                    case "mara": return "You know where the bandages are. Have you eaten? Don’t lie.";
                    case "pip": return "You’re back! I wrote something. The mop’s on fire, but read it first.";
                    case "tess": return "Put those coins away. Did Seravin say my name today?";
                    case "bol": return "Careful, wet ink! I just moved you up from pencil.";
                    case "dusk": return "Good timing. How do you return a deposit and not get stabbed?";
                    case "kleen": return "If you hear two answers, help me choose.";
                    case "bor": return "Shut the door. Arm’s jammed again. Third rune. Gently.";
                    case "van": return "Can you feel the pulse of the wood? Try again.";
                    case "king": return "I’ve dismissed my guards. We can speak freely.";
                    case "vela": return "Shut the door. You need to hear this.";
                    case "cain": return "I have a proposal the court hasn’t seen yet.";
                    case "lyra": return "Don’t stop me, just take the low part. I’m tired of solos.";
                    case "ayl": return "I left signs along the trail. Did you see them?";
                    case "sorel": return "There’s one question I can only ask you.";
                }
            }
            if (visits > 1)
            {
                switch (id)
                {
                    case "sera": return "He checks his cuff before waving you over.";
                    case "mara": return "Mind the bandages. I’ve just boiled them.";
                    case "pip": return "Same stool? I’ve found the missing leg.";
                    case "tess": return "Come in. You can pretend to look at the spices.";
                    case "bol": return "Oh, good. I did spell it right.";
                    case "dusk": return "This time he’s saved you a chair.";
                    case "kleen": return "He offers his right hand.";
                    case "bor": return "You again. Good. Both sleeves up this time.";
                    case "van": return "Vandrel lays his quill aside.";
                    case "king": return "The king beckons you past the guard.";
                    case "vela": return "She sharpens a fresh quill.";
                    case "cain": return "He turns the hourglass over.";
                    case "lyra": return "Lyra treads water in the shallows.";
                    case "ayl": return "Watch your footing. The path’s worn thin.";
                    case "sorel": return "A charred scrap flutters past his shoulder.";
                }
            }
            switch (id)
            {
                case "sera": return night ? "That dark arch looks bigger at night." : "I had your name down here somewhere. I’ve run out of cuff.";
                case "mara": return "If you’re bleeding, sit. If not, grab the other end of this cot.";
                case "pip": return "Welcome! The floor’s wet, the stool’s broken, and that’s not a poem.";
                case "tess": return "Rumors are two coins. Walking in on one is five.";
                case "bol": return "Halt! How do you spell your name? Just in case you’re nice.";
                case "dusk": return "You’re in my light. I’m rereading a contract. Again.";
                case "kleen": return "Kleen. That’s what I’d like you to call me today.";
                case "bor": return "Hold this. Higher. Good. Now, who are you?";
                case "van": return "Show me your hands. Do you favor the quill or the chisel?";
                case "king": return "Come closer. It’s hard to hear my people from up here.";
                case "vela": return "Choose your words carefully. They’ll go on the record.";
                case "cain": return "What’s a minute of your time worth?";
                case "lyra": return night ? "Listen to the moon pulling at the sea." : "Your bubbles ruined my high note. That one might’ve answered.";
                case "ayl": return "The wind has turned. Stay close.";
                case "sorel": return "May the Creator’s light guide your words.";
                default: return night ? "Good evening." : local.Hour < 12 ? "Good morning." : "Good afternoon.";
            }
        }
    }
}
