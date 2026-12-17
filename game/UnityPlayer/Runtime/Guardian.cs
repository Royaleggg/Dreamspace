using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Dreamspace.Npcs;

namespace Dreamspace.Player
{
    [AddComponentMenu("Dreamspace/Playable Guardian"), RequireComponent(typeof(CharacterController))]
    public sealed partial class Guardian : MonoBehaviour
    {
        [SerializeField] bool rehearsal;
        [SerializeField,Min(0)] int slot;
        [SerializeField,Range(0,31)] int previewLayer = 30;
        public bool InCreator { get; private set; }
        public Traveler Profile { get; private set; }
        public NpcMemory Memory { get; private set; }
        public NpcDialogue Conversation => speaker ? speaker.Conversation : null;
        public TravelerRig Model { get; private set; }
        public Camera View { get; private set; }
        public bool IsSandbox { get; private set; }
        string temporaryProfile;
        NpcActor near, speaker, guest;
        CharacterController body;
        Transform eyes;
        RenderTexture portrait;
        int guestIndex;
        float yaw, pitch = 10, zoom = 3.5f, spin = -14, duck, groundY, vertical, senseAfter;
        bool airborne, faceOnly, slotSafe;
        string ProfileKey => "Dreamspace.Traveler.1." + slot;
        int startingLayer;
        public static Guardian Rehearse(bool persist=true)
        {
            if(!Application.isPlaying) throw new InvalidOperationException("Enter Play Mode first.");
            var host = new GameObject("Dreamspace • Character Preview");
            var g = host.AddComponent<Guardian>();
            g.rehearsal = true;
            g.IsSandbox = !persist;
            g.slot = 9872;
            return g;
        }

        Transform Part(string label, Transform parent)
        {
            var obj = new GameObject(label).transform;
            obj.SetParent(parent,false);
            return obj;
        }

        void Start()
        {
            body=GetComponent<CharacterController>();
            startingLayer=gameObject.layer;
            groundY=transform.position.y;
            yaw=transform.eulerAngles.y;
            View=Part("Guardian Camera",null).gameObject.AddComponent<Camera>();
            View.nearClipPlane=.03f; View.depth=25;
            View.fieldOfView=52;
            View.clearFlags=CameraClearFlags.SolidColor;
            View.backgroundColor=new Color32(13,35,47,255);
            Model=Part("Traveler",transform).gameObject.AddComponent<TravelerRig>();
            eyes=Part("Eye Level",transform);
            SetupInterface();
            SetupMirror();
            try
            {
                Memory=IsSandbox ? new NpcMemory() : NpcSave.Read(slot);
                slotSafe=!IsSandbox;
            }
            catch(Exception e)
            {
                Memory=new NpcMemory();
                Debug.LogWarning("Could not load memories. Saving is disabled to protect the previous file. "+e.Message);
            }
            Edit();
        }

        public void Edit()
        {
            if(InCreator)return;
            if(speaker)speaker.Leave();
            string saved=IsSandbox?temporaryProfile:PlayerPrefs.GetString(ProfileKey,"");
            try {Profile=JsonUtility.FromJson<Traveler>(saved)??new Traveler();}
            catch(ArgumentException){Profile=new Traveler();}
            Profile.Validate();
            body.enabled=false;
            InCreator=true;
            Model.gameObject.layer=previewLayer;
            Model.Dress(Profile);
            View.enabled=true;
            View.stereoTargetEye=StereoTargetEyeMask.None;
            View.cullingMask=1<<previewLayer;
            View.clearFlags=CameraClearFlags.SolidColor;
            portrait=new RenderTexture(740,920,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            View.targetTexture=portrait;
            ShowCreator(0);
        }

        public void Embark()
        {
            if(!InCreator)return;
            Profile.Validate();
            if(changed){Model.Dress(Profile);changed=false;}
            if(IsSandbox)temporaryProfile=JsonUtility.ToJson(Profile);
            else { PlayerPrefs.SetString(ProfileKey,JsonUtility.ToJson(Profile));PlayerPrefs.Save(); }
            InCreator=false;
            View.targetTexture=null;
            if(portrait) { portrait.Release(); Destroy(portrait); }
            View.cullingMask=~0;
            View.clearFlags=rehearsal?CameraClearFlags.SolidColor:CameraClearFlags.Skybox;
            Model.gameObject.layer=trackedHead?previewLayer:startingLayer;
            View.enabled=!trackedHead;
            Model.transform.localRotation=Quaternion.identity;
            body.radius=Mathf.Min(.31f,Profile.Height*.18f);
            duck=0;
            SetHeight();
            body.enabled=true;
            if(rehearsal && !guest) PreviewNpc(0);
            ShowHud();
            senseAfter=0;
            Aim();
        }

        // A temporary partner for the Editor rehearsal only. No terrain or map content.
        public void PreviewNpc(int index)
        {
            if(!rehearsal || InCreator)return;
            if(speaker)speaker.Leave();
            if(guest){guest.gameObject.SetActive(false);Destroy(guest.gameObject);}
            guestIndex=(index+NpcRoster.All.Count)%NpcRoster.All.Count;
            var partner=new GameObject("Encounter • "+NpcRoster.All[guestIndex].Name);
            partner.transform.position=transform.position + Quaternion.Euler(0,yaw,0)*Vector3.forward*2.15f;
            partner.transform.rotation=Quaternion.Euler(0,yaw+180,0);
            guest=partner.AddComponent<NpcActor>();
            guest.Configure(NpcRoster.All[guestIndex].Id);
            near=guest;
            senseAfter=0;
        }

        void SetHeight()
        {
            float height=Profile.Height*(1-.215f*duck);
            eyes.localPosition=Vector3.up*(height*.85f);
            body.height=height;
            body.center=Vector3.up*(height*.5f);
        }

        public bool Converse()
        {
            if(!near||InCreator||speaker)return false;
            var talk=near.Talk(Visitor,Profile.name,Memory);
            if(talk==null)return false;
            speaker=near;
            speaker.Closed+=CloseTalk;
            Model.GetComponent<SkinnedMeshRenderer>().forceRenderingOff=true;
            var direction=Vector3.ProjectOnPlane(near.transform.position-transform.position,Vector3.up);
            if(direction.sqrMagnitude>.001f)Model.transform.rotation=Quaternion.LookRotation(direction);
            DrawTalk();
            return true;
        }
        void CloseTalk()
        {
            if(speaker)speaker.Closed-=CloseTalk;
            speaker=null;
            if(Model)Model.GetComponent<SkinnedMeshRenderer>().forceRenderingOff=false;
            if(isActiveAndEnabled)ShowHud();
            SaveStory();
        }
        void SaveStory()
        {
            if(!slotSafe)return;
            try{NpcSave.Write(slot,Memory);}
            catch(Exception e){slotSafe=false;Debug.LogWarning("Could not save memories. "+e.Message);}
        }
        public void Answer(int index)
        {
            var talk=Conversation;
            if(talk==null || index<0 || index>=talk.Options.Count)return;
            var option=talk.Options[index];
            if(!talk.Choose(option))return;
            if(!talk.Ended){SaveStory();DrawTalk();}
            if(option.News!="")Notify(option.News);
        }

        void Sense()
        {
            if(Time.time<senseAfter)return;
            senseAfter=Time.time+.18f;
            NpcActor found=null;
            float best=0;
            var forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
#if UNITY_6000_7_OR_NEWER
            foreach(var npc in FindObjectsByType<NpcActor>())
#else
            foreach(var npc in FindObjectsByType<NpcActor>(FindObjectsSortMode.None))
#endif
            {
                var v=npc.Focus-Visitor.position;
                var score=Vector3.Dot(forward,v.normalized)+.36f-v.magnitude*.18f;
                if(score>best&&!npc.Busy&&npc.CanSpeak(Visitor)){best=score;found=npc;}
            }
            near=found;
            if(hint)hint.text=near?(trackedHead?"[ Trigger ]   Talk to ":"[ E ]   Talk to ")+near.Definition.Name:"";
        }

        void Update()
        {
            Resize();
            if(trackedHead)ReadHands();
            var keys=Keyboard.current;
            var mouse=Mouse.current;
            var pad=Gamepad.current;
            float dt=Time.deltaTime;
            if(InCreator)
            {
                if(changed){changed=false;Model.Dress(Profile);RefreshProfile();}
                if(mouse!=null && mouse.rightButton.isPressed)spin+=mouse.delta.ReadValue().x*.42f;
                Model.transform.localRotation=Quaternion.Euler(0,spin,0);
                Model.Animate(0,false,0);
                return;
            }
            if(speaker)
            {
                Model.Animate(0,false,duck);
                if(keys!=null)
                {
                    if(keys.escapeKey.wasPressedThisFrame){speaker.Leave();return;}
                    for(int i=0;i<Mathf.Min(8,Conversation.Options.Count);i++)
                        if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame){Answer(i);return;}
                }
                if(pad!=null&&pad.buttonEast.wasPressedThisFrame)speaker.Leave();
                return;
            }
            if(keys!=null&&keys.cKey.wasPressedThisFrame&&!airborne){Edit();return;}
            if(rehearsal&&keys!=null&&keys.tabKey.wasPressedThisFrame)PreviewNpc(guestIndex+1);
            float scroll=mouse?.scroll.ReadValue().y??0;
            zoom=Mathf.Clamp(zoom-Mathf.Sign(scroll)*Mathf.Min(1,Mathf.Abs(scroll))*.32f,1.8f,6f);
            Vector2 look=pad==null?Vector2.zero:pad.rightStick.ReadValue()*dt*145;
            if(mouse!=null&&mouse.rightButton.isPressed)look+=mouse.delta.ReadValue()*.22f;
            if(!trackedHead)yaw+=look.x;
            pitch=Mathf.Clamp(pitch-look.y,-16,58);
            Sense();
            if((triggerTalk||(keys?.eKey.wasPressedThisFrame??false)||(pad?.buttonWest.wasPressedThisFrame??false))&&Converse())return;
            var move=handMove+(pad==null?Vector2.zero:pad.leftStick.ReadValue());
            if(keys!=null)
            {
                if(keys.wKey.isPressed||keys.upArrowKey.isPressed)move.y++;
                if(keys.sKey.isPressed||keys.downArrowKey.isPressed)move.y--;
                if(keys.aKey.isPressed||keys.leftArrowKey.isPressed)move.x--;
                if(keys.dKey.isPressed||keys.rightArrowKey.isPressed)move.x++;
            }
            Step(Vector2.ClampMagnitude(move,1),(keys?.shiftKey.isPressed??false)||(pad?.leftStickButton.isPressed??false),
                (keys?.ctrlKey.isPressed??false)||(pad?.buttonEast.isPressed??false),
                (keys?.spaceKey.wasPressedThisFrame??false)||(pad?.buttonSouth.wasPressedThisFrame??false),dt);
        }

        public void Step(Vector2 stick,bool sprint,bool crouch,bool jump,float dt)
        {
            if(!body.enabled||InCreator||speaker||dt<=0)return;
            var start=transform.position;
            if(!crouch&&duck>0)
            {
                float padding=body.radius*.95f;
                crouch=Physics.SphereCast(start+Vector3.up*(body.height-body.radius+.015f),padding,Vector3.up,
                    out _, Profile.Height-body.height, Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            }
            float prior=duck;
            duck=Mathf.MoveTowards(duck,crouch?1:0,dt*7);
            if(duck!=prior)SetHeight();
            bool grounded=body.isGrounded||(rehearsal&&start.y<=groundY+.005f);
            if(grounded&&vertical<=0)vertical=jump&&!crouch?Mathf.Sqrt(2*18*Profile.Jump):-1.5f;
            vertical-=18*dt;
            var vec=Quaternion.Euler(0,yaw,0)*new Vector3(stick.x,0,stick.y);
            var speed=Profile.Speed*(crouch?.43f:sprint?1.64f:1);
            float rise=vertical*dt;
            if(rehearsal)rise=Mathf.Max(rise,groundY-start.y);
            var flags=body.Move(vec*speed*dt+Vector3.up*rise);
            if((flags&CollisionFlags.Above)!=0)vertical=Mathf.Min(vertical,0);
            airborne=!body.isGrounded&&(!rehearsal||transform.position.y>groundY+.01f);
            if(vec.sqrMagnitude>.01f)
                Model.transform.rotation=Quaternion.RotateTowards(Model.transform.rotation,Quaternion.LookRotation(vec),dt*630);
            Model.Animate(Vector3.ProjectOnPlane(transform.position-start,Vector3.up).magnitude/dt,airborne,duck);
        }

        void LateUpdate()=>Aim();

        void Aim()
        {
            if(trackedHead&&!InCreator)return;
            if(InCreator)
            {
                var scale=Profile.Height/1.78f;
                var target=transform.position+Vector3.up*(faceOnly?1.49f:.945f)*scale;
                View.transform.position=target+Vector3.forward*(faceOnly?1.06f:2.52f)*scale;
                View.transform.LookAt(target);
                return;
            }
            if(speaker)
            {
                // Put the actor in the left third even when the visitor towers over them.
                var source=speaker.Focus-Vector3.up*.16f;
                const float focusDistance=1.48f;
                float side=focusDistance*Mathf.Tan(View.fieldOfView*Mathf.Deg2Rad*.5f)*760*ui.scaleFactor/Mathf.Max(1,Screen.height);
                float angle=Mathf.Atan2(side,focusDistance)*Mathf.Rad2Deg+11;
                var cameraTurn=Quaternion.LookRotation(-speaker.transform.forward)*Quaternion.Euler(3,angle,0);
                View.transform.SetPositionAndRotation(source+cameraTurn*new Vector3(side,0,-focusDistance),cameraTurn);
                return;
            }
            var origin=eyes.position-Vector3.up*.10f;
            var rot=Quaternion.Euler(pitch,yaw,0);
            var arm=rot*Vector3.back;
            float distance=zoom;
            if(Physics.SphereCast(origin,.12f,arm,out var hit,zoom,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                distance=Mathf.Max(.26f,hit.distance-.12f);
            View.transform.SetPositionAndRotation(origin+arm*distance+rot*Vector3.right*.67f,rot);
        }

        void OnDestroy()
        {
            RestoreMirror();
            if(speaker){speaker.Closed-=CloseTalk;speaker.Leave();}
            if(guest)Destroy(guest.gameObject);
            if(View){View.targetTexture=null;Destroy(View.gameObject);}
            if(portrait)Destroy(portrait);
            if(ui)Destroy(ui.gameObject);
            if(events)Destroy(events);
        }
    }
}
