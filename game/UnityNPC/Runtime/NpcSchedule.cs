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
                if (id == "pip" && memory.Has("pip_peek")) return "I keep my journal under lock and key now.";
                if (id == "pip" && memory.Has("pip_private")) return "I put my mug over the dedication. Just in case.";
                if (id == "mara" && memory.Has("mara_volunteer")) return "Remember which note turns the medicine blue?";
                if (id == "mara" && memory.Has("mara_open")) return "That shelf’s been emptied twice today already!";
                if (id == "tess" && memory.Has("tess_love")) return "I found ink that won’t run in the rain. Now I just need the nerve.";
            }
            if (trust < 0) return id == "bol" ? "I’ve put the notebook away. Go ahead." : "I remember what happened. What do you want?";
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
                    case "sera": return "I forgot what I was going to say. I knew your footsteps, though.";
                    case "mara": return "Oh, thank goodness. I need someone I can trust.";
                    case "pip": return "Here’s your glass. I washed it twice, just to be safe.";
                    case "tess": return "You get to hear it before I put a price on it.";
                    case "bol": return "I saved a whole page for you!";
                    case "dusk": return "You can relax. I’ve already checked behind us.";
                    case "kleen": return "If you hear two answers, help me choose.";
                    case "bor": return "Come here. Tell me how you think this joint fits.";
                    case "van": return "Can you feel the pulse of the wood? Try again.";
                    case "king": return "I’ve dismissed my guards. We can speak freely.";
                    case "vela": return "Shut the door. You need to hear this.";
                    case "cain": return "I have a proposal the court hasn’t seen yet.";
                    case "lyra": return "I saved a verse for your return.";
                    case "ayl": return "I left signs along the trail. Did you see them?";
                    case "sorel": return "There’s one question I can only ask you.";
                }
            }
            if (visits > 1) return night ? "Back at this hour? Is something wrong?" : "Good to see you again. Where were we?";
            switch (id)
            {
                case "sera": return night ? "That dark arch looks bigger at night." : "Come closer. My eyes aren’t what they used to be.";
                case "mara": return "Mind your step. The herbs are still drying.";
                case "pip": return "If you hear a bang, that’s part of the recipe.";
                case "tess": return "What have you brought to trade?";
                case "bol": return "Your name and purpose here, please!";
                case "dusk": return "You came alone? Good.";
                case "kleen": return "Kleen. That’s what I’d like you to call me today.";
                case "bor": return "Watch the sparks, traveler.";
                case "van": return "Show me your hands. Do you favor the quill or the chisel?";
                case "king": return "Come closer. It’s hard to hear my people from up here.";
                case "vela": return "Choose your words carefully. They’ll go on the record.";
                case "cain": return "What’s a minute of your time worth?";
                case "lyra": return night ? "Listen to the moon pulling at the sea." : "Did the tide bring you here?";
                case "ayl": return "The wind has turned. Stay close.";
                case "sorel": return "May the Creator’s light guide your words.";
                default: return night ? "Good evening." : local.Hour < 12 ? "Good morning." : "Good afternoon.";
            }
        }
    }
}
