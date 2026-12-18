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
                    if (memory.Has("ayl_storm") && !memory.Has("lyra_calm")) return "Three sails? Tell me which side of the reef.";
                    if (memory.Has("ayl_safe")) return "Three little lights in the harbor. I can rest my voice.";
                    if (memory.Has("bor_bell")) return "Your bell made a hundred fish turn at once. Want to know how far down?";
                    if (memory.Has("tess_wire") && !memory.Has("lyra_note")) return "Tessaly’s box picked up a tune? Sing me the first bit.";
                    break;
                case "mara":
                    if (memory.Has("watch_bunk")) return "Your bunk’s done three trips already. Let me show you.";
                    if (memory.Has("watch_ramp")) return "Keep the steps clear. He’s coming down on his own!";
                    if (memory.Has("watch_wheels")) return "That’s the third cot past the bakery this morning.";
                    if (memory.Has("watch_floor")) return "I need a tall shoulder at this end of the stretcher.";
                    if (memory.Has("mara_volunteer")) return "I’ve got the pot on. You can sing the hard bit this time.";
                    if (memory.Has("mara_pay")) return "I put a line in the budget for your wages. In ink.";
                    if (memory.Has("mara_open")) return "He can reach the jars now. Both feet on the ground.";
                    if (memory.Has("bor_rack")) return "Is that my rack? Let me run a thumb along those corners.";
                    if (memory.Has("pip_jars") && !memory.Has("mara_order")) return "Did Pip save me any clear ones?";
                    break;
                case "pip":
                    if (memory.Has("pip_peek") && !memory.Has("pip_sorry")) return "You can have a drink. The book stays shut.";
                    if (memory.Has("mara_open") && !memory.Has("pip_toast")) return "I’ve got two clean mugs and a toast for Mara. You in?";
                    if (memory.Has("pip_sorry")) return "How high did you say that cork went? I’ll need a ladder.";
                    if (!memory.Has("pip_jars")) return "Anybody want a crate of perfectly good empty jars?";
                    break;
                case "sera":
                    if (memory.Has("lyra_note") && !memory.Has("sera_song")) return "Wait. Those three notes. Let me find my pen.";
                    if (memory.Has("sera_song")) return "Mi, sol, mi… Now give me a moment to get my breath.";
                    if (!memory.Has("sera_call")) return "Would you lend me your eyes a moment? Stand here by the arch.";
                    break;
                case "tess":
                    if (memory.Has("press_hagno_call")) return "Another letter for Wren. Same handwriting as the last one.";
                    if (memory.Has("sera_song") && !memory.Has("tess_love")) return "Did he whistle back?";
                    if (memory.Has("sera_call") && !memory.Has("tess_wire")) return "You’ve seen Seravin. Did he say who the second ticket was for?";
                    break;
                case "bol":
                    if (memory.Has("bol_reply")) return "Found a beetle between the pages. Alive, too!";
                    if (memory.Has("dusk_brother")) return "Did he say he’d take it?";
                    if (!memory.Has("bol_push")) return "Ink on my nose? Other side? Thanks.";
                    break;
                case "dusk":
                    if (memory.Has("dusk_expose")) break;
                    if (memory.Has("bol_reply")) return "I’ve got room for one more letter before I go.";
                    if (memory.Has("bol_wait") || memory.Has("bol_amends")) return "Still riding that road. Why?";
                    break;
                case "kleen":
                    if (memory.Has("kleen_ashes") && memory.Has("kleen_price")) return "I can keep my hands still. Stay a moment.";
                    if (memory.Has("less_ashes") || memory.Has("iss_peace")) return "I know that dust on your boots. You’ve seen the hall.";
                    break;
                case "van":
                    if (memory.Has("van_answer")) return "If a word can hold an edge, what could a page do?";
                    if (memory.Has("bor_hilt")) return "Bring that hilt here. I want you to feel the grain.";
                    if (!memory.Has("van_trial")) return "Let me see how you hold an imaginary sword.";
                    break;
                case "king":
                    if (memory.Has("vela_archive")) return "They’ve set part of it to music already.";
                    if (memory.Has("cain_ledger") && !memory.Has("king_quiet")) return "My steward says you’ve come a long way. Come closer.";
                    break;
                case "vela":
                    if (memory.Has("vela_archive")) return "Twenty copies. I’ve run out of paper.";
                    if (memory.Has("king_record")) return "Mind the seal. I want to see it whole.";
                    if (memory.Has("king_quiet") && !memory.Has("vela_quiet")) return "Bring the accounts in here. Close the door behind you.";
                    if (memory.Has("sorel_burn")) return "The clerk at the window would like a word.";
                    break;
                case "cain":
                    if (memory.Has("sorel_receipt") && !memory.Has("cain_ledger")) return "That mark on your sleeve. Have you been near a fire?";
                    break;
                case "ayl":
                    if (memory.Has("ayl_safe")) return "You’ll come to supper, won’t you?";
                    if (memory.Has("lyra_calm")) return "The rain’s thinning. Help me count the sails.";
                    if (!memory.Has("ayl_storm")) return "When did you last hear a gull on this stretch of coast?";
                    break;
                case "sorel":
                    if (memory.Has("sorel_burn")) return "I wish I knew how much one could see through that window.";
                    if (!memory.Has("sorel_receipt")) return "Quick, stamp that out before it reaches the curtain.";
                    break;
                case "miner":
                    if (memory.Has("orra_paid")) return "I’ve forgotten how heavy a pick can be.";
                    if (memory.Has("orra_fund")) return "The lamps stay here till the last envelope’s full.";
                    if (memory.Has("kit_streets") || memory.Has("kit_doors")) return "I’ve got news. Could you stay a minute?";
                    if (!memory.Has("orra_slate")) return "Count these hooks for me. I keep getting thirteen.";
                    break;
                case "alch":
                    if (memory.Has("saff_wash")) return "Edric taught me that trick. Ask him how he learned it.";
                    if (memory.Has("orra_slate")) return "Keep that slate dry. A single drop could spoil the mark.";
                    return "A drop on each cuff turns the whole wash blue. Ask me how I know.";
                case "clerk":
                    if (memory.Has("watch_account")) return "The goose has come back. As if we weren’t short of seats.";
                    if (TideWatch.Done(memory)) return "I’m five signatures short. Did you bring the names?";
                    if (TideWatch.Bunk(memory)) return "I’ve kept the top bunk free. The one by the window.";
                    if (memory.Has("saff_wash") && !memory.Has("edric_roll")) return "Bring that slate inside. I’ll pull the lamp contracts.";
                    if (!TideWatch.Signed(memory)) return "Hands for the tide watch! Come in and hear the rates.";
                    break;
                case "press":
                    if (memory.Has("orra_fund")) return "I’m keeping a column open till that last wage comes in.";
                    if (memory.Has("orra_paid")) return "New edition. Orra asked us to print the price she paid.";
                    if (memory.Has("edric_roll") && !(memory.Has("press_named") || memory.Has("press_shield")))
                        return "I have both records. I still need to decide whose name goes in.";
                    if (!memory.Has("orra_slate")) return "I need a second set of eyes at the mine.";
                    break;
                case "crier":
                    if (memory.Has("kit_doors")) return "Twelve pairs of boots behind us. Some quiet round.";
                    if (memory.Has("kit_streets")) return "That echo off his window. ‘Thirteen! Thirteen!’";
                    if (memory.Has("press_named")) return "Stand by the paymaster’s window. We’ll read it together.";
                    if (memory.Has("press_shield")) return "Soft shoes, please. We’ve got thirteen houses to visit.";
                    return "Weather on the back. Lunch on the next sheet.";
                case "wood":
                    if (memory.Has("fen_share")) return "Last Thursday I went for a walk. Empty-handed!";
                    if (memory.Has("bea_supper")) return "Is that bowl for me?";
                    if (!memory.Has("fen_board")) return "Take the kettle off before we tip the cart. Trust me.";
                    break;
                case "carp":
                    if (TideWatch.Available(memory, 2)) return "Two jobs. Enough boards for one. Come count them with me.";
                    if (memory.Has("fen_board") && !memory.Has("tamsin_cart")) return "Set that ash down here. I’ve got the rim off.";
                    if (memory.Has("watch_wheels")) return "Hear that squeak? Leave it. Folks know when to step aside.";
                    if (memory.Has("watch_bunk")) return "I saved you the headboard. Want to see?";
                    return "Mind your step. The shavings go halfway up my boots.";
                case "guide":
                    if (TideWatch.CanPitch(memory)) return "Need a dry spot for your tent? Follow the shells.";
                    if (memory.Has("tamsin_cart") && !memory.Has("lio_lane")) return "I’ve got a shorter route for that cart of yours.";
                    if (!TideWatch.Signed(memory) && !TideWatch.Done(memory)) return "Seven bronze a call if you don’t mind sleeping under canvas.";
                    break;
                case "fish":
                    if (TideWatch.Available(memory, 1)) return "Grab an oar. We’ve got time for one more trip.";
                    if (memory.Has("lio_lane") && !memory.Has("nell_catch")) return "I know that cart. Give us a hand with the basket.";
                    if (memory.Has("watch_voice")) return "My boy’s taken to leaving his shoes by the door.";
                    if (memory.Has("watch_chest")) return "Six of them calling at once. Listen.";
                    if (memory.Has("watch_fish")) break;
                    return "See that little fellow? Straight through the mesh. Clever lad.";
                case "farm":
                    if (memory.Has("bea_supper")) return "I think that ladle wears the ribbon better than I do.";
                    if (memory.Has("nell_catch") && !memory.Has("ivo_roots")) return "For Bea’s kettle? You’ll want the whole row.";
                    return "Rabbits got here before the judges again.";
                case "cook":
                    if (TideWatch.Available(memory, 3)) return "I’ve counted twice. Five pairs of wet boots too many.";
                    if (TideWatch.Supper(memory)) return "Still got your ticket? There’s room beside me.";
                    if (memory.Has("ivo_roots") && !memory.Has("bea_supper")) return "Keep the fish back. Those go in last.";
                    if (memory.Has("watch_split")) return "Fetch the small bowls. We’ve got company.";
                    return "If you’ve come to tell me it needs salt, bring a brush.";
                case "chronus":
                    if (memory.Has("chronus_help")) return "One trunk left. I believe it’s mine.";
                    if (memory.Has("vesper_sale")) return "Would you help with these trunks?";
                    if (memory.Has("chronus_kept")) return "I had to guess how many cups to set out.";
                    if (!memory.Has("chronus_grain")) return "This grain of sand is going the wrong way.";
                    break;
                case "vesper":
                    if (memory.Has("vesper_sale")) return "All sales final. Even tomorrow’s.";
                    if (memory.Has("silens_trade")) return "The last hook is yours. What shall we hang there?";
                    break;
            }
            return "";
        }
    }
}
