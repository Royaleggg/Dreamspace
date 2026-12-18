using Dreamspace.Npcs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dreamspace.Player
{
    public sealed partial class Guardian
    {
        // Rehearsal only. The guest index is shared with Tab and the editor's roster.
        const int ResidentsPerPage = 8;
        bool directoryOpen;
        int directoryPage;
        int DirectoryPages => (NpcRoster.All.Count + ResidentsPerPage - 1) / ResidentsPerPage;

        void ResidentShortcuts()
        {
            Button("B    Blacksmith  ·  Borim",1080,79,254,48,MeetBlacksmith,true,18);
            Button("R    Residents",1080,133,254,48,OpenDirectory);
            Button("Tab    Next resident",1080,187,254,48,()=>PreviewNpc(guestIndex+1));
        }

        void MeetBlacksmith()
        {
            for(int i=0;i<NpcRoster.All.Count;i++)
                if(NpcRoster.All[i].Id=="bor"){PreviewNpc(i);return;}
        }

        void OpenDirectory() => ShowDirectory(guestIndex/ResidentsPerPage);

        void ShowDirectory(int page)
        {
            if(!rehearsal || trackedHead || InCreator || speaker)return;
            directoryOpen=true;
            directoryPage=(page+DirectoryPages)%DirectoryPages;
            Clear(true);
            Art(valley,0,0,1360,800,C(0x80afb9,.32f));
            Block(166,48,1028,704,C(0x071821,.98f));
            Block(166,48,1028,3,Gold);
            int total=NpcRoster.All.Count;
            int start=directoryPage*ResidentsPerPage;
            int end=Mathf.Min(total,start+ResidentsPerPage);
            Label($"R E S I D E N T S     /     {start+1:00} – {end:00}   OF   {total}",208,75,450,23,15,Aqua);
            Label("People of Nytherra",206,100,510,56,39,Paper,TextAnchor.MiddleLeft,true);
            Button("B    Blacksmith  ·  Borim",733,96,253,50,MeetBlacksmith,true,18);
            Button("Esc    Close",998,96,154,50,ShowHud);
            Label($"Choose a resident or press 1–{end-start}. Press E to talk when you return.",208,165,936,30,18,Muted);

            for(int i=start;i<end;i++)
            {
                int index=i;
                int key=i-start;
                float x=208+(key%2)*478;
                float y=214+(key/2)*101;
                var npc=NpcRoster.All[i];
                bool selected=guestIndex==i;
                var row=Button("",x,y,466,90,()=>PreviewNpc(index));
                row.name="Resident "+npc.Name;
                if(selected)row.colors=Colors(C(0x244b50),C(0x32636a));
                var rect=row.transform;
                Block(0,0,4,90,selected?Gold:C(0x34616b),rect);
                Block(19,23,44,44,selected?Gold:Panel,rect);
                Label((key+1).ToString(),19,23,44,44,22,selected?Ink:Aqua,TextAnchor.MiddleCenter,true,rect);
                Label(npc.Name,81,12,266,35,24,selected?Gold:Paper,TextAnchor.MiddleLeft,true,rect);
                Label(npc.Role,82,48,360,28,18,Muted,TextAnchor.MiddleLeft,false,rect);
                if(selected)Label("CURRENT",348,16,97,26,14,Gold,TextAnchor.MiddleRight,true,rect);
            }

            Block(208,632,944,1,C(0x31505a));
            Button("‹    Previous",208,660,166,52,()=>ShowDirectory(directoryPage-1));
            Button("Next    ›",986,660,166,52,()=>ShowDirectory(directoryPage+1));
            for(int i=0;i<DirectoryPages;i++)
            {
                int target=i;
                float x=680-DirectoryPages*32+i*64+4;
                Button((i+1).ToString(),x,660,56,52,()=>ShowDirectory(target),directoryPage==i);
            }
            Label("Left / right arrow keys to turn pages",419,716,522,23,15,Muted,TextAnchor.MiddleCenter);
        }

        // Consume movement, look and dialogue input while browsing. Only selection replaces the guest.
        bool ReadDirectory(Keyboard keys)
        {
            if(keys==null)return directoryOpen;
            if(keys.bKey.wasPressedThisFrame){MeetBlacksmith();return true;}
            if(keys.rKey.wasPressedThisFrame)
            {
                if(directoryOpen)ShowHud();else OpenDirectory();
                return true;
            }
            if(!directoryOpen)return false;
            if(keys.escapeKey.wasPressedThisFrame)ShowHud();
            else if(keys.tabKey.wasPressedThisFrame)PreviewNpc(guestIndex+1);
            else if(keys.leftArrowKey.wasPressedThisFrame)ShowDirectory(directoryPage-1);
            else if(keys.rightArrowKey.wasPressedThisFrame)ShowDirectory(directoryPage+1);
            else
            {
                int start=directoryPage*ResidentsPerPage;
                for(int i=0;i<ResidentsPerPage && start+i<NpcRoster.All.Count;i++)
                {
                    if(!keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)continue;
                    PreviewNpc(start+i);
                    break;
                }
            }
            return true;
        }
    }
}
