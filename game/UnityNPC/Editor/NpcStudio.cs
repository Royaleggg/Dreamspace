using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Dreamspace.Npcs.Editor
{
    public sealed class NpcStudio : EditorWindow
    {
        NpcMemory memory;
        NpcPreview preview;
        NpcDialogue chat;
        string selection = "sera";
        float yaw;
        Image figure;
        ScrollView roster;
        VisualElement panel;
        Label counter;
        Texture2D portraits;
        static Color Ink => new Color32(8,24,32,255);
        static Color Teal => new Color32(18,50,58,255);
        static Color Mint => new Color32(122,218,202,255);
        static Color Gold => new Color32(245,201,125,255);
        static Color Paper => new Color32(242,239,222,255);

        [MenuItem("Dreamspace/People of Nytherra")]
        public static void ShowStudio()
        {
            var w = GetWindow<NpcStudio>("People of Nytherra");
            w.minSize = new Vector2(860,570);
            w.Show();
        }

        static Label Title(string t, int size, Color color)
        {
            var l = new Label(t) { enableRichText = false };
            var s = l.style;
            s.color = color;
            s.fontSize = size;
            s.marginTop = 4;
            s.marginBottom = 8;
            s.whiteSpace = WhiteSpace.Normal;
            s.flexShrink = 0;
            return l;
        }

        static Button Action(string t, System.Action a)
        {
            var b = new Button(a) { text = t };
            var s = b.style;
            s.paddingLeft = s.paddingRight = 12;
            s.paddingTop = s.paddingBottom = 8;
            s.marginTop = s.marginBottom = 3;
            s.unityTextAlign = TextAnchor.MiddleLeft;
            s.whiteSpace = WhiteSpace.Normal;
            s.fontSize = 14;
            s.flexShrink = 0;
            s.color = Paper;
            s.backgroundColor = Teal;
            s.borderTopWidth = s.borderRightWidth = s.borderBottomWidth = 0;
            s.borderLeftWidth = 2;
            s.borderLeftColor = (Color)new Color32(41,102,108,255);
            b.RegisterCallback<MouseEnterEvent>(_=>{s.color=Gold; s.borderLeftColor=Gold;});
            b.RegisterCallback<MouseLeaveEvent>(_=>{s.color=Paper; s.borderLeftColor=Mint;});
            return b;
        }

        public void CreateGUI()
        {
            preview?.Dispose();
            preview = new NpcPreview();
            memory ??= new NpcMemory();
            portraits = AssetDatabase.LoadAssetAtPath<Texture2D>("Packages/com.dreamspace.npcs/Editor/Art/Portraits.png");
            var root = rootVisualElement;
            root.Clear();
            root.style.backgroundColor = Ink;
            var bar = new VisualElement();
            bar.style.flexDirection = FlexDirection.Row;
            bar.style.paddingTop = 9;
            bar.style.paddingLeft = bar.style.paddingRight = 16;
            bar.style.paddingBottom = 8;
            var title = Title("D R E A M S P A C E     /     NYTHERRA",16,Gold);
            title.style.flexGrow = 1;
            bar.Add(title);
            counter = Title("",13,Mint);
            bar.Add(counter);
            bar.Add(Action("New simulation",()=>{memory = new NpcMemory(); Select("sera");}));
            root.Add(bar);
            var body = new VisualElement();
            body.style.flexGrow = 1;
            body.style.flexDirection = FlexDirection.Row;
            root.Add(body);
            roster = new ScrollView();
            roster.style.width = 196;
            roster.style.flexShrink = 0;
            body.Add(roster);
            foreach(var npc in NpcRoster.All)
            {
                var row = Action(npc.Name,()=>Select(npc.Id));
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.paddingLeft = 5;
                row.style.fontSize = 13;
                row.style.minHeight = 46;
                row.text = "";
                if (portraits && npc.Portrait >= 0)
                {
                    int i = npc.Portrait;
                    var face = new Image { image = portraits,
                        uv = new Rect(.25f*(i%4),.25f*(3-i/4),.25f,.25f) };
                    face.style.width = face.style.height = 34;
                    face.style.marginRight = 7;
                    row.Add(face);
                }
                var name = new Label(npc.Name);
                name.style.whiteSpace = WhiteSpace.Normal;
                name.style.flexShrink = 1;
                row.Add(name);
                roster.Add(row);
            }
            var stage = new VisualElement();
            stage.style.backgroundColor = new Color(.022f,.094f,.108f);
            stage.style.width = Length.Percent(29);
            stage.style.paddingTop = 12;
            stage.style.paddingBottom = 20;
            stage.style.marginLeft = 10;
            figure = new Image {scaleMode = ScaleMode.ScaleToFit};
            figure.style.flexGrow = 1;
            figure.style.flexBasis = 0;
            figure.style.width = Length.Percent(100);
            stage.Add(figure);
            var turn = new Slider(-180,180);
            turn.style.marginLeft = turn.style.marginRight = 24;
            turn.RegisterValueChangedCallback(e=>{yaw = e.newValue; RenderFigure();});
            stage.Add(turn);
            var spin = Title("Rotate model",12,Mint);
            spin.style.unityTextAlign = TextAnchor.MiddleCenter;
            stage.Add(spin);
            body.Add(stage);
            panel = new ScrollView();
            panel.style.flexGrow = 1;
            panel.style.flexBasis = 0;
            panel.style.paddingLeft = panel.style.paddingRight = 15;
            body.Add(panel);
            Select(selection);
        }

        void RenderFigure() => figure.image = preview.Render(selection,420,710,yaw);

        void Select(string id)
        {
            selection = id;
            chat = new NpcDialogue(id,"Traveler",memory,DateTime.Now);
            RenderFigure();
            Paint();
        }

        void Paint()
        {
            panel.Clear();
            ((ScrollView)panel).scrollOffset = Vector2.zero;
            var person = chat.Speaker;
            var time = DateTime.Now;
            int decisions = memory.flags.Count;
            counter.text = $"Local simulation   /   {decisions} {(decisions == 1 ? "decision" : "decisions")}    ";
            panel.Add(Title(person.Role.ToUpperInvariant(),13,Mint));
            panel.Add(Title(person.Name,29,Gold));
            var shift = person.Opens == person.Closes ? "All day" :
                $"{person.Opens:00}:00 – {person.Closes:00}:00   {(person.OpenAt(time) ? "On duty" : "Off duty")}";
            panel.Add(Title($"Trust {memory.Trust(selection):+0;-0;0}    /    {shift}",13,Paper));
            var rumor = memory.LatestRumor(selection);
            if (rumor != "") panel.Add(Title("Rumor   /   " + rumor,14,Gold));
            if (chat.Current?.Id == "start") panel.Add(Title(chat.Greeting,15,Mint));
            if (chat.News != "") panel.Add(Title("The Dreamspace Chronicle   /   " + chat.News,14,Gold));
            if (!chat.Ended)
            {
                panel.Add(Title(chat.Line,18,Paper));
                foreach(var option in chat.Options)
                    panel.Add(Action(option.Text,()=>{if(chat.Choose(option))Paint();}));
            }
            else panel.Add(Action("Talk again",()=>Select(selection)));
            var log = memory.History(selection);
            if(log.Count == 0) return;
            panel.Add(Title("MEMORIES   /   "+log.Count,12,Mint));
            for(int i=log.Count-1;i>=0;i--) panel.Add(Title(log[i],14,Paper));
        }

        void OnDisable() { preview?.Dispose(); preview = null; }
    }
}
