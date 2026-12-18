using System;
using System.Collections.Generic;
using Dreamspace.Npcs;

namespace Dreamspace.Player
{
    // A lesson belongs to the story. Unbinding a page only removes its passive.
    public sealed class Grimoire
    {
        public enum Page { Path, Bell, Ferry, Hilt, Homeward, Record }
        public const int PageCount = (int)Page.Record + 1;
        static readonly string[] Keys = { "path", "bell", "ferry", "hilt", "homeward" };
        readonly NpcMemory story;
        public int Lessons => (Knows(Page.Bell)?1:0) + (Knows(Page.Ferry)?1:0) + (Knows(Page.Hilt)?1:0);
        public int Rank => Lessons==3 ? 3 : Lessons>0 ? 2 : 1;
        public int Capacity => Lessons>0 ? 2 : 1;
        public int Used => story.inscriptions.Count;
        public float Walk { get; private set; }
        public float Sprint { get; private set; }
        public float Jump { get; private set; }
        public float Crouch { get; private set; }

        public Grimoire(NpcMemory memory)
        {
            story=memory ?? throw new ArgumentNullException(nameof(memory));
            var saved=story.inscriptions;
            story.inscriptions=new List<string>(2);
            if(saved!=null)
                foreach(string key in saved)
                {
                    var page=(Page)Array.IndexOf(Keys,key);
                    if(Used<Capacity && Knows(page) && !Bound(page) && !Conflicts(page))
                        story.inscriptions.Add(key);
                }
            Refresh();
        }

        public bool Knows(Page page) => page switch
        {
            Page.Path => true,
            Page.Bell => story.Has("bor_bell"),
            Page.Ferry => story.Has("lyra_note"),
            Page.Hilt => story.Has("van_answer"),
            Page.Homeward => Knows(Page.Bell) && Knows(Page.Ferry),
            Page.Record => story.Has("tess_hagno"),
            _ => false
        };
        public bool Bound(Page page) => (uint)page<Keys.Length && story.inscriptions.Contains(Keys[(int)page]);
        static bool Ingredient(Page page) => page==Page.Bell || page==Page.Ferry;
        bool HasParts => Bound(Page.Bell) || Bound(Page.Ferry);
        bool Conflicts(Page page) => page==Page.Homeward ? HasParts : Ingredient(page) && Bound(Page.Homeward);

        public int Percent(Page page) => page switch
        {
            Page.Path => 2+Rank,
            Page.Bell or Page.Ferry => 4+Rank,
            Page.Hilt => 6+Rank,
            Page.Homeward => 2+Rank,
            _ => 0
        };
        public string Blocked(Page page)
        {
            if(!Knows(page) || page==Page.Record) return "Read only";
            if(Bound(page) || (page==Page.Homeward && HasParts))return "";
            if(Conflicts(page))return "Unbind Homeward first.";
            return Used<Capacity ? "" : "Unbind a page to free a slot.";
        }

        public bool Toggle(Page page)
        {
            if(Blocked(page)!="")return false;
            var slots=story.inscriptions;
            if(!slots.Remove(Keys[(int)page]))
            {
                if(page==Page.Homeward)
                {
                    slots.Remove(Keys[(int)Page.Bell]);
                    slots.Remove(Keys[(int)Page.Ferry]);
                }
                slots.Add(Keys[(int)page]);
            }
            Refresh();
            return true;
        }

        // Recompute on learning or editing, never scan conversation history in the movement loop.
        internal void Refresh()
        {
            float Bonus(Page p) => Bound(p) ? Percent(p)*.01f : 0;
            Walk=1+Bonus(Page.Path);
            Sprint=1+Bonus(Page.Bell)+Bonus(Page.Homeward);
            Jump=1+Bonus(Page.Ferry)+Bonus(Page.Homeward);
            Crouch=1+Bonus(Page.Hilt);
        }
    }
}
