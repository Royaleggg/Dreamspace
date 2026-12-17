using System;
using System.Collections.Generic;

namespace Dreamspace.Npcs
{
    // One instance per visitor. Listening never creates a conversation or changes a save.
    public sealed class NpcRemarks
    {
        readonly HashSet<string> heard = new HashSet<string>();
        string focus, line = "";
        float since, until, next;
        bool offered;

        // Keep the cooldown across interruptions, including opening a menu or changing guests.
        public void Clear()
        {
            focus = null;
            line = "";
            offered = false;
        }

        // Sample on the interaction scan. Pass an empty ID when mutual attention breaks.
        public string Observe(string id, NpcMemory memory, DateTime local, float seconds)
        {
            if (string.IsNullOrEmpty(id) || memory == null)
            {
                Clear();
                return "";
            }
            if (id != focus)
            {
                Clear();
                focus = id;
                since = seconds;
            }
            if (offered) return seconds < until ? line : "";
            if (seconds - since < 1.1f || seconds < next) return "";
            offered = true;
            string candidate = Choose(id, memory, local);
            if (candidate.Length == 0 || !heard.Add(candidate)) return "";
            line = candidate;
            until = seconds + 5f;
            next = seconds + 9f;
            return line;
        }

        static string Choose(string id, NpcMemory memory, DateTime local)
        {
            switch (id)
            {
                case "bor":
                    if (memory.Has("bor_bell")) return "There’s the one who put three gulls in the air with a flick of the wrist!";
                    if (memory.Has("mara_order") && !memory.Has("bor_rack")) return "For Mara’s window, is it? Show me how high that lad can reach.";
                    return NpcRoster.Find(id).OpenAt(local)
                        ? "Got a steady hand? I need one for the silver wire."
                        : "Quiet now, isn’t it? Best time to tune a bell.";
                case "lyra":
                    if (memory.Has("bor_bell")) return "Your bell made a hundred fish turn at once. Want to know how far down?";
                    if (memory.Has("tess_wire") && !memory.Has("lyra_note")) return "Tessaly’s box picked up a tune? Sing me the first bit.";
                    break;
                case "mara":
                    if (memory.Has("mara_volunteer")) return "I’ve got the pot on. You can sing the hard bit this time.";
                    if (memory.Has("mara_pay")) return "I put a line in the budget for your wages. In ink.";
                    if (memory.Has("mara_open")) return "He can reach the jars now. Both feet on the ground.";
                    if (memory.Has("bor_rack")) return "Is that my rack? Let me run a thumb along those corners.";
                    if (memory.Has("pip_jars") && !memory.Has("mara_order")) return "Did Pip save me any clear ones?";
                    break;
                case "pip":
                    if (memory.Has("pip_peek") && !memory.Has("pip_sorry")) return "You can have a drink. The book stays shut.";
                    if (memory.Has("mara_open") && !memory.Has("pip_toast")) return "I’ve got two clean mugs and a toast for Mara. You in?";
                    break;
                case "sera":
                    if (memory.Has("lyra_note") && !memory.Has("sera_song")) return "Wait. Those three notes. Let me find my pen.";
                    if (!memory.Has("sera_call")) return "Would you lend me your eyes a moment? Stand here by the arch.";
                    break;
                case "tess":
                    if (memory.Has("sera_call") && !memory.Has("tess_wire")) return "You’ve seen Seravin. Did he say who the second ticket was for?";
                    break;
            }
            return "";
        }
    }
}
