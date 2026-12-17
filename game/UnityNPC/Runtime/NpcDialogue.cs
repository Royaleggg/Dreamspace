using System;
using System.Collections.Generic;

namespace Dreamspace.Npcs
{
    public sealed class NpcChoice
    {
        public readonly string Text, Next, Requires, Once, News, HeardBy, Rumor;
        public readonly int Trust, MinTrust;

        public NpcChoice(string text, string next, string requires = "", string once = "",
            int trust = 0, string news = "", string heardBy = "", string rumor = "", int minTrust = -100)
        {
            Text = text;
            Next = next;
            Requires = requires;
            Once = once;
            Trust = trust;
            News = news;
            HeardBy = heardBy;
            Rumor = rumor;
            MinTrust = minTrust;
        }

        public bool Available(string id, NpcMemory memory)
        {
            if (memory.Trust(id) < MinTrust || memory.Has(Once)) return false;
            if (Requires.Length == 0) return true;
            return Requires[0] == '!' ? !memory.Has(Requires.Substring(1)) : memory.Has(Requires);
        }
    }

    public sealed class NpcNode
    {
        public readonly string Id, Text;
        public readonly IReadOnlyList<NpcChoice> Choices;

        public NpcNode(string id, string text, params NpcChoice[] choices)
        {
            Id = id;
            Text = text;
            Choices = Array.AsReadOnly(choices);
        }
    }

    public sealed class NpcDefinition
    {
        public readonly string Id, Name, Role;
        public readonly int Portrait, Opens, Closes;
        public readonly IReadOnlyList<NpcNode> Nodes;
        private readonly Dictionary<string, NpcNode> byId = new Dictionary<string, NpcNode>();
        public NpcDefinition(string id, string name, string role, int portraitIndex, int opens, int closes, params NpcNode[] nodes)
        {
            Id = id;
            Name = name;
            Role = role;
            Portrait = portraitIndex;
            Opens = opens;
            Closes = closes;
            Nodes = Array.AsReadOnly(nodes);
            foreach (var node in nodes) byId.Add(node.Id, node);
        }
        public NpcNode Node(string id) => byId[id];
        public bool OpenAt(DateTime time) => NpcSchedule.IsOpen(Opens, Closes, time);
    }

#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class NpcRoster
    {
        public static readonly IReadOnlyList<NpcDefinition> All = Array.AsReadOnly(NpcStories.Build());

        public static NpcDefinition Find(string id)
        {
            foreach (var npc in All) if (npc.Id == id) return npc;
            throw new ArgumentException("Habitante desconhecido: " + id, nameof(id));
        }
    }

    // One instance per conversation. Share a memory object only within a single save slot.
    public sealed class NpcDialogue
    {
        public NpcDefinition Speaker { get; }
        public NpcMemory Memory { get; }
        public string Greeting { get; }
        public string Line { get; private set; }
        public string News { get; private set; } = "";
        public NpcNode Current { get; private set; }
        public bool Ended => Current == null;
        public IReadOnlyList<NpcChoice> Options => options;
        readonly List<NpcChoice> options = new List<NpcChoice>();
        readonly string visitor;
        public event Action<NpcChoice> Answered;

        public NpcDialogue(string id, string visitor, NpcMemory memory, DateTime local)
        {
            Speaker = NpcRoster.Find(id);
            Memory = memory ?? throw new ArgumentNullException(nameof(memory));
            this.visitor = string.IsNullOrWhiteSpace(visitor) ? "viajante" : visitor.Trim();
            Memory.Visit(id);
            Greeting = NpcSchedule.Greeting(id, Speaker.Opens, Speaker.Closes, local, memory);
            Enter(Speaker.Node("start"));
        }

        void Enter(NpcNode node)
        {
            options.Clear();
            Current = node;
            Line = node?.Text.Replace("{nome}", visitor) ?? "";
            if (node == null) return;
            foreach (var choice in node.Choices)
                if (choice.Available(Speaker.Id, Memory)) options.Add(choice);
        }

        // Use the displayed choice object rather than an index from a stale button.
        public bool Choose(NpcChoice choice)
        {
            var id = Speaker.Id;
            if (Ended || !options.Contains(choice) || !choice.Available(id, Memory)) return false;
            var next = choice.Next.Length == 0 ? null : Speaker.Node(choice.Next);
            Memory.Grant(choice.Once);
            Memory.AdjustTrust(id, choice.Trust);
            Memory.Tell(choice.HeardBy, choice.Rumor);
            News = choice.News;
            if (News.Length > 0) Memory.Tell("chronicle", News);
            Memory.Record(id, Line, choice.Text);
            Enter(next);
            Answered?.Invoke(choice);
            return true;
        }
    }
}
