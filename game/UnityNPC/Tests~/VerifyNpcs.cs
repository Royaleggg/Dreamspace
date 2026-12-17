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
        var expected = new HashSet<string>("sera mara pip tess bol dusk kleen bor van king vela cain less iss lyra ayl sorel".Split(' '));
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
        CheckCalendar();
        return "OK — " + result + ". Verified routes, memory, rumors, trust and calendar.";
    }
}
