using System;
using System.Collections.Generic;

namespace Dreamspace.Npcs
{
    // Keep one instance per save slot. JsonUtility can serialize these lists of records.
    [Serializable]
    public sealed class NpcMemory
    {
        [Serializable]
        public sealed class Contact
        {
            public string id;
            public int trust;
            public int visits;
            public List<string> rumors = new List<string>();
            public List<string> history = new List<string>();
        }

        public List<string> flags = new List<string>();
        public List<Contact> contacts = new List<Contact>();
        // Optional for old slots. The player package resolves these keys against learned lessons.
        public List<string> inscriptions = new List<string>();
        // One high tide. Employment may change between calls. Each result and purchase stays in flags.
        public string watchTerms = "";
        public int crownCalls;
        public int watchStart;
        [NonSerialized] internal uint choiceRevision;

        public bool Has(string flag)
        {
            return !string.IsNullOrWhiteSpace(flag) && flags != null && flags.Contains(flag.Trim());
        }

        public bool Grant(string flag)
        {
            if (string.IsNullOrWhiteSpace(flag) || Has(flag)) return false;
            if (flags == null) flags = new List<string>();
            flags.Add(flag.Trim());
            return true;
        }

        private Contact Find(string id, bool create = false)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            id = id.Trim();
            if (contacts == null) contacts = new List<Contact>();
            foreach (Contact entry in contacts)
                if (entry != null && entry.id == id) return entry;
            if (!create) return null;

            var contact = new Contact { id = id };
            contacts.Add(contact);
            return contact;
        }

        public int Trust(string id) => Find(id)?.trust ?? 0;
        public int Visits(string id) => Find(id)?.visits ?? 0;

        public void Visit(string id)
        {
            Contact c = Find(id, true);
            if (c != null && c.visits < int.MaxValue) c.visits++;
        }

        private static int Limit(long trust) => (int)Math.Max(-100L, Math.Min(100L, trust));

        public void AdjustTrust(string id, int delta)
        {
            Contact c = Find(id, true);
            if (c != null) c.trust = Limit((long)c.trust + delta);
        }

        public void Tell(string id, string rumor)
        {
            if (string.IsNullOrWhiteSpace(rumor)) return;
            Contact c = Find(id, true);
            if (c == null) return;
            if (c.rumors == null) c.rumors = new List<string>();
            c.rumors.Add(rumor.Trim());
        }

        public string LatestRumor(string id)
        {
            var rumors = Find(id)?.rumors;
            return rumors == null || rumors.Count == 0 ? "" : rumors[rumors.Count - 1] ?? "";
        }

        // One entry per turn, even if the NPC stays silent.
        public void Record(string id, string spoken, string reply)
        {
            if (string.IsNullOrWhiteSpace(spoken) && string.IsNullOrWhiteSpace(reply)) return;
            Contact c = Find(id, true);
            if (c == null) return;
            if (c.history == null) c.history = new List<string>();
            c.history.Add(((spoken ?? "").Trim() + "\n" + (reply ?? "").Trim()).Trim());
        }

        public IReadOnlyList<string> History(string id)
        {
            var history = Find(id)?.history;
            if (history == null) return Array.Empty<string>();
            return history.AsReadOnly();
        }

        // Run after deserialization. This preserves the order of the dialogue, including repeated lines.
        public void Normalize()
        {
            var oldFlags = flags;
            flags = new List<string>();
            if (oldFlags != null)
                foreach (var flag in oldFlags) Grant(flag);
            TideWatch.Normalize(this);

            var oldContacts = contacts;
            contacts = new List<Contact>();
            if (oldContacts == null) return;
            foreach (var saved in oldContacts)
            {
                if (saved == null) continue;
                var contact = Find(saved.id, true);
                if (contact == null) continue;
                contact.trust = Limit(saved.trust);
                contact.visits = Math.Max(contact.visits, saved.visits);
                if (saved.rumors != null)
                    foreach (string rumor in saved.rumors)
                        if (!string.IsNullOrWhiteSpace(rumor)) contact.rumors.Add(rumor);
                if (saved.history != null)
                    foreach (string turn in saved.history)
                        if (!string.IsNullOrWhiteSpace(turn)) contact.history.Add(turn);
            }
        }
    }
}
