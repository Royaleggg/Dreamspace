using System;
using System.Collections.Generic;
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
        ScrollView roster, panel;
        TextField search;
        Button clear;
        Label counter, resultCount, noMatches, actorId, angle;
        Texture2D portraits;
        readonly Dictionary<string, Button> rows = new Dictionary<string, Button>();
        string firstMatch;

        static Color Ink => new Color32(9, 24, 35, 255);
        static Color Slate => new Color32(14, 36, 48, 255);
        static Color Teal => new Color32(19, 53, 63, 255);
        static Color Selected => new Color32(26, 74, 81, 255);
        static Color Line => new Color32(45, 77, 85, 255);
        static Color Muted => new Color32(166, 191, 192, 255);
        static Color Mint => new Color32(130, 221, 201, 255);
        static Color Gold => new Color32(242, 202, 133, 255);
        static Color Paper => new Color32(246, 240, 221, 255);

        [MenuItem("Dreamspace/People of Nytherra")]
        public static void ShowStudio()
        {
            var w = GetWindow<NpcStudio>("People of Nytherra");
            w.minSize = new Vector2(860, 570);
            w.Show();
        }

        static VisualElement Row()
        {
            var element = new VisualElement();
            element.style.flexDirection = FlexDirection.Row;
            element.style.alignItems = Align.Center;
            element.style.flexShrink = 0;
            return element;
        }

        static void Inset(VisualElement element, int x, int y)
        {
            var s = element.style;
            s.paddingLeft = s.paddingRight = x;
            s.paddingTop = s.paddingBottom = y;
        }

        static Label Title(string text, int size, Color color, FontStyle weight = FontStyle.Normal)
        {
            var label = new Label(text) { enableRichText = false, pickingMode = PickingMode.Ignore };
            var s = label.style;
            s.color = color;
            s.fontSize = size;
            s.unityFontStyleAndWeight = weight;
            s.marginLeft = s.marginRight = s.marginTop = s.marginBottom = 0;
            Inset(label, 0, 0);
            s.whiteSpace = WhiteSpace.Normal;
            s.flexShrink = 0;
            return label;
        }

        static Button Action(string text, System.Action handler, bool compact = false)
        {
            var button = new Button(handler) { text = text, enableRichText = false };
            var s = button.style;
            Inset(button, compact ? 9 : 12, compact ? 6 : 8);
            s.marginLeft = s.marginRight = 0;
            s.marginTop = s.marginBottom = 2;
            s.unityTextAlign = TextAnchor.MiddleLeft;
            s.whiteSpace = WhiteSpace.Normal;
            s.fontSize = compact ? 12 : 14;
            s.flexShrink = 0;
            s.color = Paper;
            s.backgroundImage = StyleKeyword.None;
            s.backgroundColor = Teal;
            s.borderTopWidth = s.borderRightWidth = s.borderBottomWidth = 0;
            s.borderLeftWidth = 2;
            s.borderLeftColor = Line;
            s.borderTopLeftRadius = s.borderBottomLeftRadius = 0;
            button.RegisterCallback<MouseEnterEvent>(_ => { s.backgroundColor = Selected; s.borderLeftColor = Gold; });
            button.RegisterCallback<MouseLeaveEvent>(_ => { s.backgroundColor = Teal; s.borderLeftColor = Line; });
            return button;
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
            var layout = new VisualElement();
            layout.style.flexGrow = 1;
            layout.style.minHeight = 0;
            root.Add(layout);
            layout.Add(Header());

            var body = Row();
            body.style.alignItems = Align.Stretch;
            body.style.flexGrow = 1;
            body.style.flexBasis = 0;
            body.style.minHeight = 0;
            layout.Add(body);
            body.Add(Directory());
            body.Add(Stage());
            panel = new ScrollView(ScrollViewMode.Vertical);
            panel.style.flexGrow = 1;
            panel.style.flexBasis = 0;
            panel.style.minWidth = 0;
            Inset(panel.contentContainer, 16, 15);
            body.Add(panel);
            layout.RegisterCallback<KeyDownEvent>(OnShortcut, TrickleDown.TrickleDown);
            Select(selection, true);
        }

        VisualElement Header()
        {
            var bar = Row();
            Inset(bar, 15, 9);
            bar.style.backgroundColor = Slate;
            bar.style.borderBottomWidth = 1;
            bar.style.borderBottomColor = Line;
            var title = Title("DREAMSPACE    /    People of Nytherra", 16, Gold, FontStyle.Bold);
            title.style.flexGrow = 1;
            bar.Add(title);
            var smith = Action("Meet Borim  ·  Blacksmith", () => Select("bor", true), true);
            smith.name = "meet-borim";
            smith.style.color = Gold;
            smith.style.unityFontStyleAndWeight = FontStyle.Bold;
            smith.tooltip = "Jump to Borim Firebeard and learn to forge the Ferryman’s Bell.";
            bar.Add(smith);
            counter = Title("", 12, Mint);
            counter.style.marginLeft = counter.style.marginRight = 15;
            bar.Add(counter);
            var reset = Action("New simulation", () => { memory = new NpcMemory(); Select("sera", true); }, true);
            reset.tooltip = "Start over in this window. Your saved game stays intact.";
            bar.Add(reset);
            return bar;
        }

        VisualElement Directory()
        {
            var side = new VisualElement();
            side.style.width = Length.Percent(25);
            side.style.minWidth = 226;
            side.style.maxWidth = 315;
            side.style.flexShrink = 0;
            side.style.borderRightWidth = 1;
            side.style.borderRightColor = Line;

            var tools = new VisualElement();
            Inset(tools, 11, 11);
            tools.style.flexShrink = 0;
            tools.Add(Title("Search name or profession", 14, Paper, FontStyle.Bold));
            var finder = Row();
            finder.style.marginTop = finder.style.marginBottom = 5;
            search = new TextField { name = "resident-search", tooltip = "Try Borim, healer, smith or fisher. Press Enter to open the first match." };
            search.style.flexGrow = 1;
            search.style.flexBasis = 0;
            search.style.minWidth = 0;
            search.style.marginLeft = 0;
            search.style.fontSize = 14;
            search.style.height = 29;
            var input = search.Q<VisualElement>(className: "unity-text-input");
            if (input != null)
            {
                input.style.backgroundColor = Slate;
                input.style.color = Paper;
                input.style.paddingLeft = 7;
                input.style.borderTopColor = input.style.borderBottomColor =
                    input.style.borderLeftColor = input.style.borderRightColor = Mint;
            }
            search.RegisterValueChangedCallback(_ => Filter());
            finder.Add(search);
            clear = Action("Clear", () => { search.value = ""; search.Focus(); }, true);
            clear.tooltip = "Show every resident (Esc)";
            finder.Add(clear);
            tools.Add(finder);
            resultCount = Title("", 12, Mint);
            tools.Add(resultCount);
            side.Add(tools);
            roster = new ScrollView(ScrollViewMode.Vertical);
            roster.style.flexGrow = 1;
            roster.style.minHeight = 0;
            side.Add(roster);
            rows.Clear();
            foreach (var npc in NpcRoster.All)
            {
                var row = ResidentButton(npc);
                rows.Add(npc.Id, row);
                roster.Add(row);
            }
            noMatches = Title("No matches. Try a name or trade, or clear the search.", 13, Muted);
            Inset(noMatches, 12, 10);
            roster.Add(noMatches);
            Filter();
            return side;
        }

        Button ResidentButton(NpcDefinition npc)
        {
            var row = new Button(() => Select(npc.Id)) { name = "resident-" + npc.Id, tooltip = npc.Name + "  /  " + npc.Role };
            var s = row.style;
            s.flexDirection = FlexDirection.Row;
            s.alignItems = Align.Center;
            s.flexShrink = 0;
            s.marginLeft = s.marginRight = s.marginTop = s.marginBottom = 0;
            s.backgroundImage = StyleKeyword.None;
            s.borderTopWidth = s.borderRightWidth = s.borderBottomWidth = 0;
            s.borderLeftWidth = 3;
            s.borderTopLeftRadius = s.borderBottomLeftRadius = s.borderTopRightRadius = s.borderBottomRightRadius = 0;
            Inset(row, 8, 6);
            VisualElement face;
            if (portraits && npc.Portrait >= 0)
            {
                int i = npc.Portrait;
                face = new Image { image = portraits, uv = new Rect(.25f * (i % 4), .25f * (3 - i / 4), .25f, .25f) };
            }
            else
            {
                // Residents without illustrated portraits use a monogram. Their full 3D model is still available.
                face = Title(npc.Name.Substring(0, 1), 17, Gold, FontStyle.Bold);
                face.style.unityTextAlign = TextAnchor.MiddleCenter;
                face.style.backgroundColor = Teal;
            }
            face.pickingMode = PickingMode.Ignore;
            face.style.width = face.style.height = 36;
            face.style.flexShrink = 0;
            face.style.marginRight = 9;
            row.Add(face);
            var info = new VisualElement { pickingMode = PickingMode.Ignore };
            info.style.flexGrow = 1;
            info.style.flexBasis = 0;
            info.style.minWidth = 0;
            info.Add(Title(npc.Name, 13, Paper, FontStyle.Bold));
            var role = Title(npc.Role, 12, Muted);
            role.style.marginTop = 2;
            info.Add(role);
            row.Add(info);
            row.RegisterCallback<MouseEnterEvent>(_ => Highlight(row, npc.Id, true));
            row.RegisterCallback<MouseLeaveEvent>(_ => Highlight(row, npc.Id, false));
            Highlight(row, npc.Id, false);
            return row;
        }

        void Highlight(Button row, string id, bool hover)
        {
            row.style.backgroundColor = selection == id ? Selected : hover ? Teal : Ink;
            row.style.borderLeftColor = selection == id ? Gold : hover ? Mint : Ink;
        }

        static string Aliases(string id) => id switch
        {
            "bor" => "smith blacksmith forge forging metalworker fire beard ferryman bell",
            "mara" => "doctor healer medic medicine apothecary",
            "pip" => "tavern keeper innkeeper barman barkeep",
            "sera" => "mentor teacher portal wizard",
            "van" => "runist runes teacher",
            "wood" => "lumberjack forester logger wood cutter",
            "fish" => "fisherman fisherwoman angler fishing",
            "farm" => "grower agriculture farming",
            "alch" => "brewer potions alchemy",
            "carp" => "woodworker joiner",
            "guide" => "tourist tourism",
            "cook" => "chef kitchen",
            "crier" => "pamphlets town crier flyers",
            "clerk" => "registrar bureaucracy bureaucrat",
            "press" => "reporter newspaper chronicle",
            "tess" or "cain" or "vesper" => "trader shopkeeper",
            "vela" => "council advisor adviser",
            "iss" or "less" => "ghost specter spirit forgotten castle",
            "sorel" => "priest church",
            "chronus" => "order hourglass",
            _ => ""
        };

        void Filter()
        {
            string[] terms = (search.value ?? "").Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int count = 0;
            firstMatch = null;
            foreach (var npc in NpcRoster.All)
            {
                var keys = npc.Name + " " + npc.Role + " " + npc.Id + " " + Aliases(npc.Id);
                bool show = Array.TrueForAll(terms, term => keys.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
                rows[npc.Id].style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                if (!show) continue;
                firstMatch ??= npc.Id;
                count++;
            }
            noMatches.style.display = count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            resultCount.text = terms.Length == 0 ? $"{count} residents   /   Ctrl or Cmd + F" : $"{count} of {NpcRoster.All.Count} residents";
            clear.SetEnabled(!string.IsNullOrEmpty(search.value));
            roster.scrollOffset = Vector2.zero;
        }

        void OnShortcut(KeyDownEvent e)
        {
            if (e.keyCode == KeyCode.F && (e.ctrlKey || e.commandKey))
            {
                search.Focus();
                search.SelectAll();
            }
            else if (e.target is VisualElement target && (target == search || search.Contains(target)))
            {
                if (e.keyCode == KeyCode.Escape) search.value = "";
                else if ((e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) && firstMatch != null)
                    Select(firstMatch);
                else return;
            }
            else return;
            e.StopPropagation();
        }

        VisualElement Stage()
        {
            var stage = new VisualElement();
            stage.style.backgroundColor = new Color(.022f, .094f, .108f);
            stage.style.width = Length.Percent(29);
            stage.style.flexShrink = 0;
            stage.style.paddingTop = stage.style.paddingBottom = 14;
            var heading = Title("3D PREVIEW", 11, Gold, FontStyle.Bold);
            heading.style.unityTextAlign = TextAnchor.MiddleCenter;
            stage.Add(heading);
            figure = new Image { scaleMode = ScaleMode.ScaleToFit };
            figure.style.flexGrow = 1;
            figure.style.flexBasis = 0;
            figure.style.minHeight = 0;
            figure.style.width = Length.Percent(100);
            stage.Add(figure);
            var turn = new Slider(-180, 180) { value = yaw, tooltip = "Rotate the model" };
            turn.style.marginLeft = turn.style.marginRight = 23;
            angle = Title("", 12, Mint);
            angle.style.unityTextAlign = TextAnchor.MiddleCenter;
            turn.RegisterValueChangedCallback(e => { yaw = e.newValue; RenderFigure(); });
            stage.Add(turn);
            stage.Add(angle);
            actorId = Title("", 12, Muted);
            actorId.style.marginTop = 7;
            actorId.style.unityTextAlign = TextAnchor.MiddleCenter;
            stage.Add(actorId);
            return stage;
        }

        void RenderFigure()
        {
            figure.image = preview.Render(selection, 420, 710, yaw);
            angle.text = $"Rotate model   /   {yaw:0}°";
            actorId.text = "Resident ID   /   " + selection;
        }

        void Select(string id, bool reveal = false)
        {
            selection = id;
            if (reveal) search.value = "";
            foreach (var pair in rows) Highlight(pair.Value, pair.Key, false);
            if (reveal) roster.schedule.Execute(() => roster.ScrollTo(rows[selection]));
            chat = new NpcDialogue(id, "Traveler", memory, DateTime.Now);
            RenderFigure();
            Paint();
        }

        void Note(string heading, string message)
        {
            var note = new VisualElement();
            note.style.backgroundColor = Slate;
            note.style.marginBottom = 10;
            note.style.flexShrink = 0;
            Inset(note, 11, 8);
            note.Add(Title(heading, 11, Gold, FontStyle.Bold));
            var text = Title(message, 14, Paper);
            text.style.marginTop = 3;
            note.Add(text);
            panel.Add(note);
        }

        void Paint()
        {
            panel.Clear();
            panel.scrollOffset = Vector2.zero;
            var person = chat.Speaker;
            var time = DateTime.Now;
            int decisions = memory.flags.Count;
            counter.text = $"Local simulation   /   {decisions} {(decisions == 1 ? "decision" : "decisions")}";
            panel.Add(Title(person.Name, 27, Gold, FontStyle.Bold));
            panel.Add(Title(person.Role, 15, Paper));
            var stats = Title($"Trust {memory.Trust(selection):+0;-0;0}    /    Visits {memory.Visits(selection)}", 13, Mint);
            stats.style.marginTop = 9;
            panel.Add(stats);
            var shift = person.Opens == person.Closes ? "Available all day" :
                $"{person.Opens:00}:00 – {person.Closes:00}:00   /   {(person.OpenAt(time) ? "On duty" : "Off duty")}";
            var hours = Title(shift, 13, Muted);
            hours.style.marginTop = 3;
            hours.style.marginBottom = 14;
            panel.Add(hours);

            var rumor = memory.LatestRumor(selection);
            if (rumor != "") Note("RUMOR", rumor);
            if (chat.News != "") Note("THE DREAMSPACE CHRONICLE", chat.News);
            if (chat.Current?.Id == "start")
            {
                var greeting = Title(chat.Greeting, 15, Mint, FontStyle.Italic);
                greeting.style.marginBottom = 8;
                panel.Add(greeting);
            }
            if (!chat.Ended)
            {
                var line = Title(chat.Line, 17, Paper);
                line.style.marginBottom = 12;
                panel.Add(line);
                var current = chat;
                foreach (var option in current.Options)
                    panel.Add(Action(option.Text, () => { if (chat == current && current.Choose(option)) Paint(); }));
            }
            else panel.Add(Action("Talk again", () => Select(selection)));

            var log = memory.History(selection);
            if (log.Count == 0) return;
            var history = Title("MEMORIES    /    " + log.Count, 12, Mint, FontStyle.Bold);
            history.style.marginTop = 17;
            panel.Add(history);
            for (int i = log.Count - 1; i >= 0; i--)
            {
                var entry = Title(log[i], 14, Paper);
                entry.style.marginTop = 10;
                panel.Add(entry);
            }
        }

        void OnDisable() { preview?.Dispose(); preview = null; }
    }
}
