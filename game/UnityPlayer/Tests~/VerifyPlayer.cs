using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Dreamspace.Npcs;
using Dreamspace.Player;
using Object = UnityEngine.Object;
using Page = Dreamspace.Player.Grimoire.Page;

// Run Begin in an empty Play Mode scene, then Run on the next editor tick.
public static class VerifyPlayer
{
    static void Check(bool ok, string detail)
    {
        if (!ok) throw new InvalidOperationException("Guardian / " + detail);
    }

    public static string Begin()
    {
        Check(Application.isPlaying && !Object.FindAnyObjectByType<Guardian>(), "Start in Play Mode without a player.");
        Guardian.Rehearse(false);
        return "Temporary character ready. No progress will be written.";
    }

    static T[] Objects<T>() where T : Object
    {
#if UNITY_6000_7_OR_NEWER
        return Object.FindObjectsByType<T>();
#else
        return Object.FindObjectsByType<T>(FindObjectsSortMode.None);
#endif
    }

    static void Press(string text) => Objects<Button>().Single(x => x.name.Contains(text)).onClick.Invoke();

    static void CheckAttention(Guardian guardian, Transform eyes, Transform view)
    {
        var actor=Objects<NpcActor>().Single(a=>a.Id=="sera");
        var originalView=view.rotation;
        var originalPose=actor.transform.rotation;
        var screen=new GameObject("Temporary sight blocker");
        try
        {
            Check(actor.CanSpeak(eyes) && actor.HasMutualAttention(eyes,view),"Rehearsal attention");
            view.rotation=Quaternion.LookRotation(view.position-actor.Focus);
            Check(!actor.HasMutualAttention(eyes,view),"Looking away");
            view.rotation=originalView;
            actor.transform.Rotate(0,180,0);
            Check(!actor.HasMutualAttention(eyes,view),"Resident facing away");
            actor.transform.rotation=originalPose;
            screen.transform.position=(eyes.position+actor.Focus)*.5f;
            screen.AddComponent<BoxCollider>().size=Vector3.one*.3f;
            Physics.SyncTransforms();
            Check(!actor.CanSpeak(eyes),"Occluded resident");
            Check(!actor.Busy && guardian.Memory.Visits("sera")==0,"Being seen counted as a visit");
        }
        finally
        {
            view.rotation=originalView;
            actor.transform.rotation=originalPose;
            screen.SetActive(false);
            Object.Destroy(screen);
        }
    }

    static void CheckBorimDetail(Guardian guardian, NpcActor actor, SkinnedMeshRenderer skin)
    {
        var appearance=actor.GetComponentInChildren<NpcAppearance>();
        var material=skin.sharedMaterial;
        var conversation=guardian.Conversation;
        var rig=skin.bones.ToDictionary(b=>b.name);
        var camera=guardian.View.transform;
        var original=camera.position;
        void Verify(string suffix, NpcAppearance.ModelDetail detail)
        {
            var source=Resources.Load<GameObject>("Characters/Borim"+suffix);
            var color=Resources.Load<Texture2D>("Characters/Borim"+suffix+"-Albedo");
            Check(source,"Missing Borim"+suffix);
            var template=source.GetComponentInChildren<SkinnedMeshRenderer>();
            Check(template && appearance.ActiveDetail==detail && skin.sharedMesh==template.sharedMesh,
                "Borim mesh "+detail);
            Check(color && skin.sharedMaterial.mainTexture==color,"Borim albedo "+detail);
            Check(actor.GetComponentsInChildren<SkinnedMeshRenderer>().Length==1 &&
                skin.enabled && skin.sharedMaterial==material && guardian.Conversation==conversation,
                "Borim renderer, material or conversation replaced");
            var bones=skin.bones;
            var order=template.bones;
            Check(order.Length==bones.Length && order.Length==rig.Count,"Borim bone count "+detail);
            for(int i=0;i<order.Length;i++)
                Check(rig.TryGetValue(order[i].name,out var joint) && bones[i]==joint,"Borim binding "+detail+" "+i);
        }
        void At(float distance)
        {
            camera.position=actor.transform.position+Vector3.up*1.15f+Vector3.back*distance;
            Press("Borim detail Auto");
        }
        try
        {
            Press("Borim detail High");
            Verify("",NpcAppearance.ModelDetail.High);
            Press("Borim detail Balanced");
            Verify("-Medium",NpcAppearance.ModelDetail.Balanced);
            Press("Borim detail Low");
            Verify("-Low",NpcAppearance.ModelDetail.Low);
            At(2.5f);Verify("",NpcAppearance.ModelDetail.High);
            At(3.5f);Verify("",NpcAppearance.ModelDetail.High);
            At(5f);Verify("-Medium",NpcAppearance.ModelDetail.Balanced);
            At(3.5f);Verify("-Medium",NpcAppearance.ModelDetail.Balanced);
            At(9f);Verify("-Low",NpcAppearance.ModelDetail.Low);
            At(7.5f);Verify("-Low",NpcAppearance.ModelDetail.Low);
            At(6f);Verify("-Medium",NpcAppearance.ModelDetail.Balanced);
            At(2.5f);Verify("",NpcAppearance.ModelDetail.High);
        }
        finally { camera.position=original; }
    }

    static void Visit(Guardian g, string id, params string[] route)
    {
        g.PreviewNpc(NpcRoster.All.ToList().FindIndex(n=>n.Id==id));
        Check(g.Converse() && g.Conversation.Speaker.Id==id,"Meet "+id);
        foreach(string node in route)
        {
            int index=g.Conversation.Options.ToList().FindIndex(c=>c.Next==node);
            Check(index>=0,id+" / "+node);
            g.Answer(index);
        }
        Objects<Button>().Single(b=>b.name=="Esc    Leave" || b.name=="B    Leave").onClick.Invoke();
    }

    static void CheckRecord(Guardian g, bool publish, Action<string> select)
    {
        Visit(g,"tess","wire","hagno","voice","copy");
        Visit(g,"press","hagno","sources",publish?"notice":"sealed");
        Check(g.Memory.Has("press_hagno_call")==publish && g.Memory.Has("press_hagno_hold")!=publish,"Wren's decision");
        g.OpenBook();
        select("Page Record");
        CheckSeal(Page.Record);
        Check(g.Book.Knows(Page.Record) && !g.Book.Toggle(Page.Record) &&
            !Objects<Button>().Any(b=>b.name=="Bind page"),"Read-only testimony");
        Check(Objects<Text>().Any(t=>t.text.Contains(publish?"Wren printed":"sealed")),"Record of Wren's decision");
        select("Close book");
    }

    static void CheckSeal(Page page)
    {
        Canvas.ForceUpdateCanvases();
        var seal=Objects<FolioSeal>().Single();
        Check(seal.leaf==page && !seal.raycastTarget && seal.TryGetComponent<CanvasRenderer>(out var canvas) &&
            canvas.materialCount>0, "Missing page illustration for "+page);
    }

    static void CheckBook(Guardian g)
    {
        var book=g.Book;
        Check(book.Lessons==1 && book.Rank==2 && book.Capacity==2 && book.Used==0,"First lesson expands book");
        float Walk()
        {
            float x=g.transform.position.x;
            g.Step(Vector2.right,false,false,false,.1f);
            return g.transform.position.x-x;
        }
        float baseline=Walk();
        Press("Grimoire");
        Check(g.BookOpen && !g.Converse() && Walk()==0,"Book pauses movement and talk");
        CheckSeal(Page.Bell);
        Press("Page Ferry");
        Check(!book.Toggle(Page.Ferry) && !book.Toggle(Page.Homeward) &&
            !Objects<Button>().Any(b=>b.name=="Bind page"),"Unknown lessons locked");
        Press("Page Path");Press("Bind page");Press("Close book");
        Check(baseline>0 && Mathf.Abs(Walk()/baseline-1.04f)<.001f,"Bound page changes real walk speed");
        Press("Grimoire");Press("Page Path");Press("Unbind page");Press("Close book");
        Check(Mathf.Abs(Walk()-baseline)<.001f,"Unbinding restores walk speed");

        CheckRecord(g,true,Press);
        Visit(g,"lyra","note");
        Press("Grimoire");Press("Page Bell");Press("Bind page");Press("Page Ferry");Press("Bind page");
        Press("Page Path");
        Check(book.Used==2 && book.Sprint>1 && book.Jump>1 && !book.Toggle(Page.Path) &&
            !Objects<Button>().Any(b=>b.name=="Bind page"),"Full book");
        Press("Close book");
        Visit(g,"van","trial");Visit(g,"bor","hilt");Visit(g,"van","answer");
        Check(book.Lessons==3 && book.Rank==3 && Mathf.Approximately(book.Sprint,1.07f) &&
            !book.Toggle(Page.Hilt),"Learn at capacity and refresh existing passives");
        var learned=g.Memory.flags.ToArray();
        Press("Grimoire");Press("Page Homeward");Press("Weave pages");
        Check(book.Used==1 && book.Bound(Page.Homeward) && !book.Bound(Page.Bell) && !book.Bound(Page.Ferry)
            && !book.Toggle(Page.Bell) && !book.Toggle(Page.Ferry),"Weave replaces both effects without stacking");
        Press("Page Hilt");Press("Bind page");
        var saved=JsonUtility.FromJson<NpcMemory>(JsonUtility.ToJson(g.Memory));
        saved.Normalize();
        var copy=new Grimoire(saved);
        Check(copy.Used==2 && copy.Bound(Page.Hilt) && copy.Bound(Page.Homeward) &&
            Mathf.Approximately(copy.Sprint,1.05f) && copy.Sprint==copy.Jump && Mathf.Approximately(copy.Crouch,1.09f)
            && saved.flags.SequenceEqual(learned),"Story and passive save round trip");
        Press("Page Hilt");Press("Unbind page");Press("Page Homeward");Press("Unbind page");Press("Close book");
        Check(book.Used==0 && book.Jump==1 && book.Sprint==1 && book.Crouch==1 &&
            book.Lessons==3 && g.Memory.flags.SequenceEqual(learned),"Unbinding preserves lessons and testimony");

        var old=JsonUtility.FromJson<NpcMemory>("{\"flags\":[\"bor_bell\"],\"contacts\":[]}");
        old.Normalize();
        var restored=new Grimoire(old);
        Check(restored.Knows(Page.Bell) && restored.Used==0 && restored.Toggle(Page.Bell),"Pre-grimoire save");
        old.inscriptions.AddRange(new[]{"bell","unknown","ferry","path"});
        var repaired=new Grimoire(old);
        Check(repaired.Used==2 && repaired.Bound(Page.Bell) && repaired.Bound(Page.Path),"Ignore duplicate, unknown and locked pages");
    }

    public static string BeginMirror()
    {
        Begin();
        var g=Object.FindAnyObjectByType<Guardian>();
        var head=new GameObject("Simulated headset").AddComponent<Camera>();
        head.transform.SetParent(g.transform,false);
        head.transform.localPosition=Vector3.up*1.55f;
        head.nearClipPlane=.05f;
        head.depth=27;
        g.BindRig(head,null);
        return "Simulated head at 1.55 m. Run TestMirror next.";
    }

    public static string TestMirror()
    {
        var g=Object.FindAnyObjectByType<Guardian>();
        Check(g && g.IsSandbox && g.InCreator,"Start a new session with BeginMirror first.");
        var head=g.transform.Find("Simulated headset");
        Check(head,"No simulated headset");
        Ray Aim(RectTransform target, float x=0)
        {
            Canvas.ForceUpdateCanvases();
            var point=target.TransformPoint(target.rect.center+new Vector2(x,0));
            return new Ray(head.position,point-head.position);
        }
        void Select(string label)
        {
            var target=Objects<Button>().Single(b=>b.name==label);
            var ray=Aim((RectTransform)target.transform);
            Check(g.PointAtMirror(ray,true),"Pointer missed "+label);
            g.PointAtMirror(ray,false);
        }
        Select("Type");Select("Clear");Select("R");Select("E");Select("N");Select("Done");
        Check(g.Profile.name=="Ren","Name entry");
        Select("02   Face");
        var s=Objects<Slider>().Single(x=>x.name=="Chin");
        var r=(RectTransform)s.transform;
        g.PointAtMirror(Aim(r,-80),true);
        Check(g.Profile.chin<.3f,"Slider start");
        g.PointAtMirror(Aim(r,80),true);
        Check(g.Profile.chin>.7f,"Slider drag");
        g.PointAtMirror(Aim(r,80),false);
        Select("Enter Nytherra   ›");
        CheckAttention(g,head,head);
        Check(!g.InCreator && !g.View.enabled && g.Converse(),"Tracked view and dialogue");
        Check(g.Conversation.Line.Contains("Ren"),"Visitor name");
        Select("1     "+g.Conversation.Options[0].Text);
        Check(g.Memory.Trust("sera")==10,"Choice through mirror");
        Select("B    Leave");
        Check(g.Conversation==null,"Close");
        CheckRecord(g,false,Select);
        g.OpenBook();
        Select("Page Path");Select("Bind page");
        Check(g.Book.Capacity==1 && g.Book.Used==1 && g.Book.Walk>1,"Tracked book binding");
        Select("Unbind page");Select("Close book");
        Check(!g.BookOpen && g.Book.Walk==1,"Tracked book close");
        g.Edit();
        Check(g.View.enabled && g.Profile.name=="Ren" && g.Profile.chin>.7f,"Return to mirror");
        return "OK. Simulated head, hand ray, name pad, slider, dialogue, sealed record, grimoire and mirror.";
    }

    public static string Run()
    {
        var g=Object.FindAnyObjectByType<Guardian>();
        Check(g && g.IsSandbox && g.InCreator && g.Profile!=null, "Run Begin first and wait for the next frame.");
        var invalid=new Traveler{name="<>",size=float.NaN,race=99,school=-1,style=-1,skin=99};
        invalid.Validate();
        Check(invalid.name=="Ari" && invalid.size==.5f && invalid.race==6 && invalid.school==0 && invalid.skin==9 && invalid.style==0,"Invalid profile");
        int combinations=0;
        foreach (int ancestry in Enumerable.Range(0,Traveler.Races.Length))
        foreach (int school in Enumerable.Range(0,Traveler.Schools.Length))
        {
            var t=new Traveler{race=ancestry,school=school,style=school%5,beard=school%3,
                shape=school%4,paint=school%4,scar=ancestry%4,frame=ancestry%3,element=school%3,
                outfit=school%4,build=ancestry%2,size=school%2};
            g.Model.Dress(t);
            var renderer=g.Model.GetComponent<SkinnedMeshRenderer>();
            var mesh=renderer.sharedMesh;
            Check(mesh.vertexCount>2000 && mesh.bindposes.Length==renderer.bones.Length &&
                mesh.boneWeights.Length==mesh.vertexCount && mesh.bounds.size.y>1.5f, "Unbound mesh");
            Check(!renderer.sharedMaterial.shader.name.Contains("Error"),"Missing shader");
            Check(Mathf.Approximately(JsonUtility.FromJson<Traveler>(JsonUtility.ToJson(t)).Height,t.Height),"Height");
            combinations++;
        }
        Objects<InputField>().Single().text="Robin";
        g.Profile.race=3;
        g.Profile.school=1;
        g.Profile.element=1;
        g.Profile.paint=2;
        g.Profile.coat=1;
        g.Profile.style=4;
        Press("02   Face");
        Check(Objects<Slider>().Length==7,"Face sliders");
        foreach (var s in Objects<Slider>()) s.value=.65f;
        Press("03   Details");
        Press("04   Outfit");
        Press("Enter Nytherra");
        Check(!g.InCreator && g.Profile.name=="Robin" && g.Profile.mouth==.65f,"Creator input");
        CheckAttention(g,g.transform.Find("Eye Level"),g.View.transform);
        Check(g.Converse() && g.Conversation.Speaker.Id=="sera" && g.Conversation.Line.Contains("Robin"),"First meeting");
        g.OpenBook();
        Check(!g.BookOpen && g.Conversation!=null,"Opening a book cannot interrupt a conversation");
        Check(!g.Converse(),"Overlapping conversations");
        g.Answer(0);
        Check(g.Memory.Trust("sera")==10 && g.Memory.LatestRumor("tess").Contains("Seravin"),"Trust and rumor");
        for(int i=0;i<NpcRoster.All.Count;i++)
        {
            g.PreviewNpc(i);
            Check(g.Converse() && g.Conversation.Speaker.Id==NpcRoster.All[i].Id && !g.Conversation.Line.Contains("{"), "Conversation "+i);
            Press("Esc    Leave");
        }
        var start=g.transform.position;
        const float dt=1f/60;
        for(int i=0;i<15;i++)g.Step(Vector2.right,false,false,false,dt);
        float walk=g.transform.position.x-start.x;
        for(int i=0;i<15;i++)g.Step(Vector2.left,true,false,false,dt);
        Check(walk>.65f && g.transform.position.x<start.x,"Walking and sprinting");
        var controller=g.GetComponent<CharacterController>();
        float full=controller.height;
        for(int i=0;i<15;i++)g.Step(Vector2.zero,false,true,false,dt);
        Check(controller.height<full*.85f,"Crouch");
        for(int i=0;i<15;i++)g.Step(Vector2.zero,false,false,false,dt);
        Check(Mathf.Approximately(controller.height,full),"Stand up");
        float peak=0;
        for(int i=0;i<90;i++)
        {
            g.Step(Vector2.zero,false,false,i==0,dt);
            peak=Mathf.Max(peak,g.transform.position.y-start.y);
        }
        Check(peak>.9f && Mathf.Abs(g.transform.position.y-start.y)<.01f,"Jump and landing");
        g.Edit();
        Check(g.Profile.name=="Robin" && g.Profile.race==3 && g.Profile.eyes==.65f && g.Profile.paint==2,"Restore appearance");
        g.Embark();
        // The directory opens on the current guest, including after a wardrobe change.
        g.PreviewNpc(0);
        Press("Residents");
        int seen=0;
        do
        {
            int count=Objects<Button>().Count(b=>b.name.StartsWith("Resident "));
            Check(count>0 && count<=8,"Directory capacity");
            seen+=count;
            if(seen<NpcRoster.All.Count)Press("Next    ›");
        } while(seen<NpcRoster.All.Count);
        Check(seen==NpcRoster.All.Count,"Missing directory rows");
        Press("Resident Vesper");
        Check(g.Converse() && g.Conversation.Speaker.Id=="vesper","Directory selection");
        Press("Esc    Leave");
        Press("Blacksmith");
        Check(g.Converse() && g.Conversation.Speaker.Id=="bor","Borim shortcut");
        var smith=Objects<NpcActor>().Single(n=>n.Id=="bor" && n.Busy);
        var skin=smith.GetComponentInChildren<SkinnedMeshRenderer>();
        Check(skin,"Missing Borim renderer");
        CheckBorimDetail(g,smith,skin);
        Check(skin && skin.sharedMesh.GetBlendShapeIndex("Beard")>=0 && skin.bones.Length==22
            && skin.sharedMaterial.mainTexture && skin.sharedMaterial.shader.name=="Dreamspace/Painted figure",
            "Borim imported skin, texture, shader and speech shape");
        foreach(var next in new[]{"lesson","cracked","lesson","shell","mute","shell","set","bell"})
        {
            int index=g.Conversation.Options.ToList().FindIndex(c=>c.Next==next);
            Check(index>=0,"Forging "+next);
            g.Answer(index);
        }
        Check(g.Memory.Has("bor_bell") && g.Memory.Trust("bor")==15,"Bell unlock");
        Press("Esc    Leave");
        CheckBook(g);
        g.Edit();
        return "OK. "+combinations+" class/ancestry meshes, all four tabs, profile round trip, movement, "+seen+" live conversations, directory, Borim mesh switching, blacksmith lesson, public record, grimoire and saves.";
    }
}
