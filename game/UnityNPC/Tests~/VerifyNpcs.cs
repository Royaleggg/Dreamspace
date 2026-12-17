using System;
using System.Collections.Generic;
using Dreamspace.Npcs;
using UnityEngine;

// Run VerifyNpcs.Run() from an Editor script. These checks load no scenes and write no saves.
public static class VerifyNpcs
{
    static readonly DateTime Noon = new DateTime(2026, 12, 16, 12, 0, 0);

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("NPCs / " + message);
    }

    static NpcDialogue Talk(NpcMemory memory, string id)
    {
        return new NpcDialogue(id, "  Iris  ", memory, Noon);
    }

    static NpcChoice Option(NpcDialogue d, string next)
    {
        foreach (var c in d.Options) if (c.Next == next) return c;
        return null;
    }

    static NpcChoice Step(NpcDialogue d, string next)
    {
        string transition = d.Speaker.Id + "/" + d.Current.Id + " -> " + next;
        var choice = Option(d, next);
        Check(choice != null && d.Choose(choice), "Missing option " + transition);
        Check(next == "" ? d.Ended : !d.Ended && d.Current.Id == next, "Destination " + transition);
        if (choice.Once != "") Check(d.Memory.Has(choice.Once), "Flag " + transition);
        if (choice.HeardBy != "")
            Check(d.Memory.LatestRumor(choice.HeardBy) == choice.Rumor, "Rumor " + transition);
        if (choice.News != "")
            Check(d.News == choice.News && d.Memory.LatestRumor("chronicle") == choice.News, "Chronicle " + transition);
        return choice;
    }

    static NpcDialogue Path(NpcMemory memory, string id, params string[] steps)
    {
        var d = Talk(memory, id);
        foreach (var next in steps) Step(d, next);
        return d;
    }

    static string ValidateGraph()
    {
        var expected = new HashSet<string>((
            "sera mara pip tess bol dusk kleen bor van king vela cain less iss lyra ayl sorel " +
            "miner wood fish farm alch carp guide cook crier clerk press chronus silens vesper"
        ).Split(' '));
        var flags = new HashSet<string>();
        var required = new HashSet<string>();
        int nodes = 0, choices = 0;
        foreach (var npc in NpcRoster.All)
        {
            Check(expected.Remove(npc.Id), "Duplicate or unexpected ID " + npc.Id);
            Check(npc.Nodes.Count > 0 && npc.Nodes[0].Id == "start", "Start " + npc.Id);
            var first = Talk(new NpcMemory(), npc.Id);
            Check(first.Options.Count > 0 && first.Greeting.Length > 0, "Greeting " + npc.Id);
            var ids = new HashSet<string>();
            foreach (var node in npc.Nodes)
                Check(ids.Add(node.Id) && !string.IsNullOrWhiteSpace(node.Id), "Duplicate node " + npc.Id);
            var queue = new Queue<string>();
            var seen = new HashSet<string>();
            queue.Enqueue("start");
            while (queue.Count > 0)
            {
                var key = queue.Dequeue();
                if (!seen.Add(key)) continue;
                nodes++;
                var node = npc.Node(key);
                string context = npc.Id + "/" + key;
                Check(!string.IsNullOrWhiteSpace(node.Text), "Empty dialogue " + context);
                bool exit = false;
                foreach (var c in node.Choices)
                {
                    choices++;
                    Check(!string.IsNullOrWhiteSpace(c.Text), "Empty option " + context);
                    if (c.Next != "")
                    {
                        Check(ids.Contains(c.Next), "Invalid destination " + context + " -> " + c.Next);
                        queue.Enqueue(c.Next);
                    }
                    else if (c.Once == "" && c.Requires == "" && c.MinTrust == -100) exit = true;

                    if (c.Once.Length > 0) Check(flags.Add(c.Once), "Duplicate flag " + c.Once);
                    Check((c.HeardBy == "") == (c.Rumor == ""), "Incomplete rumor " + context);
                    if (c.HeardBy != "") Check(NpcRoster.Find(c.HeardBy).Id == c.HeardBy, "Rumor recipient " + context);
                    Check(c.MinTrust >= -100 && c.MinTrust <= 100, "Trust " + context);

                    var probe = new NpcMemory();
                    probe.AdjustTrust(npc.Id, c.MinTrust);
                    if (c.Requires.Length > 0)
                    {
                        string flag = c.Requires.TrimStart('!');
                        required.Add(flag);
                        if (c.Requires[0] != '!')
                        {
                            Check(!c.Available(npc.Id, probe), "Ignored prerequisite " + context);
                            probe.Grant(flag);
                        }
                    }
                    Check(c.Available(npc.Id, probe), "Blocked option " + context);
                    if (c.MinTrust > -100)
                    {
                        probe.AdjustTrust(npc.Id, -1);
                        Check(!c.Available(npc.Id, probe), "Insufficient trust " + context);
                        probe.AdjustTrust(npc.Id, 1);
                    }
                    if (c.Requires.StartsWith("!"))
                    {
                        probe.Grant(c.Requires.Substring(1));
                        Check(!c.Available(npc.Id, probe), "Conflicting route " + context);
                    }
                    if (c.Once != "")
                    {
                        probe.Grant(c.Once);
                        Check(!c.Available(npc.Id, probe), "Repeated choice " + context);
                    }
                }
                Check(exit, "Missing unconditional exit " + context);
            }
            Check(ids.SetEquals(seen), "Unreachable node " + npc.Id);
        }
        Check(expected.Count == 0, "Incomplete roster");
        foreach (string flag in required) Check(flags.Contains(flag), "Missing source for " + flag);
        return NpcRoster.All.Count + " NPCs, " + nodes + " nodes, " + choices + " choices, " + flags.Count + " decisions";
    }

    static void CheckReplay()
    {
        var memory = new NpcMemory();
        var d = Talk(memory, "sera");
        Check(d.Line.Contains("Iris") && !d.Line.Contains("{name}"), "Visitor name in dialogue");
        var unnamed = new NpcDialogue("sera", "   ", new NpcMemory(), Noon);
        Check(unnamed.Line.Contains("traveler"), "Default visitor name");
        int events = 0;
        d.Answered += c => events++;
        Check(!d.Choose(null) && !d.Choose(new NpcChoice("Forged", "", once: "forged", trust: 99)), "Forged choice");
        var core = Step(d, "core");
        var rival = Option(d, "alarm");
        Step(d, "proof");
        var exit = Step(d, "");
        Check(d.Options.Count == 0 && !d.Choose(exit), "Closed dialogue");
        Check(events == 3 && memory.History("sera").Count == 3 && memory.Trust("sera") == 22, "Repeated side effects");
        Check(!memory.Has("forged") && !memory.Has("sera_alarm") && memory.Trust("tess") == 0, "State leaked");
        var again = Talk(memory, "sera");
        Check(Option(again, "sleeve") != null && !again.Choose(core), "Stale option");
        Step(again, "core");
        Check(!again.Choose(rival) && Option(again, "alarm") == null, "Conflicting option still available");
        var waiting = Talk(memory, "pip");
        var first = Option(waiting, "jars");
        Path(memory, "pip", "jars");
        string before = JsonUtility.ToJson(memory);
        Check(first != null && !waiting.Choose(first) && before == JsonUtility.ToJson(memory), "Expired choice");
    }

    static void CheckCourt()
    {
        var lost = new NpcMemory();
        Path(lost, "sorel", "fire", "burn", "");
        Check(!lost.Has("sorel_receipt") && Option(Talk(lost, "cain"), "ledger") == null, "Burned receipt");
        Check(Option(Path(lost, "sorel", "fire"), "receipt") == null, "Recovered a destroyed receipt");
        var reaction = Path(lost, "vela", "loss");
        foreach (var c in reaction.Options)
            if (c.Once == "vela_loss") { Check(reaction.Choose(c), "Vela’s reply"); break; }
        Check(lost.Trust("vela") == -15 && lost.Trust("sorel") == 15, "Complicity");

        foreach (bool publish in new[] { true, false })
        {
            var m = new NpcMemory();
            Check(Option(Talk(m, "king"), "pact") == null, "Premature audience");
            Path(m, "sorel", "fire", "receipt", "");
            Check(Option(Path(m, "sorel", "fire"), "burn") == null, "Burned a recovered receipt");
            Path(m, "cain", "ledger", "");
            Path(m, "king", "pact", publish ? "public" : "private", "");
            var closed = Path(m, "king", "pact");
            Check(Option(closed, "public") == null && Option(closed, "private") == null, "Repeated pact");
            Path(m, "vela", publish ? "archive" : "quiet", "");
            Check(m.Has("king_record") == publish && m.Has("king_quiet") != publish, "King’s route");
            Check(m.Trust("king") == (publish ? -15 : 15), "King’s trust");
            Check((m.LatestRumor("chronicle") != "") == publish, "Confidentiality of the transcript");
            Check((Option(Talk(m, "king"), "record") != null) == publish, "Audience after the decision");
        }
    }

    static void CheckVillage()
    {
        var m = new NpcMemory();
        Check(Option(Talk(m, "mara"), "open") == null, "Shelf opened too early");
        Path(m, "pip", "jars", "");
        Check(m.LatestRumor("mara") != "" && m.LatestRumor("bor") == "", "Pip’s message");
        Path(m, "mara", "horne", "");
        Path(m, "bor", "rack", "");
        Path(m, "mara", "open", "recipe", "tune", "");
        Path(m, "pip", "toast", "");
        Check(m.Trust("mara") == 40 && !m.Has("mara_pay") && m.Has("mara_volunteer"), "Recipe");
        Path(m, "sera", "core", "stones", "");
        Path(m, "tess", "wire", "notes", "");
        Path(m, "lyra", "note", "");
        Path(m, "sera", "song", "");
        Path(m, "tess", "love", "");
        Path(m, "bol", "letter", "wait", "");
        Path(m, "dusk", "brother", "");
        Path(m, "bol", "reply", "");
        Path(m, "van", "trial", "");
        Path(m, "bor", "hilt", "");
        Path(m, "van", "answer", "book", "");
        Path(m, "van", "order", "");
        Path(m, "ayl", "storm", "");
        Path(m, "lyra", "wind", "");
        Path(m, "ayl", "safe", "");

        var saved = JsonUtility.FromJson<NpcMemory>(JsonUtility.ToJson(m));
        saved.Normalize();
        Check(saved.Has("mara_open") && saved.Visits("mara") == 3 && saved.Trust("mara") == 40, "Visiting Mara again");
        Check(saved.LatestRumor("mara") == m.LatestRumor("mara"), "Saved rumor");
        Check(saved.History("mara").Count == m.History("mara").Count && saved.History("mara")[0] == m.History("mara")[0], "Saved memory");
        Check(Option(Talk(saved, "mara"), "open") == null, "Repeated reward after reloading");
        Path(saved, "mara", "donors", "recipe", "");
    }

    static void CheckCastle()
    {
        var m = new NpcMemory();
        Path(m, "less", "ashes", "circle", "water", "");
        Path(m, "less", "circle", "blessed", "");
        Path(m, "kleen", "transfer", "");
        Check(Option(Talk(m, "kleen"), "hat") == null, "Early revelation");
        Path(m, "iss", "thanks", "peace", "still", "");
        Path(m, "less", "name", "");
        Path(m, "kleen", "price", "");
        Path(m, "kleen", "hat", "witness", "");
        Path(m, "sorel", "noxara", "");
        Check(m.Trust("kleen") == 20 && m.Has("less_water") && m.Has("iss_peace"), "Castle");
    }

    static void CheckChronicle()
    {
        foreach (bool signed in new[] { true, false })
        {
            var m = new NpcMemory();
            Check(Option(Talk(m, "press"), "proof") == null, "Unverified story offered for publication");
            Path(m, "press", "source", "");
            Path(m, "miner", "slate", "mark", "");
            Path(m, "alch", "wash", "stain", "moth", "");
            Path(m, "clerk", "wages", "terms", "");
            Path(m, "press", "proof", signed ? "named" : "shield", "");
            Check(m.Has("press_named") == signed && m.Has("press_shield") != signed, "Chronicle edition");
            var proof = Path(m, "press", "proof");
            Check(Option(proof, "named") == null && Option(proof, "shield") == null, "Second edition allowed");
            Check(Option(Talk(m, "crier"), signed ? "doors" : "streets") == null, "Wrong distribution channel");
            Check(Option(Talk(m, "miner"), signed ? "paid" : "fund") == null, "Outcome before distribution");
            string firstHeadline = m.LatestRumor("chronicle");
            Check(firstHeadline != "" && m.LatestRumor("crier") != "", "Missing edition or delivery order");
            Path(m, "crier", signed ? "streets" : "doors", "");
            Path(m, "miner", signed ? "paid" : "fund", "");
            Check(m.Has("orra_paid") == signed && m.Has("orra_fund") != signed, "Night shift outcome");
            Check(m.Trust("miner") == (signed ? 3 : 20), "Orra’s trust");
            Check(firstHeadline != m.LatestRumor("chronicle"), "Missing follow-up headline");
            Check(Option(Talk(m, "miner"), signed ? "paid" : "fund") == null, "Duplicate follow-up");
        }
    }

    static void CheckHagno()
    {
        foreach (bool publish in new[] { true, false })
        {
            var m = new NpcMemory();
            Check(Option(Talk(m, "tess"), "hagno") == null, "Hagno before the receiver");
            Path(m, "sera", "core", "");
            Path(m, "tess", "wire", "hagno", "voice", "");
            Check(!m.Has("tess_hagno") && Option(Talk(m, "press"), "hagno") == null, "Uncopied fragment");
            Path(m, "tess", "hagno", "voice", "hagno", "voice", "copy", "");
            Check(m.Has("tess_hagno") && m.Trust("tess") == 17, "Copy both voices once");
            Check(Option(Path(m, "tess", "hagno", "voice"), "copy") == null, "Duplicate copy");
            Path(m, "lyra", "note", "");
            Path(m, "sera", "song", "");

            Path(m, "press", "hagno", "roll", "sources", "");
            Check(!m.Has("press_hagno_call") && !m.Has("press_hagno_hold"), "Deferred decision");
            Check(Option(Talk(m, "tess"), "answers") == null && Option(Talk(m, "tess"), "lining") == null,
                "Early response to the fragment");
            m.Tell("chronicle", "Ferry call heard at the cove.");
            string headline = m.LatestRumor("chronicle");
            string rumor = m.LatestRumor("tess");
            Path(m, "press", "hagno", "sources", publish ? "notice" : "sealed", "");
            var saved = JsonUtility.FromJson<NpcMemory>(JsonUtility.ToJson(m));
            saved.Normalize();
            Check(saved.Has("tess_hagno") && saved.Has("press_hagno_call") == publish &&
                saved.Has("press_hagno_hold") != publish, "Hagno decision after reloading");
            Check((saved.LatestRumor("chronicle") != headline) == publish &&
                (saved.LatestRumor("tess") != rumor) == publish, "Hagno confidentiality");
            var again = Path(saved, "press", "hagno", "sources");
            Check(Option(again, "notice") == null && Option(again, "sealed") == null && saved.Trust("press") == 5,
                "Reversing or rewarding the Hagno decision twice");
            var tess = Talk(saved, "tess");
            Check(tess.Options.Count <= 6 && Option(tess, "love") != null &&
                Option(tess, publish ? "lining" : "answers") == null, "Hagno and ferry choices");
            Step(tess, publish ? "answers" : "lining");
            Path(saved, "press", "source", "");
            Check(Option(Talk(saved, "press"), "proof") == null, "Hagno unlocked the mine story");
        }
    }

    static void CheckSupper()
    {
        var m = new NpcMemory();
        Check(Option(Talk(m, "cook"), "supper") == null, "Supper without ingredients");
        Path(m, "wood", "board", "knot", "grain", "");
        Path(m, "carp", "cart", "road", "");
        Path(m, "guide", "lane", "stop", "");
        Path(m, "fish", "catch", "");
        Path(m, "farm", "roots", "");
        Path(m, "cook", "supper", "ribbon", "");
        Path(m, "wood", "share", "");
        Check(m.Has("fen_share") && m.Trust("wood") == 25, "Shared supper");
        Check(Option(Talk(m, "wood"), "share") == null, "Repeated supper reward");
    }

    static void CheckHourglass()
    {
        foreach (bool sell in new[] { true, false })
        {
            var m = new NpcMemory();
            Check(Option(Talk(m, "silens"), "listen") == null, "Missing grain");
            Path(m, "chronus", "grain", "keeper", "");
            Path(m, "silens", "listen", sell ? "trade" : "hush", "");
            var echo = Path(m, "silens", "listen");
            Check(Option(echo, "trade") == null && Option(echo, "hush") == null, "Second grain");
            Check((Option(Talk(m, "vesper"), "auction") != null) == sell, "Auction permission");
            if (sell)
            {
                Check(Option(Talk(m, "chronus"), "cost") == null, "Crowd gathered before sale");
                Path(m, "vesper", "auction", "buyer", "");
                Check(Option(Talk(m, "vesper"), "auction") == null, "Double sale");
                Path(m, "chronus", "cost", "");
                Check(m.Has("chronus_help"), "Help the stranded families");
            }
            else Path(m, "chronus", "kept", "");

            Check(m.Has("chronus_cost") == sell && m.Has("chronus_kept") != sell, "Fate of the bell");
            Check((m.LatestRumor("chronicle") != "") == sell, "Silence breached");
        }
    }

    static void CheckSmith()
    {
        var m = new NpcMemory();
        Check(Option(Talk(m, "lyra"), "chime") == null, "Bell sounded before forging");
        var lesson = Path(m, "bor", "lesson", "cracked", "lesson", "shell", "mute");
        Check(!m.Has("bor_bell") && m.LatestRumor("lyra") == "", "Wrong ingredient order rewarded");
        Step(lesson, "shell");
        Step(lesson, "set");
        Step(lesson, "bell");
        Check(m.Has("bor_bell") && m.Trust("bor") == 15 && m.LatestRumor("lyra") != "", "Ferryman’s Bell");
        Path(m, "bor", "recall", "");
        Path(m, "lyra", "chime", "");
        Check(m.Trust("bor") == 15, "Repeating the recipe changed Borim’s trust");
    }

    static void CheckRemarks()
    {
        var m = new NpcMemory();
        var remarks = new NpcRemarks();
        string Sample(string id, float time) => remarks.Observe(id, m, Noon, time);
        string before = JsonUtility.ToJson(m);
        Check(Sample("bor", 0) == "" && Sample("bor", 1) == "", "Passing by started a remark");
        Check(Sample(null, 1.1f) == "" && Sample("bor", 2) == "", "Gaze interruption");
        string wire = Sample("bor", 3.2f);
        Check(wire.Contains("wire") && Sample("bor", 6) == wire, "Smith at work");
        Check(Sample("bor", 8.3f) == "", "Remark did not expire");
        Check(Sample("sera", 9) == "" && Sample("sera", 11) == "", "Shared cooldown");
        Check(Sample("sera", 13).Contains("arch"), "Missed the arch");
        Check(Sample("bor", 14) == "" && Sample("bor", 25) == "", "Repeated a heard line");
        Check(Sample("lyra", 26) == "" && Sample("lyra", 28) == "", "Lyra heard an unmade bell");
        Check(JsonUtility.ToJson(m) == before, "A passing remark changed a save");

        Path(m, "bor", "lesson", "shell", "set", "bell", "");
        before = JsonUtility.ToJson(m);
        Check(Sample("bor", 30) == "" && Sample("bor", 32).Contains("gulls"), "Smith forgot the bell");
        remarks.Clear();
        Check(Sample("lyra", 34) == "" && Sample("lyra", 36) == "", "Menu reset the cooldown");
        Check(Sample("lyra", 42).Contains("fish"), "Lyra missed the bell");
        Check(JsonUtility.ToJson(m) == before, "Remembering the bell changed progress");
        m.Grant("mara_open");
        m.Grant("mara_pay");
        Check(Sample("mara", 54) == "" && Sample("mara", 56).Contains("wages"), "Mara forgot the paid shift");
        Check(Sample("less", 70) == "" && Sample("less", 72) == "", "Lessinor broke the silence");
        Check(Sample("iss", 75) == "" && Sample("iss", 77) == "", "Issinor broke the silence");
        var fresh = new NpcRemarks();
        var evening = Noon.AddHours(8);
        fresh.Observe("bor", new NpcMemory(), evening, 0);
        Check(fresh.Observe("bor", new NpcMemory(), evening, 2).Contains("Quiet"), "Smith after hours");
    }

    static void CheckCalendar()
    {
        for (int h = 0; h < 24; h++)
        {
            var when = Noon.Date.AddHours(h).AddMinutes(59);
            Check(NpcRoster.Find("pip").OpenAt(when) == (h >= 16 || h < 2), "Pip " + h);
            Check(NpcRoster.Find("mara").OpenAt(when) == (h >= 8 && h < 17), "Mara " + h);
            Check(NpcRoster.Find("sera").OpenAt(when), "Seravin " + h);
        }
        Check(NpcSchedule.Occasion(new DateTime(2026, 1, 5)) == "Creator’s Day", "January 5");
        Check(NpcSchedule.Occasion(new DateTime(2026, 9, 7)) == "Nytherra’s Liberation", "September 7");
        Check(NpcSchedule.Occasion(new DateTime(2026, 2, 18)) == "Vex’s Night", "Ash Wednesday 2026");
        Check(NpcSchedule.Occasion(new DateTime(2027, 2, 10)) == "Vex’s Night", "Ash Wednesday 2027");
        var ash = new NpcDialogue("pip", "Iris", new NpcMemory(), new DateTime(2026, 2, 18, 20, 0, 0));
        Check(ash.Greeting.Contains("Bottled Night"), "Pip’s holiday greeting");
        var closed = Talk(new NpcMemory(), "pip");
        Check(closed.Greeting.Contains("Pull up a chair") && closed.Options.Count > 0, "Pip after hours");
    }

    public static string Run()
    {
        string result = ValidateGraph();
        CheckReplay();
        CheckCourt();
        CheckVillage();
        CheckCastle();
        CheckChronicle();
        CheckHagno();
        CheckSupper();
        CheckHourglass();
        CheckSmith();
        CheckRemarks();
        CheckCalendar();
        return "OK — " + result + ". Verified routes, memory, rumors, trust, passing remarks and calendar.";
    }
}
