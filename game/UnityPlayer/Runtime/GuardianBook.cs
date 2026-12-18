using UnityEngine;
using UnityEngine.InputSystem;
using Page = Dreamspace.Player.Grimoire.Page;

namespace Dreamspace.Player
{
    public sealed partial class Guardian
    {
        public bool BookOpen { get; private set; }
        Page leaf;
        bool freshPage;
        int knownBeforeTalk;
        int Discoveries()
        {
            int mask=0;
            for(int i=0;i<Grimoire.PageCount;i++)
                if(Book.Knows((Page)i))mask|=1<<i;
            return mask;
        }

        void BookmarkLesson()
        {
            Book.Refresh();
            int found=Discoveries() & ~knownBeforeTalk;
            for(int i=0;i<Grimoire.PageCount;i++)
            {
                if((found & (1<<i))==0)continue;
                leaf=(Page)i;
                freshPage=true;
                break;
            }
        }
        static readonly string[] Titles =
        {
            "Wayfarer’s Step", "Ferryman’s Bell", "Last Ferry", "The Bare Hilt", "Homeward", "Two Voices"
        };
        static readonly string[] Sources =
        {
            "First leaf", "Borim Firebeard", "Lyra", "Vandrel", "Bell  +  Ferry", "Tessaly’s ledger"
        };

        public void OpenBook()
        {
            if(InCreator || speaker || directoryOpen || airborne || Book==null)return;
            BookOpen=true;
            freshPage=false;
            ShowLeaf(leaf);
        }

        bool ReadBook(Keyboard keys,Gamepad pad)
        {
            if((keys?.gKey.wasPressedThisFrame??false) || (pad?.buttonNorth.wasPressedThisFrame??false))
            {
                if(BookOpen)ShowHud();
                else OpenBook();
                return !airborne;
            }
            if(!BookOpen)return false;
            Model.Animate(0,false,duck);
            if((keys?.escapeKey.wasPressedThisFrame??false) || (pad?.buttonEast.wasPressedThisFrame??false))
                ShowHud();
            else if((keys?.enterKey.wasPressedThisFrame??false) || (pad?.buttonSouth.wasPressedThisFrame??false))
                BindLeaf();
            else if((keys?.upArrowKey.wasPressedThisFrame??false) || (pad?.dpad.up.wasPressedThisFrame??false))
                ShowLeaf((Page)(((int)leaf+Grimoire.PageCount-1)%Grimoire.PageCount));
            else if((keys?.downArrowKey.wasPressedThisFrame??false) || (pad?.dpad.down.wasPressedThisFrame??false))
                ShowLeaf((Page)(((int)leaf+1)%Grimoire.PageCount));
            else if(keys!=null)
                for(int i=0;i<Grimoire.PageCount;i++)
                    if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame){ShowLeaf((Page)i);break;}
            return true;
        }

        void BindLeaf()
        {
            if(!BookOpen || !Book.Toggle(leaf))return;
            SaveStory();
            ShowLeaf(leaf);
        }

        string Reading(Page page)
        {
            if(!Book.Knows(page))return page switch
            {
                Page.Bell => "Find Borim at the anvil. Ask him to teach you to forge a bell. Finish the work together to keep his pattern.",
                Page.Ferry => "Ask Seravin what he sees through the arch. Follow his tickets to Tessaly, then sing the three notes to Lyra.",
                Page.Hilt => "Try Vandrel’s lesson. Ask Borim for a blade with no edge and take what he gives you back to Vandrel.",
                Page.Homeward => "Learn to forge the Ferryman’s Bell with Borim and sing Tessaly’s three notes to Lyra. Then try the two patterns together.",
                _ => "Ask Seravin about the arch and Tessaly about his tickets. Find out what else came through her box. Keep a copy of both voices."
            };
            return page switch
            {
                Page.Path => "Someone walked this road before me. In the mud, a row of deep heel marks. By the water, a single line of toes.\n\nI tried the lighter step. I reached the bend before my shadow left the bridge.",
                Page.Bell => "Shape the iron shell. Seat the echo crystal. Hang it by silver wire, clear of the sides.\n\nBorim barely moved his wrist. Three gulls flew off the roof. I ran all the way to the water to hear the last of it.",
                Page.Ferry => "Mi, sol, mi. Last ferry home.\n\nLyra lifts a finger for the silence after the third note. Just long enough for a boat to rise on a wave, or a foot to leave the ground.",
                Page.Hilt => "I asked for a blade with no edge. Borim laughed. Vandrel said that saved me a week.\n\nThe grain leads the rune. A hilt gives it a blade, a frame gives it wings. I follow the grain under my feet and keep low.",
                Page.Homeward => "On the last note of Lyra’s call, I let the crystal swing. For a breath the bell and the singer held the same pitch.\n\nI took the last three steps down the jetty in one bound.",
                _ => "The roll of honor says Rennard of Hagno fell fighting a spy. Someone else remembers lending him a good coat to go and ask the king for proof. Neither claims to have seen him die."
            };
        }
        string RecordNote()
        {
            if(Memory.Has("press_hagno_call"))return "Wren printed a call for witnesses. The coat stayed out of the paper. Ask Tessaly who answered.";
            if(Memory.Has("press_hagno_hold"))return "We sealed the copy under two thumbprints. Ask Tessaly where she keeps the original.";
            return "Take the copy to Wren at the Chronicle. Keep Tessaly’s name and the receiver out of print.";
        }

        string Effect(Page page)
        {
            string value="+"+Book.Percent(page)+"%  ";
            return value+(page switch
            {
                Page.Path => "walking speed", Page.Ferry => "jump height", Page.Hilt => "crouched speed",
                Page.Bell => "sprint speed", _ => "sprint speed and jump height"
            });
        }

        void ShowLeaf(Page page)
        {
            leaf=page;
            Clear(true);
            Art(valley,0,0,1360,800,C(0xb6ccd2,.48f));
            Block(108,65,1144,692,C(0x04151c,.68f));
            Block(100,737,1160,58,C(0x061922,.98f));
            Block(100,50,1160,692,C(0x402d25));
            Block(106,56,1148,680,C(0xbe9761));
            Block(108,58,1144,676,Ink);
            Block(121,71,477,650,Panel);
            var pageColor=C(0xf4e7cb);
            var sienna=C(0x865326);
            var deep=C(0x163e45);
            Block(598,71,641,650,pageColor);
            Block(598,71,13,650,C(0xe1caa4));
            Block(598,71,5,650,C(0xb39064));
            Block(1234,71,5,650,C(0xe1caa4));
            // Thread and brass bands along the binding.
            Block(582,71,16,650,Ink);
            Block(589,71,2,650,C(0x9f7946));
            foreach(int y in new[]{109,135,633,659})
            {
                Block(577,y,29,10,C(0x9c6636));
                Block(577,y,29,4,Gold);
            }
            Label("N Y T H E R R A     /     R A N K   "+Book.Rank,160,99,393,26,16,Aqua,TextAnchor.MiddleLeft,true);
            Label("Grimoire",158,127,278,59,44,Paper,TextAnchor.MiddleLeft,true);
            Label($"{Book.Used} / {Book.Capacity} bound",388,137,162,46,20,Gold,TextAnchor.MiddleRight,true);
            for(int i=0;i<Grimoire.PageCount;i++)
            {
                var entry=(Page)i;
                bool known=Book.Knows(entry),selected=entry==page;
                var row=Button("",154,202+70*i,404,64,()=>ShowLeaf(entry));
                row.name="Page "+entry;
                row.navigation=new UnityEngine.UI.Navigation { mode=UnityEngine.UI.Navigation.Mode.None };
                row.colors=Colors(selected?C(0x275660):C(0x112e39),C(0x346974));
                var r=row.transform;
                Block(0,0,4,64,selected?Gold:C(0x2b505a),r);
                Label($"{i+1:00}",12,0,47,64,18,selected?Gold:Muted,TextAnchor.MiddleCenter,true,r);
                Label(Titles[i],68,5,268,32,22,known?Paper:Muted,TextAnchor.MiddleLeft,true,r);
                Label(Sources[i],69,35,278,23,16,known?Aqua:Muted,TextAnchor.MiddleLeft,false,r);
                string state=Book.Bound(entry)?"BOUND":known?(entry==Page.Record?"NOTE":"READY"):"HINT";
                Label(state,314,0,72,64,16,Book.Bound(entry)?Gold:known?Aqua:Muted,TextAnchor.MiddleRight,true,r);
            }
            string progress=Book.Lessons==0 ? "Learn a resident’s lesson for a second slot."
                : Book.Rank==3 ? "All three lessons learned." : $"{Book.Lessons} of 3 lessons learned for rank 3.";
            Label(progress,159,640,408,50,18,Paper);

            int index=(int)page;
            bool learned=Book.Knows(page),bound=Book.Bound(page);
            Label($"F O L I O    {index+1:00}     /     {Sources[index].ToUpperInvariant()}",652,103,536,32,16,sienna,TextAnchor.MiddleLeft,true);
            Block(652,147,531,2,C(0xc5a673));
            var seal=Box("Folio seal",panel,1056,156,128,128).gameObject.AddComponent<FolioSeal>();
            seal.raycastTarget=false;
            seal.leaf=page;
            Label(Titles[index],649,171,390,100,40,deep,TextAnchor.MiddleLeft,true);
            Label(Reading(page),652,292,528,196,24,Ink,TextAnchor.UpperLeft);
            Block(652,483,531,2,C(0xc5a673));
            if(page==Page.Record && learned)
            {
                Label("IN THE MARGIN",652,505,530,30,17,sienna,TextAnchor.MiddleLeft,true);
                Label(RecordNote(),652,544,530,124,22,deep,TextAnchor.UpperLeft);
            }
            else if(!learned)
            {
                Label("FIELD NOTE",652,510,530,32,17,sienna,TextAnchor.MiddleLeft,true);
                Label(page==Page.Record?"A journal note takes no slot.":"Return here after the lesson to bind this page.",652,551,530,88,22,deep,TextAnchor.UpperLeft);
            }
            else
            {
                Label(Effect(page),652,501,535,43,27,deep,TextAnchor.MiddleLeft,true);
                Label(page==Page.Homeward && !bound ? "Replaces any bound Bell or Ferry. Both stay learned."
                    : "Active only while bound. Unbinding keeps the lesson.",652,550,538,52,19,Ink,TextAnchor.UpperLeft);
                string reason=Book.Blocked(page);
                if(reason=="")
                {
                    string action=bound?"Unbind page":page==Page.Homeward?"Weave pages":"Bind page";
                    var b=Button(action,652,615,235,61,BindLeaf,false,22);
                    b.colors=Colors(deep,C(0x24626b));
                    b.navigation=new UnityEngine.UI.Navigation { mode=UnityEngine.UI.Navigation.Mode.None };
                }
                else Label(reason,652,610,532,65,21,sienna,TextAnchor.MiddleLeft,true);
            }
            var close=Button("Close book",1046,746,207,46,ShowHud);
            close.navigation=new UnityEngine.UI.Navigation { mode=UnityEngine.UI.Navigation.Mode.None };
            string controls=trackedHead?"Point and press the trigger to select.     /     Y    Recenter     /     B    Close"
                :"1–6    Select page        /        Enter    Bind or unbind        /        Esc    Close";
            Label(controls,155,746,878,46,19,Paper);
        }
    }
}
