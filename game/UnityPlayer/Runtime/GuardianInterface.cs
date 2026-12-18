using System;
using Dreamspace.Npcs;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UButton=UnityEngine.UI.Button;
using UImage=UnityEngine.UI.Image;
using UText=UnityEngine.UI.Text;
using ModelDetail=Dreamspace.Npcs.NpcAppearance.ModelDetail;

namespace Dreamspace.Player
{
    public sealed partial class Guardian
    {
        Canvas ui;
        GameObject events;
        RectTransform panel;
        Font font;
        UText hint, notice;
        Texture valley;
        float editY;
        int section;
        bool changed;
        static Color C(int rgb,float alpha=1){var c=TravelerRig.ColorOf(rgb);c.a=alpha;return c;}
        static Color Ink => C(0x071821);
        static Color Panel => C(0x0d232f);
        static Color Paper => C(0xf7ecd8);
        static Color Gold => C(0xf7cb82);
        static Color Aqua => C(0x82dfd1);
        static Color Muted => C(0xa1bfc2);
        static Color Tile => C(0x173845);

        void SetupInterface()
        {
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            valley=Resources.Load<Texture2D>("DreamspaceValley");
            ui=new GameObject("Dreamspace • Interface",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            ui.renderMode=RenderMode.ScreenSpaceOverlay;
            ui.sortingOrder=90;
            if(!EventSystem.current)events=new GameObject("Dreamspace • Input",typeof(EventSystem),typeof(InputSystemUIInputModule));
            Resize();
        }

        void Resize()
        {
            if(!trackedHead)ui.scaleFactor=Mathf.Max(.1f,Mathf.Min(Screen.width/1360f,Screen.height/800f));
            if(rehearsal && !trackedHead && !InCreator && !directoryOpen && !BookOpen) RefreshDetailPanel();
        }
        RectTransform Box(string label,Transform parent,float x,float y,float w,float h)
        {
            var rt=new GameObject(label,typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(0,1);
            rt.anchoredPosition=new Vector2(x,-y);
            rt.sizeDelta=new Vector2(w,h);
            return rt;
        }
        RectTransform Block(float x,float y,float w,float h,Color color,Transform parent=null)
        {
            var rt=Box("Background",parent?parent:panel,x,y,w,h);
            var fill=rt.gameObject.AddComponent<UImage>();
            fill.color=color;fill.raycastTarget=false;
            return rt;
        }
        UText Label(string t,float x,float y,float w,float h,int px,Color color,
            TextAnchor align=TextAnchor.MiddleLeft,bool bold=false,Transform parent=null)
        {
            var label=Box("Text",parent?parent:panel,x,y,w,h).gameObject.AddComponent<UText>();
            label.font=font;label.text=t;label.fontSize=px;label.alignment=align;
            label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            label.color=color;label.supportRichText=false;label.raycastTarget=false;
            label.resizeTextForBestFit=true;label.resizeTextMinSize=12;label.resizeTextMaxSize=px;
            return label;
        }
        void Art(Texture texture,float x,float y,float w,float h,Color c)
        {
            var r=Box("Artwork",panel,x,y,w,h).gameObject.AddComponent<RawImage>();
            r.texture=texture;r.color=c;r.raycastTarget=false;
        }
        UButton Button(string t,float x,float y,float w,float h,Action action,bool hot=false,int px=19)
        {
            var box=Block(x,y,w,h,Color.white);
            box.name=t;
            var b=box.gameObject.AddComponent<UButton>();
            b.targetGraphic=box.GetComponent<UImage>();b.targetGraphic.raycastTarget=true;
            b.colors=Colors(hot?Gold:Tile,hot?C(0xffe1a9):C(0x286171));
            b.onClick.AddListener(()=>action());
            Label(t,7,0,w-14,h,px,hot?Ink:Paper,TextAnchor.MiddleCenter,hot,box);
            return b;
        }
        ColorBlock Colors(Color baseColor,Color highlight)
        {
            var color=ColorBlock.defaultColorBlock;
            color.normalColor=baseColor;color.selectedColor=highlight;
            color.highlightedColor=highlight;color.pressedColor=Aqua;color.fadeDuration=.09f;
            return color;
        }
        void Clear(bool full)
        {
            ClearRemark();
            remark=null;
            detailPanel=null;
            for(int i=ui.transform.childCount-1;i>=0;i--)
            {
                var old=ui.transform.GetChild(i).gameObject;old.SetActive(false);Destroy(old);
            }
            panel=Box("Dreamspace",ui.transform,0,0,1360,800);
            panel.pivot=panel.anchorMin=panel.anchorMax=Vector2.one*.5f;
            panel.anchoredPosition=Vector2.zero;
            if(trackedHead)PlaceMirror();
            if(full)
            {
                if(trackedHead)Block(0,0,1360,800,Ink);
                else Block(-5000,-5000,11360,10800,Ink);
            }
            hint=null;notice=null;
        }

        ModelDetail borimDetail;
        NpcAppearance smith;
        RectTransform detailPanel;
        UText detailStatus;
        readonly UButton[] detailButtons=new UButton[4];

        void RefreshDetailPanel()
        {
            if(!guest || guest.Id!="bor" || (speaker && speaker!=guest))
            {
                if(detailPanel && detailPanel.gameObject.activeSelf)detailPanel.gameObject.SetActive(false);
                return;
            }
            // PreviewNpc may replace the guest without rebuilding the HUD.
            if(!smith || !smith.isActiveAndEnabled)
            {
                smith=guest.GetComponentInChildren<NpcAppearance>();
                if(smith)smith.SetModelDetail(borimDetail,View);
            }
            if(!smith || smith.ActiveDetail==ModelDetail.Auto)return;
            if(!detailPanel)
            {
                detailPanel=Block(speaker?966:26,speaker?694:118,354,90,C(0x081a22,.96f));
                Label("Borim    /    Model detail",14,5,224,30,17,Paper,TextAnchor.MiddleLeft,true,detailPanel);
                detailStatus=Label("",232,5,108,30,16,Aqua,TextAnchor.MiddleRight,false,detailPanel);
                void Add(ModelDetail mode,string title,float x,float w)
                {
                    var b=Button(title,x,40,w,38,()=>ChooseDetail(mode),false,16);
                    b.name="Borim detail "+title;
                    b.transform.SetParent(detailPanel,false);
                    detailButtons[(int)mode]=b;
                }
                Add(ModelDetail.Auto,"Auto",12,70);
                Add(ModelDetail.High,"High",87,68);
                Add(ModelDetail.Balanced,"Balanced",160,109);
                Add(ModelDetail.Low,"Low",274,68);
                ChooseDetail(borimDetail);
            }
            if(!detailPanel.gameObject.activeSelf)detailPanel.gameObject.SetActive(true);
            UpdateDetailStatus();
        }

        void ChooseDetail(ModelDetail mode)
        {
            borimDetail=mode;
            if(smith)smith.SetModelDetail(mode,View);
            for(int i=0;i<detailButtons.Length;i++)
            {
                var b=detailButtons[i];
                bool selected=i==(int)mode;
                b.colors=selected?Colors(Gold,C(0xffe1a9)):Colors(Tile,C(0x286171));
                b.GetComponentInChildren<UText>().color=selected?Ink:Paper;
            }
            UpdateDetailStatus();
        }

        void UpdateDetailStatus()
        {
            if(!smith)return;
            detailStatus.text=smith.ActiveDetail switch
            {
                ModelDetail.High=>"High",
                ModelDetail.Balanced=>"Balanced",
                ModelDetail.Low=>"Low",
                _=>""
            };
        }
        void Row(string title,string[] choices,int index,Action<int> select)
        {
            float y=editY;
            Label(title,60,y,171,48,19,Muted);
            var txt=Label(choices[index],290,y,244,48,22,Paper,TextAnchor.MiddleCenter);
            void Next(int dir){
                index=(index+dir+choices.Length)%choices.Length;
                txt.text=choices[index];select(index);changed=true;
            }
            Button("‹",233,y,46,46,()=>Next(-1),false,29);
            Button("›",545,y,46,46,()=>Next(1),false,29);
            editY+=section==0?54:58;
        }
        void Palette(string title,int[] colors,int value,Action<int> select)
        {
            float y=editY;
            Label(title,60,y,145,45,18,Muted);
            var border=Block(178+42*value,y+2,40,40,Gold);
            for(int i=0;i<colors.Length;i++)
            {
                int n=i;
                var b=Button("",182+i*42,y+6,32,32,()=>{
                    border.anchoredPosition=new Vector2(178+n*42,-y-2);select(n);changed=true;
                });
                b.colors=Colors(C(colors[i]),Color.Lerp(C(colors[i]),Color.white,.2f));
            }
            editY+=54;
        }
        void Range(string title,float value,Action<float> select)
        {
            float y=editY;
            Label(title,60,y,164,40,18,Muted);
            var tr=Box(title,panel,236,y,291,40);
            tr.gameObject.AddComponent<UImage>().color=Color.clear;
            Block(0,18,291,4,C(0x325663),tr);
            var track=Box("Track",tr,8,0,275,40);
            var handle=Block(0,0,14,26,Gold,track);
            handle.pivot=Vector2.one*.5f;
            handle.sizeDelta=new Vector2(14,-14);
            handle.anchoredPosition=Vector2.zero;
            var s=tr.gameObject.AddComponent<Slider>();s.handleRect=handle;
            s.targetGraphic=handle.GetComponent<UImage>();
            var txt=Label(Mathf.RoundToInt(value*100).ToString(),535,y,52,40,18,Gold,TextAnchor.MiddleRight);
            s.value=value;
            s.onValueChanged.AddListener(v=>{select(v);changed=true;txt.text=Mathf.RoundToInt(v*100).ToString();});
            editY+=46;
        }
        UText info, identity, benefit;
        void RefreshProfile()
        {
            if(!identity)return;
            var a=Profile;
            identity.text=Traveler.Races[a.race]+"   /   "+Traveler.Schools[a.school];
            string trait=a.race==3?Traveler.Elements[a.element]+" scales":Traveler.Traits[a.race];
            info.text=FormattableString.Invariant($"{a.Height:F2} m    •    {trait}");
            benefit.text="Tradition    /    "+Traveler.Gifts[a.school];
        }

        void ShowCreator(int page)
        {
            section=page;
            Clear(true);
            var a=Profile;
            faceOnly=page==1||page==2;
            Art(valley,0,0,1360,800,C(0x80afb9,.34f));
            Block(32,28,590,744,C(0x071821,.97f));
            Block(59,53,41,3,Gold);
            Label("D R E A M S P A C E     /     N Y T H E R R A",114,41,470,26,15,Gold);
            Label("Create your guardian",58,76,525,56,41,Paper,TextAnchor.MiddleLeft,true);
            string[] tabs={"01   Origin","02   Face","03   Details","04   Outfit"};
            for(int i=0;i<4;i++){
                int j=i;Button(tabs[i],60+135*i,153,126,46,()=>ShowCreator(j),page==i,17);
            }
            editY=212;
            if(page==0)
            {
                Label("Name",60,editY,140,48,19,Muted);
                var field=Block(233,editY,358,46,Tile);
                field.GetComponent<UImage>().raycastTarget=true;
                var text=Label("",14,0,328,46,21,Paper,TextAnchor.MiddleLeft,false,field);
                text.resizeTextForBestFit=false;
                var input=field.gameObject.AddComponent<InputField>();
                input.textComponent=text; input.characterLimit=20;
                input.text=a.name;input.onValueChanged.AddListener(v=>a.name=v);
                if(trackedHead)Button("Type",506,editY,85,46,NamePad);
                editY+=60;
                Row("Ancestry",Traveler.Races,a.race,v=>{a.race=v;ShowCreator(0);});
                Row("Starting class",Traveler.Schools,a.school,v=>a.school=v);
                Row("Body type",new[]{"Neutral","Feminine","Masculine"},a.frame,v=>a.frame=v);
                Range("Height",a.size,v=>a.size=v);
                Range("Build",a.build,v=>a.build=v);
                Palette("Skin",Traveler.Tones,a.skin,v=>a.skin=v);
                Range("Skin tone",a.tone,v=>a.tone=v);
                if(a.race==3)Row("Element",Traveler.Elements,a.element,v=>a.element=v);
            }
            else if(page==1)
            {
                Row("Face shape",new[]{"Oval","Round","Square","Heart"},a.shape,v=>a.shape=v);
                Range("Chin",a.chin,v=>a.chin=v);
                Range("Eye size",a.eyes,v=>a.eyes=v);
                Range("Eye spacing",a.span,v=>a.span=v);
                Range("Brows",a.brow,v=>a.brow=v);
                Range("Nose",a.nose,v=>a.nose=v);
                Range("Mouth",a.mouth,v=>a.mouth=v);
                Range(a.race==3?"Horns":"Ears",a.ears,v=>a.ears=v);
                Palette("Iris",Traveler.Irises,a.iris,v=>a.iris=v);
            }
            else if(page==2)
            {
                Row("Hair",new[]{"Shaved","Short","Long","Bun","Spiked"},a.style,v=>a.style=v);
                Row("Beard",new[]{"None","Short","Long"},a.beard,v=>a.beard=v);
                Palette("Hair color",Traveler.Dyes,a.hair,v=>a.hair=v);
                Row("Scar",new[]{"None","Right","Left","Both"},a.scar,v=>a.scar=v);
                Row("Face paint",new[]{"None","Twin tides","Falling stars","Sun rays"},a.paint,v=>a.paint=v);
                Palette("Pigment",Traveler.Metal,a.pigment,v=>a.pigment=v);
                Label("Use the arrows beside the mirror to turn your guardian and check the markings on both sides.",60,565,530,74,19,Muted);
            }
            else
            {
                Row("Shoulders",new[]{"Class default","Linen","Steel","Ceremonial"},a.outfit,v=>a.outfit=v);
                Palette("Cloak",Traveler.Cloth,a.coat,v=>a.coat=v);
                Palette("Trim",Traveler.Metal,a.trim,v=>a.trim=v);
                Label("Your heart crystal",60,415,530,38,22,Gold,TextAnchor.MiddleLeft,true);
                Label("A "+Traveler.Schools[a.school]+" wears this crystal over the heart. Its color reflects your starting class.",60,455,530,66,19,Paper);
                Label("Your appearance is saved on this device. Press "+(trackedHead?"Y":"C")+" during your journey to return to the mirror.",60,535,530,74,19,Muted);
            }
            Button("Randomize",60,684,145,58,Randomize);
            Button("Enter Nytherra   ›",216,684,375,58,Embark,true,21);
            Block(677,28,634,744,Panel);
            Block(677,28,634,2,Gold);
            Art(portrait,763,71,462,574,Color.white);
            Label("M I R R O R    O F    T H E    V O I D",725,45,535,30,14,Aqua,TextAnchor.MiddleCenter);
            Button("‹",706,336,49,53,()=>spin-=30,false,32);
            Button("›",1235,336,49,53,()=>spin+=30,false,32);
            Button("Face / full body",895,622,200,35,()=>faceOnly=!faceOnly,false,16);
            identity=Label("",689,665,610,39,28,Gold,TextAnchor.MiddleCenter,true);
            info=Label("",689,706,610,23,17,Paper,TextAnchor.MiddleCenter);
            benefit=Label("",689,730,610,23,16,Muted,TextAnchor.MiddleCenter);
            RefreshProfile();
        }

        void Randomize()
        {
            var rng=new System.Random();
            var a=Profile;
            float Roll()=>(float)rng.NextDouble();
            a.skin=rng.Next(10);a.hair=rng.Next(10);a.style=rng.Next(5);
            a.tone=Roll();a.shape=rng.Next(4);a.paint=rng.Next(4);a.pigment=rng.Next(10);a.outfit=rng.Next(4);
            a.iris=rng.Next(10);a.scar=rng.Next(4);
            a.coat=rng.Next(10);a.trim=rng.Next(10);a.chin=Roll();a.eyes=Roll();
            a.span=Roll();a.nose=Roll();a.brow=Roll();a.ears=Roll();a.mouth=Roll();
            a.size=Roll();a.build=Roll();a.beard=rng.Next(3);
            changed=true;ShowCreator(section);
        }
        readonly NpcRemarks remarks=new NpcRemarks();
        NpcActor remarkSpeaker;
        UText remark;

        void ClearRemark()
        {
            remarks.Clear();
            ShowRemark("");
        }

        void ShowRemark(string line)
        {
            if(remarkSpeaker && (remarkSpeaker!=near || line.Length==0))remarkSpeaker.GlanceAt(null);
            if(!remark)return;
            var box=remark.transform.parent.gameObject;
            if(line.Length==0)
            {
                remarkSpeaker=null;
                if(box.activeSelf)box.SetActive(false);
                return;
            }
            if(remarkSpeaker==near && box.activeSelf)return;
            remarkSpeaker=near;
            remarkSpeaker.GlanceAt(Visitor);
            remark.text=line;
            box.SetActive(true);
        }

        void ShowHud()
        {
            BookOpen=false;
            directoryOpen=false;
            Clear(false);
            var subtitle=Block(300,560,760,64,C(0x081a22,.96f));
            subtitle.name="Resident remark";
            Block(0,0,4,64,Aqua,subtitle);
            remark=Label("",18,1,724,62,22,Paper,TextAnchor.MiddleCenter,false,subtitle);
            subtitle.gameObject.SetActive(false);
            if(trackedHead)
            {
                Label(freshPage?"X    New page":"X    Grimoire",1020,625,220,50,21,freshPage?Gold:Paper,TextAnchor.MiddleCenter,true).gameObject.AddComponent<Outline>();
                hint=Label("",340,626,680,54,24,Gold,TextAnchor.MiddleCenter,true);
                hint.gameObject.AddComponent<Outline>();
                return;
            }
            Block(26,25,354,83,C(0x081a22,.94f));
            Block(26,25,4,83,Gold);
            Label(Profile.name,45,34,330,32,24,Gold,TextAnchor.MiddleLeft,true);
            Label(Traveler.Races[Profile.race]+"   /   "+Traveler.Schools[Profile.school],45,70,327,24,16,Paper);
            Button("C    Edit character",1080,25,254,48,()=>{if(!airborne)Edit();});
            Button(freshPage?"G    Grimoire  ·  New page":"G    Grimoire",1080,rehearsal?241:79,254,48,OpenBook,freshPage,18);
            if(rehearsal)ResidentShortcuts();
            if(rehearsal)RefreshDetailPanel();
            hint=Label("",340,634,680,64,27,Gold,TextAnchor.MiddleCenter,true);
            hint.gameObject.AddComponent<Outline>().effectDistance=new Vector2(2,-2);
            Block(166,722,1028,50,C(0x081a22,.93f));
            Label("WASD   Move     /     Shift   Run     /     Ctrl   Crouch     /     Space   Jump     /     Right drag   Camera     /     E   Talk",175,722,1010,50,17,Paper,TextAnchor.MiddleCenter);
            senseAfter=0;
        }
        void DrawTalk()
        {
            Clear(false);
            var chat=Conversation;
            var p=chat.Speaker;
            if(rehearsal && !trackedHead)RefreshDetailPanel();
            float total=298+chat.Options.Count*53;
            float top=(800-total)*.5f;
            Block(570,top,750,total,C(0x071821,.97f));
            Block(570,top,750,2,Gold);
            Label(p.Name,600,top+22,520,46,34,Gold,TextAnchor.MiddleLeft,true);
            Label(p.Role+"    /    Trust "+Memory.Trust(p.Id),600,top+68,670,30,18,Aqua);
            Button(trackedHead?"B    Leave":"Esc    Leave",1150,top+26,140,44,()=>speaker.Leave());
            Label(chat.Current.Id=="start"?chat.Greeting:"",600,top+105,686,40,18,Muted);
            Label(chat.Line,600,top+145,690,101,22,Paper);
            string rumor=Memory.LatestRumor(p.Id);
            if(rumor!="") Label("Rumor   /   "+rumor,600,top+241,685,34,16,Aqua);
            int i=0;
            foreach(var choice in chat.Options)
            {
                int index=i++;
                Button($"{i}     {choice.Text}",600,top+276+53*index,690,45,()=>Answer(index));
            }
        }
        void Notify(string news)
        {
            if(notice)Destroy(notice.gameObject);
            notice=Label("THE DREAMSPACE CHRONICLE     /     "+news,100,5,1160,50,20,Gold,TextAnchor.MiddleCenter,true);
            notice.gameObject.AddComponent<Outline>();
            Destroy(notice.gameObject,5);
        }
    }
}
