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
        Check(d.Options.Count <= 6 && !d.Line.Contains("{"), "Layout " + transition);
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

    // Give every contextual option a concrete witness before testing its ordinary gates and replay behavior.
    static NpcMemory Probe(string id, NpcChoice choice)
    {
        if (!choice.Contextual) return new NpcMemory();
        foreach (string terms in new[] { "", "crown", "independent" })
        for (int calls = 0; calls <= 3; calls++)
        {
            var m = new NpcMemory { watchTerms = terms, crownCalls = terms == "crown" ? calls : 0 };
            if (calls > 0) m.Grant("watch_fish");
            if (calls > 1) m.Grant("watch_floor");
            if (calls > 2) m.Grant("watch_roll");
            if (id == "dusk") m.Grant("bol_wait");
            if (!choice.Requires.StartsWith("!")) m.Grant(choice.Requires);
            m.AdjustTrust(id, choice.MinTrust);
            if (!choice.Available(id, m)) continue;
            m.AdjustTrust(id, -choice.MinTrust);
            m.flags.Remove(choice.Requires);
            return m;
        }
        throw new InvalidOperationException("NPCs / No valid context for " + id + " → " + choice.Next);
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
                    else if (c.Once == "" && c.Requires == "" && c.MinTrust == -100 && !c.Contextual) exit = true;

                    if (c.Once.Length > 0) Check(flags.Add(c.Once), "Duplicate flag " + c.Once);
                    Check((c.HeardBy == "") == (c.Rumor == ""), "Incomplete rumor " + context);
                    if (c.HeardBy != "") Check(NpcRoster.Find(c.HeardBy).Id == c.HeardBy, "Rumor recipient " + context);
                    Check(c.MinTrust >= -100 && c.MinTrust <= 100, "Trust " + context);

                    var probe = Probe(npc.Id, c);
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

        var fresh = Talk(memory, "pip");
        var other = Talk(memory, "pip");
        Check(!fresh.Choose(Option(other, "diary")), "Unrelated encounter supplied an identical choice");
        var loop = Path(memory, "bor", "lesson");
        var old = Step(loop, "cracked");
        Step(loop, "lesson");
        Check(!loop.Choose(old) && loop.Current.Id == "lesson", "Old button answered a new turn in a loop");
    }

    static NpcMemory Reload(NpcMemory m)
    {
        var saved = JsonUtility.FromJson<NpcMemory>(JsonUtility.ToJson(m));
        saved.Normalize();
        return saved;
    }

    static void Journal(NpcMemory m, string id, string resident, bool complete = false)
    {
        string before = JsonUtility.ToJson(m);
        var entries = NpcJournal.Entries(m);
        bool seen = false, closed = false;
        var ids = new HashSet<string>();
        foreach (var entry in entries)
        {
            Check(ids.Add(entry.Id) && entry.Id.Length > 0, "Duplicate or missing lead");
            Check(!closed || entry.Complete, "Completed lead before active lead");
            Check(entry.Title.Length > 0 && entry.Title.Length <= 30 && entry.Summary.Length > 0 && entry.Summary.Length <= 125,
                "Journal length " + entry.Id);
            Check(NpcRoster.Find(entry.ResidentId).Id == entry.ResidentId, "Unreachable lead " + entry.Id);
            if (entry.Id == id)
            {
                Check(entry.ResidentId == resident && entry.Complete == complete, "Next step in " + id);
                seen = true;
            }
            closed |= entry.Complete;
        }
        Check(seen && NpcJournal.Work(m).Length <= 140 && NpcJournal.Status(m).Split(' ').Length <= 3,
            "Missing lead or oversized summary " + id);
        Check(NpcJournal.Bronze(m) >= 0 && before == JsonUtility.ToJson(m), "The journal changed a save");
    }

    static void CheckWatch()
    {
        var m = new NpcMemory();
        Check(NpcJournal.Entries(m).Count == 3 && NpcJournal.Bronze(m) == 0 && NpcJournal.Status(m) == "Off duty", "First journal");
        Journal(m, "watch", "clerk");
        Path(m, "clerk", "watch", "");
        Check(Option(Talk(m, "fish"), "shore") == null && Option(Talk(m, "cook"), "bowl") == null, "Unsigned visitor");
        Path(m, "clerk", "watch", "sign", "handoff", "");
        Check(NpcJournal.Status(m) == "Crown watch" && Option(Talk(m, "clerk"), "key") == null &&
            Option(Talk(m, "cook"), "meal") == null, "Board before work");
        Journal(m, "watch", "fish");
        var waiting = Path(m, "fish", "shore");
        var offer = Option(waiting, "fish");
        Check(offer != null && Option(waiting, "voice") == null, "Missing forge lesson");
        Path(m, "guide", "watch", "camp", "");
        Check(!waiting.Choose(offer) && NpcJournal.Bronze(m) == 0, "Expired pay terms");
        Path(m, "clerk", "watch", "sign", "");
        Path(m, "fish", "shore", "callers", "shore", "chest", "");
        Check(NpcJournal.Bronze(m) == 4 && m.crownCalls == 1 && !waiting.Choose(offer) &&
            Option(Talk(m, "fish"), "shore") == null && Option(Talk(m, "cook"), "kitchen") == null, "First wage and no replay");
        Journal(m, "watch", "carp");
        m = Reload(m);
        Check(NpcJournal.Status(m) == "Crown watch" && NpcJournal.Bronze(m) == 4 &&
            Option(Talk(m, "clerk"), "key") != null && Option(Talk(m, "cook"), "meal") != null, "Restored Crown benefits");
        Path(m, "carp", "boards", "bunk", "");
        Check(NpcJournal.Bronze(m) == 8 && Option(Talk(m, "clerk"), "key") == null &&
            Option(Talk(m, "clerk"), "room") != null, "Bunk converted to ramp");
        Journal(m, "watch", "cook");
        var supper = Path(m, "cook", "kitchen");
        Check(supper.Line.Contains("Barley"), "Saved callers missing from cook’s account");
        Step(supper, "share");
        Step(supper, "");
        Check(NpcJournal.Bronze(m) == 12 && Option(Talk(m, "cook"), "meal") == null, "Ticket spent twice");
        Journal(m, "watch", "clerk");
        Path(m, "cook", "bowl", "");
        Path(m, "clerk", "room", "");
        Check(NpcJournal.Bronze(m) == 7 && Option(Talk(m, "cook"), "bowl") == null &&
            Option(Talk(m, "clerk"), "room") == null, "Duplicate bed or supper");
        Path(m, "clerk", "account", "");
        Check(m.LatestRumor("guide").Length > 0 && m.LatestRumor("chronicle").Length > 0, "Final watch roll");
        Path(m, "clerk", "watch", "leave_roll", "");
        m = Reload(m);
        Check(NpcJournal.Status(m) == "Watch complete" && NpcJournal.Bronze(m) == 7 &&
            Option(Talk(m, "clerk"), "account") == null && Option(Path(m, "clerk", "watch"), "sign") == null &&
            Option(Path(m, "guide", "watch"), "camp") == null, "Wage or trust farm after the tide");
        Journal(m, "watch", "clerk", true);

        m = new NpcMemory();
        Path(m, "guide", "watch", "camp", "handoff", "");
        Path(m, "fish", "shore", "callers", "wire", "shore", "");
        Check(NpcJournal.Bronze(m) == 0 && m.Trust("fish") == 0, "Asking for help resolved the crossing");
        Path(m, "bor", "lesson", "shell", "set", "bell", "");
        Path(m, "fish", "shore", "voice", "");
        Check(NpcJournal.Status(m) == "Independent" && NpcJournal.Bronze(m) == 7 &&
            Option(Talk(m, "cook"), "meal") == null && Option(Talk(m, "guide"), "tent") != null, "Independent pay");
        Path(m, "carp", "boards", "axles", "boards", "");
        Path(m, "wood", "board", "grain", "");
        Path(m, "carp", "cart", "");
        Path(m, "carp", "boards", "wheels", "");
        Check(NpcJournal.Bronze(m) == 9 && m.crownCalls == 0, "Axle cost");
        Path(m, "cook", "kitchen", "kettle", "");
        Path(m, "cook", "bowl", "");
        Path(m, "guide", "tent", "");
        Path(m, "clerk", "account", "");
        m = Reload(m);
        Check(Talk(m, "fish").Line.Contains("shoes") && Talk(m, "carp").Line.Contains("bell"), "Crew forgot the voice or the axle");
        foreach (var record in NpcJournal.Entries(m))
            if (record.Id == "watch") Check(record.Summary.Contains("voice") && record.Summary.Contains("lane") &&
                record.Summary.Contains("bronze"), "Watch account lost the individual outcomes");
        Check(NpcJournal.Bronze(m) == 9 && Option(Talk(m, "clerk"), "room") == null &&
            Option(Talk(m, "guide"), "tent") == null, "Independent expenses");
        Journal(m, "watch", "clerk", true);

        m = new NpcMemory();
        Path(m, "clerk", "watch", "sign", "");
        Path(m, "fish", "shore", "fish", "");
        Path(m, "clerk", "watch", "leave_roll", "");
        m = Reload(m);
        Check(NpcJournal.Status(m) == "Off duty" && NpcJournal.Bronze(m) == 4 &&
            Option(Talk(m, "cook"), "meal") == null && Option(Talk(m, "clerk"), "key") == null &&
            Option(Talk(m, "carp"), "boards") == null, "Resignation and preserved pay");
        Path(m, "guide", "watch", "camp", "");
        Journal(m, "watch", "carp");
        Check(Option(Talk(m, "guide"), "tent") == null, "Tent before independent work");
        Path(m, "carp", "boards", "floor", "");
        Path(m, "clerk", "watch", "sign", "");
        Check(Option(Talk(m, "clerk"), "key") == null && Option(Talk(m, "cook"), "meal") == null &&
            Option(Path(m, "cook", "kitchen"), "share") == null, "Reclaimed forfeited board without working another call");
        Path(m, "cook", "kitchen", "split", "");
        Path(m, "clerk", "key", "");
        Path(m, "cook", "meal", "");
        Check(NpcJournal.Bronze(m) == 15 && m.crownCalls == 2, "Changing terms repriced past work");
        Path(m, "clerk", "watch", "purse", "");

        m = new NpcMemory();
        Path(m, "clerk", "watch", "sign", "");
        Path(m, "fish", "shore", "fish", "");
        Path(m, "clerk", "key", "");
        Check(Option(Path(m, "carp", "boards"), "bunk") == null, "Occupied bunk dismantled");
        Path(m, "carp", "boards", "ramp", "");
        Path(m, "cook", "meal", "");
        Check(Option(Path(m, "cook", "kitchen"), "share") == null, "Spent meal ticket was donated");
        Path(m, "cook", "kitchen", "roll", "");
        Path(m, "clerk", "account", "");
        Check(Talk(m, "fish").Line.Contains("quiet") && Talk(m, "cook").Line.Contains("bread"), "Crew forgot the catch or bread");
        Journal(m, "watch", "clerk", true);

        var old = JsonUtility.FromJson<NpcMemory>("{\"flags\":[\"bor_bell\"],\"contacts\":[]}");
        old.Normalize();
        Check(NpcJournal.Status(old) == "Off duty" && NpcJournal.Bronze(old) == 0, "Legacy save");
        Journal(old, "bell", "bor", true);
        old.watchTerms = "??";
        old.crownCalls = int.MaxValue;
        old.Grant("watch_split");
        old.Grant("watch_bowl");
        old = Reload(old);
        Check(NpcJournal.Bronze(old) == 0 && old.watchTerms == "" && old.crownCalls == 0, "Invalid pay record");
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
        Journal(lost, "wax", "vela", true);

        foreach (bool publish in new[] { true, false })
        {
            var m = new NpcMemory();
            Check(Option(Talk(m, "king"), "pact") == null, "Premature audience");
            Path(m, "sorel", "fire", "receipt", "");
            Check(Option(Path(m, "sorel", "fire"), "burn") == null, "Burned a recovered receipt");
            Path(m, "cain", "ledger", "");
            Journal(m, "wax", "king");
            Path(m, "king", "pact", publish ? "public" : "private", "");
            var closed = Path(m, "king", "pact");
            Check(Option(closed, "public") == null && Option(closed, "private") == null, "Repeated pact");
            Path(m, "vela", publish ? "archive" : "quiet", "");
            Journal(m, "wax", "vela", true);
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
        Journal(m, "shelf", "mara");
        Check(m.LatestRumor("mara") != "" && m.LatestRumor("bor") == "", "Pip’s message");
        Path(m, "mara", "horne", "");
        Path(m, "bor", "rack", "");
        Path(m, "mara", "open", "recipe", "tune", "");
        Path(m, "pip", "toast", "");
        Journal(m, "shelf", "mara", true);
        Check(m.Trust("mara") == 40 && !m.Has("mara_pay") && m.Has("mara_volunteer"), "Recipe");
        Path(m, "sera", "core", "stones", "");
        Path(m, "tess", "wire", "notes", "");
        Journal(m, "arch", "lyra");
        Path(m, "lyra", "note", "");
        Path(m, "sera", "song", "");
        Path(m, "tess", "love", "");
        Journal(m, "arch", "tess", true);
        Path(m, "bol", "letter", "wait", "");
        Path(m, "dusk", "brother", "");
        Path(m, "bol", "reply", "");
        Journal(m, "letter", "bol", true);
        Path(m, "van", "trial", "");
        Journal(m, "hilt", "bor");
        Path(m, "bor", "hilt", "");
        Path(m, "van", "answer", "book", "");
        Path(m, "van", "order", "");
        Journal(m, "hilt", "van", true);
        Path(m, "ayl", "storm", "");
        Journal(m, "sails", "lyra");
        Path(m, "lyra", "wind", "");
        Path(m, "ayl", "safe", "");
        Journal(m, "sails", "ayl", true);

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
        Journal(m, "hall", "iss");
        Check(Option(Talk(m, "kleen"), "hat") == null, "Early revelation");
        Path(m, "iss", "thanks", "peace", "still", "");
        Path(m, "less", "name", "");
        Path(m, "kleen", "price", "");
        Journal(m, "hall", "kleen", true);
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
            Journal(m, "lamps", "clerk");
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
            Journal(m, "lamps", "miner", true);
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
            Journal(m, "voices", "press");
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
            Journal(saved, "voices", "tess", true);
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
        Journal(m, "cart", "fish");
        Path(m, "fish", "catch", "");
        Path(m, "farm", "roots", "");
        Path(m, "cook", "supper", "ribbon", "");
        Path(m, "wood", "share", "");
        Journal(m, "cart", "wood", true);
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
            Journal(m, "hour", "silens");
            Path(m, "silens", "listen", sell ? "trade" : "hush", "");
            var echo = Path(m, "silens", "listen");
            Check(Option(echo, "trade") == null && Option(echo, "hush") == null, "Second grain");
            Check((Option(Talk(m, "vesper"), "auction") != null) == sell, "Auction permission");
            if (sell)
            {
                Check(Option(Talk(m, "chronus"), "cost") == null, "Crowd gathered before sale");
                Path(m, "vesper", "auction", "buyer", "");
                Check(Option(Talk(m, "vesper"), "auction") == null, "Double sale");
                var crowd = Path(m, "chronus", "cost");
                var defer = crowd.Options[crowd.Options.Count - 1];
                Check(defer.Once == "" && crowd.Choose(defer) && !m.Has("chronus_help"), "Forced help");
                m = Reload(m);
                Journal(m, "hour", "chronus");
                Path(m, "chronus", "cost", "");
                Check(Option(Talk(m, "chronus"), "cost") == null && m.Trust("chronus") == 6, "Repeated apology");
                Check(m.Has("chronus_help"), "Help the stranded families");
            }
            else Path(m, "chronus", "kept", "");
            Journal(m, "hour", "chronus", true);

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

    static void CheckRecovery()
    {
        var m = new NpcMemory();
        Path(m, "bol", "letter", "push", "");
        Check(Option(Talk(m, "dusk"), "brother") == null, "A forced confidence");
        Journal(m, "letter", "bol");
        Path(m, "bol", "amends", "");
        Journal(m, "letter", "dusk");
        Check(Option(Talk(m, "bol"), "amends") == null && Option(Path(m, "bol", "letter"), "wait") == null,
            "An apology erased the original decision");
        Path(m, "dusk", "brother", "");
        Path(m, "bol", "reply", "");
        Check(m.Has("bol_push") && !m.Has("bol_wait") && m.Has("bol_reply"), "Recovered letter");

        Path(m, "pip", "diary", "shame", "");
        string before = Talk(m, "pip").Greeting;
        Path(m, "pip", "amends", "");
        var pip = Talk(m, "pip");
        Check(before != pip.Greeting && Option(pip, "amends") == null && m.Trust("pip") == -14,
            "Pip forgot the apology or forgave everything");
        Path(m, "pip", "jars", "");
        Path(m, "mara", "horne", "");
        Path(m, "bor", "rack", "");
        Path(m, "mara", "open", "");
        m = Reload(m);
        Path(m, "mara", "open", "pay", "");
        Check(m.Has("mara_pay") && m.Trust("mara") == 30 && Option(Talk(m, "mara"), "open") == null &&
            Option(Path(m, "mara", "donors"), "recipe") == null, "Shelf retried or reward repeated");
    }

    static void CheckReturns()
    {
        var m = new NpcMemory();
        // A previous visitor with all thirteen records closed. Check their second opening against the first.
        foreach (var flag in (
            "sera_call tess_wire lyra_note sera_song tess_love bor_bell pip_jars mara_order bor_rack mara_open pip_toast " +
            "bol_wait dusk_brother bol_reply van_trial bor_hilt van_answer ayl_storm lyra_calm ayl_safe " +
            "less_ashes iss_peace kleen_ashes kleen_price dusk_ally vela_seal sorel_receipt cain_seat cain_ledger king_record vela_archive " +
            "tess_hagno press_hagno_hold orra_slate saff_wash edric_roll press_named kit_streets orra_paid " +
            "fen_board tamsin_cart lio_lane nell_catch ivo_roots bea_supper fen_share " +
            "chronus_grain silens_trade vesper_sale chronus_cost chronus_help " +
            "watch_voice watch_wheels watch_kettle watch_account").Split(' ')) m.Grant(flag);
        var records = NpcJournal.Entries(m);
        Check(records.Count == 13, "Missing or duplicate records");
        foreach (var entry in records) Check(entry.Complete, "Unfinished " + entry.Title);
        foreach (var resident in NpcRoster.All)
        {
            var intro = Talk(m, resident.Id);
            var again = Talk(m, resident.Id);
            Check(again.Line != intro.Line && again.Line.Length > 0 && !again.Line.Contains("{") &&
                again.Line.Length <= 180 && again.Options.Count <= 6, "Return visit " + resident.Id);
            string line = again.Line;
            Step(again, "");
            Check(m.History(resident.Id)[0].StartsWith(line), "Saved opening " + resident.Id);
        }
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

        var lines = new HashSet<string>();
        foreach (var resident in NpcRoster.All)
        {
            var witness = new NpcMemory();
            switch (resident.Id)
            {
                case "mara": witness.Grant("pip_jars"); break;
                case "tess": witness.Grant("sera_call"); break;
                case "dusk": witness.Grant("bol_wait"); break;
                case "kleen": witness.Grant("less_ashes"); break;
                case "lyra": witness.Grant("bor_bell"); break;
                case "cain": witness.Grant("sorel_receipt"); break;
                case "king": witness.Grant("cain_ledger"); break;
                case "vela": witness.Grant("king_record"); break;
                case "vesper": witness.Grant("silens_trade"); break;
            }
            string snapshot = JsonUtility.ToJson(witness);
            var passing = new NpcRemarks();
            passing.Observe(resident.Id, witness, Noon, 0);
            string quote = passing.Observe(resident.Id, witness, Noon, 2);
            if (resident.Id == "less" || resident.Id == "iss" || resident.Id == "silens")
                Check(quote == "", "Spoken line for " + resident.Id);
            else
                Check(quote.Length > 0 && quote.Length <= 76 && lines.Add(quote), "Missing or shared remark " + resident.Id);
            Check(JsonUtility.ToJson(witness) == snapshot, "Observation changed " + resident.Id);
        }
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
        CheckWatch();
        CheckCourt();
        CheckVillage();
        CheckCastle();
        CheckChronicle();
        CheckHagno();
        CheckSupper();
        CheckHourglass();
        CheckSmith();
        CheckRecovery();
        CheckReturns();
        CheckRemarks();
        CheckCalendar();
        return "OK — " + result + ". Verified watch pay, journal, routes, memory, rumors, trust, return visits, passing remarks and calendar.";
    }
}
