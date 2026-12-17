using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Dreamspace.Player
{
    public sealed partial class Guardian
    {
        [Header("Optional tracked rig")]
        [Tooltip("Tracked camera under this guardian. Leave empty for desktop.")]
        [SerializeField] Camera trackedHead;
        [Tooltip("Right controller or hand aim pose. Forward points at the mirror.")]
        [SerializeField] Transform handAim;
        Transform Visitor => trackedHead ? trackedHead.transform : eyes;
        RectTransform pointer;
        Selectable[] targets;
        Slider sliding;
        bool held, lastBack, lastEdit, lastBook, triggerTalk, restoreLayer;
        Vector2 handMove;

        // Called before Start, or assign both references through the Inspector.
        public void BindRig(Camera head,Transform aim)
        {
            if(ui)throw new System.InvalidOperationException("Bind the rig before Start.");
            trackedHead=head;
            handAim=aim;
        }

        void SetupMirror()
        {
            if(!trackedHead)return;
            restoreLayer=(trackedHead.cullingMask&(1<<previewLayer))!=0;
            trackedHead.cullingMask&=~(1<<previewLayer);
            ui.renderMode=RenderMode.WorldSpace;
            ui.worldCamera=trackedHead;
            var rt=(RectTransform)ui.transform;
            rt.sizeDelta=new Vector2(1360,800);
            rt.localScale=Vector3.one*.00092f;
        }

        void RestoreMirror()
        {
            if(trackedHead&&restoreLayer)trackedHead.cullingMask|=1<<previewLayer;
        }

        void PlaceMirror()
        {
            targets=null;
            sliding=null;
            PlaceMirrorAtHead();
            pointer=Block(0,0,13,13,Gold);
            pointer.pivot=pointer.anchorMin=pointer.anchorMax=Vector2.one*.5f;
            pointer.gameObject.SetActive(false);
        }

        void ReadHands()
        {
            triggerTalk=false;
            yaw=Visitor.eulerAngles.y;
            var left=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            var right=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            left.TryGetFeatureValue(CommonUsages.primary2DAxis,out handMove);
            left.TryGetFeatureValue(CommonUsages.secondaryButton,out bool edit);
            left.TryGetFeatureValue(CommonUsages.primaryButton,out bool book);
            right.TryGetFeatureValue(CommonUsages.secondaryButton,out bool back);
            var previousPanel=panel;
            if(back&&!lastBack && BookOpen)ShowHud();
            else if(back&&!lastBack&&speaker)speaker.Leave();
            else if(book&&!lastBook&&!InCreator&&!speaker)
            {
                if(BookOpen)ShowHud();else OpenBook();
            }
            else if(edit&&!lastEdit&&!speaker&&!airborne)
            {
                if(InCreator||BookOpen)PlaceMirrorAtHead();
                else Edit();
            }
            lastBook=book;
            lastBack=back;
            lastEdit=edit;
            if(!InCreator&&!speaker&&!BookOpen)PlaceMirrorAtHead();
            if(!handAim)return;
            right.TryGetFeatureValue(CommonUsages.triggerButton,out bool down);
            // A squeeze on the frame a menu opens or closes belongs to the old view.
            if(panel!=previousPanel){held=down;return;}
            if(!InCreator&&!speaker&&!BookOpen)
            {
                triggerTalk=down&&!held;
                held=down;
            }
            else PointAtMirror(new Ray(handAim.position,handAim.forward),down);
        }

        void PlaceMirrorAtHead()
        {
            var direction=Vector3.ProjectOnPlane(Visitor.forward,Vector3.up);
            if(direction.sqrMagnitude<.001f)direction=transform.forward;
            ui.transform.SetPositionAndRotation(Visitor.position+direction.normalized*1.12f-Vector3.up*.07f,
                Quaternion.LookRotation(direction,Vector3.up));
            if(speaker)ui.transform.RotateAround(Visitor.position,Vector3.up,15);
        }

        // For hand tracking without a controller, pass an aim ray and pinch state each frame.
        // Use the world-space plane directly so the test is independent of stereo screen coordinates.
        public bool PointAtMirror(Ray aim,bool pressed)
        {
            if(!trackedHead||!pointer)return false;
            bool select=pressed&&!held;
            held=pressed;
            if(!pressed)sliding=null;
            if(!InCreator&&!speaker&&!BookOpen)return select&&Converse();
            var plane=new Plane(-panel.forward,panel.position);
            if(!plane.Raycast(aim,out var distance)||distance>4f)
            {
                pointer.gameObject.SetActive(false);
                return false;
            }
            var point=aim.GetPoint(distance);
            Vector2 local=panel.InverseTransformPoint(point);
            bool inside=panel.rect.Contains(local);
            pointer.gameObject.SetActive(inside);
            pointer.anchoredPosition=local;
            pointer.SetAsLastSibling();
            if(!inside&&!sliding)return false;
            if(select)
            {
                targets??=panel.GetComponentsInChildren<Selectable>();
                for(int i=targets.Length-1;i>=0;i--)
                {
                    var item=targets[i];
                    if(!item||!item.isActiveAndEnabled||!item.IsInteractable())continue;
                    var rect=(RectTransform)item.transform;
                    if(!rect.rect.Contains(rect.InverseTransformPoint(point)))continue;
                    if(item is Button b){b.onClick.Invoke();return true;}
                    if(item is InputField){NamePad();return true;}
                    if(item is Slider slider){sliding=slider;break;}
                }
            }
            if(sliding)
            {
                var track=(RectTransform)sliding.handleRect.parent;
                sliding.normalizedValue=Mathf.InverseLerp(track.rect.xMin,track.rect.xMax,track.InverseTransformPoint(point).x);
            }
            return true;
        }

        void NamePad()
        {
            Clear(true);
            Label("Name your guardian",208,86,955,70,45,Paper,TextAnchor.MiddleCenter,true);
            var name=Label(Profile.name,208,155,955,74,36,Gold,TextAnchor.MiddleCenter,true);
            const string letters="ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            for(int i=0;i<letters.Length;i++)
            {
                var letter=letters[i].ToString();
                Button(letter,231+100*(i%9),262+90*(i/9),90,78,()=>{
                    if(Profile.name.Length>=20)return;
                    Profile.name+=Profile.name.Length==0||Profile.name.EndsWith(" ")?letter:letter.ToLowerInvariant();
                    name.text=Profile.name;
                },false,28);
            }
            Button("Clear",231,550,155,78,()=>name.text=Profile.name="");
            Button("Space",396,550,230,78,()=>{if(Profile.name.Length<20)name.text=Profile.name+=" ";});
            Button("Backspace",636,550,209,78,()=>{
                if(Profile.name.Length>0)name.text=Profile.name=Profile.name.Substring(0,Profile.name.Length-1);
            });
            Button("Done",855,550,265,78,()=>{Profile.Validate();ShowCreator(0);},true,26);
        }
    }
}
