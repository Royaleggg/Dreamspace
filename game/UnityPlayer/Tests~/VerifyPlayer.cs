using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Dreamspace.Npcs;
using Dreamspace.Player;
using Object = UnityEngine.Object;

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
        Check(!g.InCreator && !g.View.enabled && g.Converse(),"Tracked view and dialogue");
        Check(g.Conversation.Line.Contains("Ren"),"Visitor name");
        Select("1     "+g.Conversation.Options[0].Text);
        Check(g.Memory.Trust("sera")==10,"Choice through mirror");
        Select("B    Leave");
        Check(g.Conversation==null,"Close");
        g.Edit();
        Check(g.View.enabled && g.Profile.name=="Ren" && g.Profile.chin>.7f,"Return to mirror");
        return "OK. Simulated head, hand ray, name pad, continuous slider, embark, talk, select, leave and reopen.";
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
        Check(g.Converse() && g.Conversation.Speaker.Id=="sera" && g.Conversation.Line.Contains("Robin"),"First meeting");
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
        return "OK. "+combinations+" class/ancestry meshes, all four tabs, profile round trip, movement and all 17 live conversations.";
    }
}
