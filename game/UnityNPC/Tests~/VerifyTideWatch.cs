using System;
using System.Collections.Generic;
using System.Linq;
using Dreamspace.Npcs;

// Optional exhaustive check. Run VerifyTideWatch.Run() from an Editor script.
// Explore equivalent pay and contract states only once. No scene, player or on-disk save is touched.
public static class VerifyTideWatch
{
    public static string Run() => Explore(false) + "\n" + Explore(true);

    static void Check(bool ok, string context)
    {
        if (!ok) throw new InvalidOperationException("Tide watch / " + context);
    }

    // Only these fields affect the available watch actions. Avoid retaining thousands of dialogue histories.
    static NpcMemory Copy(NpcMemory m) => new NpcMemory {
        flags = new List<string>(m.flags), watchTerms = m.watchTerms, watchStart = m.watchStart, crownCalls = m.crownCalls
    };

    static string Key(NpcMemory m)
    {
        m.flags.Sort(StringComparer.Ordinal);
        return $"{m.watchTerms}-{m.watchStart}-{m.crownCalls}-" + string.Join("-", m.flags);
    }

    static NpcDialogue Menu(NpcMemory m, string id, string page)
    {
        var d = new NpcDialogue(id, "Iris", m, new DateTime(2026, 12, 16, 13, 0, 0));
        if (page == "start") return d;
        var choice = d.Options.FirstOrDefault(x => x.Next == page);
        return choice != null && d.Choose(choice) ? d : null;
    }

    static int Count(NpcMemory m, params string[] endings)
    {
        int total = 0;
        foreach (var ending in endings) if (m.Has("watch_" + ending)) total++;
        return total;
    }

    static int Calls(NpcMemory m)
    {
        int shore = Count(m, "fish", "voice", "chest");
        int wood = Count(m, "ramp", "floor", "wheels", "bunk");
        int food = Count(m, "split", "share", "roll", "kettle");
        Check(shore <= 1 && wood <= shore && food <= wood, "Duplicate or out-of-order call " + Key(m));
        return shore + wood + food;
    }

    static string Explore(bool trained)
    {
        var screens = new[] {
            ("clerk", "start"), ("clerk", "watch"), ("guide", "start"), ("guide", "watch"),
            ("fish", "start"), ("fish", "shore"), ("carp", "start"), ("carp", "boards"),
            ("cook", "start"), ("cook", "kitchen")
        };
        var queue = new Queue<NpcMemory>();
        var seen = new HashSet<string>();
        var endings = new HashSet<string>();
        void Add(NpcMemory m)
        {
            if (seen.Add(Key(m))) queue.Enqueue(m);
        }
        var initial = new NpcMemory();
        // Keep the mine and supper questions visible in the busiest menus.
        initial.Grant("orra_slate");
        initial.Grant("saff_wash");
        if (trained)
            foreach (var flag in "edric_roll bor_bell fen_board tamsin_cart lio_lane nell_catch ivo_roots".Split(' '))
                initial.Grant(flag);
        Add(initial);

        int moves = 0, menus = 0;
        while (queue.Count > 0)
        {
            var m = queue.Dequeue();
            var key = Key(m);
            var reload = Copy(m);
            reload.Normalize();
            Check(Key(reload) == key, "Normalization changed " + key);
            Check(Count(m, "tent", "key", "room") <= 1 && Count(m, "meal", "bowl") <= 1 &&
                Count(m, "key", "bunk") <= 1 && Count(m, "share", "meal") <= 1, "Double spending " + key);
            int done = Calls(m);
            int cash = (done - m.crownCalls) * 7 + m.crownCalls * 4
                - Count(m, "wheels", "kettle") * 5 - Count(m, "room") * 3 - Count(m, "bowl") * 2;
            Check(m.crownCalls >= 0 && done >= m.crownCalls && cash >= 0 && NpcJournal.Bronze(m) == cash, "Purse " + key);
            var lead = NpcJournal.Entries(m).Single(x => x.Id == "watch");
            var next = m.watchTerms == "" ? "clerk" : new[] { "fish", "carp", "cook", "clerk" }[done];
            Check(lead.ResidentId == next && lead.Complete == m.Has("watch_account") &&
                lead.Summary.Length <= 125 && NpcJournal.Work(m).Length <= 140, "Journal " + key);
            if (lead.Complete) endings.Add(lead.Summary);

            bool progress = false;
            foreach (var (id, page) in screens)
            {
                var d = Menu(Copy(m), id, page);
                if (d == null) continue;
                menus++;
                Check(d.Options.Count <= 6 && d.Options.Any(x => x.Next == "") && d.Line.Length > 0, "Menu " + key);
                foreach (var option in d.Options)
                {
                    bool join = option.Next == "sign" || option.Next == "camp";
                    if (!option.Contextual || (option.Once == "" && !join && option.Next != "leave_roll")) continue;
                    var copy = Copy(m);
                    var turn = Menu(copy, id, page);
                    var choice = turn.Options.Single(x => x.Next == option.Next);
                    Check(turn.Choose(choice) && !turn.Choose(choice), "Stale offer " + key);
                    int calls = Calls(copy) - done;
                    if (calls == 1 || option.Next == "account" || (join && m.watchTerms == "")) progress = true;
                    int cost = choice.Next == "wheels" || choice.Next == "kettle" ? 5
                        : choice.Next == "room" ? 3 : choice.Next == "bowl" ? 2 : 0;
                    int delta = calls * (m.watchTerms == "crown" ? 4 : 7) - cost;
                    Check(NpcJournal.Bronze(copy) == cash + delta, "Repriced past work " + key);
                    if (join)
                        Check(copy.watchStart == done && done < 3, "New contract covered past work " + key);
                    moves++;
                    Add(copy);
                }
            }
            Check(progress || lead.Complete, "No way forward " + key);
        }
        Check(endings.Count == (trained ? 48 : 24), "Missing distinct outcomes");
        string training = trained ? "Bell and cart" : "No lessons";
        return $"{training} · {seen.Count} states, {moves} transitions, {menus} menus, {endings.Count} outcomes";
    }
}
